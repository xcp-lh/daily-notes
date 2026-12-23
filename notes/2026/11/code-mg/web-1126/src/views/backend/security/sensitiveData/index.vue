<template>
    <div class="calendarTodo default-main ba-table-box" :style="layoutMainScrollbarStyle">
        <div class="header-title">个人任务清单</div>
        <!-- 日历 -->
        <el-calendar>

            <!-- <template #header="{ date }"  这里不要 因为组件自己带了>
            <div style="position: absolute; top: 10px; right: 10px">
                <span class="el-calendar__title">{{ date }}</span>
                <el-button-group>
                <el-button size="small" @click="selectDate('prev-month')">
                    上个月
                </el-button>
                <el-button size="small" @click="selectDate('today')">今天</el-button>
                <el-button size="small" @click="selectDate('next-month')">
                    下个月
                </el-button>
                </el-button-group>
            </div>
            </template> -->

            <template #date-cell="{ data }"> <!--这个template整个都是 具体日期单元格数据-->
                <div class="day-container">
                    <div class="day-header">
                        <span> {{ data.day.split('-').slice(1).join('-') }}</span>
                        <!-- <el-tooltip content="新增工作" placement="top">
                            <Icon class="margin-lf-10" size="16px" color="#a12fec" name="el-icon-Edit" />
                        </el-tooltip>
                        <el-tooltip content="上传附件" placement="top">
                            <Icon class="margin-lf-10" size="16px" color="#12d9f3" name="el-icon-UploadFilled" />
                        </el-tooltip> -->
                    </div>
                    <!-- 每日待办 -->
                    <div class="day-content">
                        <template v-for="item in todoTableData" :key="item.id">
                            <!--是否在具体的日期 可以显示点击事件-->
                            <div class="todo-item" @click="openTodoDialog(item,data.day)" v-if="isHaveItem(item, data.day)">
                                <div
                                    :class="[
                                        'todo-status',
                                        item.progress === 100 ? 'completed' : item.progress === 0 ? 'not-started' : 'in-progress',
                                    ]"
                                ></div>
                                <div class="todo-info">
                                    <div class="todo-title">{{ item.taskName }}</div>
                                </div>
                            </div>
                        </template>

                    </div>
                </div>
            </template>
        </el-calendar>
        <!-- 待办事项管理弹框 -->
        <el-dialog v-model="todoDialogVisible" title="个人任务清单-待办事项管理" width="75%" :close-on-click-modal="false">
            <div class="todo-dialog-content">
                <!-- <div class="operation-bar">
                    <el-button type="primary" @click="handleAddTodo">
                        <el-icon><Plus /></el-icon>新增待办
                    </el-button>
                </div> -->

                <el-table :data="todoNewTableData" border style="width: 100%; height: 400px; overflow-y: auto">

                <el-table-column label="项目名称" prop="topTaskName" width="300px"> <!--topTaskName 顶级任务名称-->
                        <template #default="{ row }">
                            <span>{{ row.topTaskName || '-' }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column label="创建时间" prop="startTime">
                        <template #default="{ row }">
                            <span>{{ row.createTime }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="任务名称" prop="endTime">
                        <template #default="{ row }">
                            <span>{{ row.taskName }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="状态" prop="status">
                        <template #default="{ row }">
                            <span>{{ row.taskStatus }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column label="进度" prop="status">
                        <template #default="{ row }">
                            <span>{{ row.progress }} %</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="负责人" prop="owner"> <!-- 负责人不是创建任务的人-->
                        <template #default="{ row }">
                            <span>{{ row.createUser }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="操作" width="150" fixed="right">
                        <template #default="{ row }">
                            <div class="operation-buttons">
                                <el-button type="success" link @click="handleEdit(row)">
                                    <el-icon color="#67c23a" class="margin-r-4"><SetUp /></el-icon>
                                    <span>工作汇报</span>
                                </el-button>
                            </div>
                        </template>
                    </el-table-column>
                </el-table>

                    <div class="pagination-container">
                      
                    <el-pagination
                        v-model:current-page="currentPage"
                        v-model:page-size="pageSize"
                        :total="total"
                        :page-sizes="[10, 20, 50, 100]"
                        layout="total, sizes, prev, pager, next"
                     @size-change="handleSizeChange"
                        @current-change="handleCurrentChange"
                    />
                </div>
            </div>
        </el-dialog>

        <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />
    </div>
</template>
<script setup> //个人 任务清单
import { ref, watch ,onMounted ,reactive} from 'vue'

import { personalTaskList, workReport } from '/@/api/backend/taskManage/taskMains'

import { ElMessage } from 'element-plus'
import { SetUp } from '@element-plus/icons-vue'

// import popupForm from './popupForm.vue'  换成统一组件

import popupForm from '/@/views/backend/auth/adminLog//popupForm.vue'

import dayjs from 'dayjs'

import { getMesBaseLotNoList } from '/@/api/backend/taskManage/list'

import { layoutMainScrollbarStyle } from '/@/stores/refs'

const currentDate = ref('')
const todoTableData = ref([])

const calendar = ref(null) //考勤数据

const pageSize = ref(100) //直接取100条没烦恼
const total = ref(0)
const todoNewTableData = ref([])  //弹窗组件里面的列表
const currentPage = ref(1)
const todoDialogVisible = ref(false)
const formVisible = ref(false)
const formData = ref({})

const queryParms = reactive({
    planEndTime:"",
    planStartTime:"",
})



// 打开待办弹框
const openTodoDialog = (item,date) => {
   // console.log(item,date,"每次点击出现的这是什么东西")  // 输出 2025-09-17 每次点击出现的这是什么东西
    // 在这里我要这个东西没用 我要整个item
    currentDate.value = date
    todoDialogVisible.value = true
    // 这里可以调用API获取待办数据
    // getTodoList(date)

        // 这里可以调用API获取待办数据
    // getTodoList(date)
    // currentPage.value = 1
    queryParms.planStartTime = item.planStartTime;
 queryParms.planEndTime = item.planEndTime;
    // initDataTest(date)
     initDataTest()
}


const selectDate = val => {
//   if (!calendar.value) return
//   calendar.value.selectDate(val)

  console.log(val ," what is this ")  // prev-month  what is this
  // today  what is this 
  //index.vue:61 next-month  what is this 
//   getClockinList(jobNo.value)  //渲染当前表格数据

}


const handleSizeChange = async (size) => { //日期里面列表的分页
    pageSize.value = size
    await initDataTest()
}
const handleCurrentChange = async (page) => {
    currentPage.value = page

    await initDataTest()
}

const initData = async () => {
    const params = {
        page: 1,
        limit: 500,//pageSize.value, //这里要放大一点 ，因为 组件的数据渲染 要全量的 ，不然会少多少，但是?
        search: '',
    }
    const t = await personalTaskList(params)
    if (t.data.length) {
        todoTableData.value = t.data
    }
}


const initDataTest = async () => {  // new 2025年9月17日17:39:19 
    const params = {
        page: 1,
        limit: pageSize.value,
        planStartTime:queryParms.planStartTime,
        planEndTime:queryParms.planEndTime,
        search: '',
    }
    const t = await personalTaskList(params)
    if (t.data.length) {
        todoNewTableData.value = t.data
        total.value = t.count
    }
}

onMounted( async () => {
    
    console.log("进入个人任务清单===》页面挂载方法")
    await initData()
})


   // 判断目标日期是否在区间内
function isDateBetween(targetDate, startDate, endDate) {
    // 标准化日期，忽略时间部分
    const target = dayjs(targetDate).startOf('day'); //目标日期
    const start = dayjs(startDate).startOf('day'); //开始日期
    const end = dayjs(endDate).startOf('day'); //结束日期

    // 确定较小和较大的日期
    const minDate = start.isBefore(end) ? start : end;
    const maxDate = start.isAfter(end) ? start : end;

    // 判断目标日期是否在区间内
    return target.isSameOrAfter(minDate) && target.isSameOrBefore(maxDate);
}

const isHaveItem = (item, date) => {  //是否显示日历组件的具体日期点击事件

    return isDateBetween(date, item.planStartTime, item.planEndTime)
}

const addTask = async (formData) => {
    // console.log(formData ,"这1是工作汇报接口传入参数")

    const str = JSON.stringify(formData.problemsAndPlansToBeMade)

    formData.problemsAndPlansToBeMade = str; //需要解决的问题和计划
    formData.mesInfomationList = JSON.stringify(formData.mesInfomationList)
    //  formData.mesInfomationList 
      formVisible.value = false
    const t = await workReport(formData)
}

const rowId = ref({ id: '', projectId: '' })
const handleFormSubmit = async (formData, visible) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {

        let wHNumber =0; //这里竟然还有一个 
        if(formData.workingHoursOfToday !="" && formData.workingHoursOfToday != undefined){
                 wHNumber = Number(formData.workingHoursOfToday);
        }
     
        const data = {
            progress: formData.progress,
            taskId: rowId.value?.id,
            createTime : formData.createTime,
            projectId: formData.projectId,
            // taskContent: formData.taskContent,
            workingHoursOfToday: wHNumber, //今日工时
            productFlowState: formData.productFlowState,//制品流动状态
            problemsAndPlansToBeMade: formData.problemsAndPlansToBeMade,//需解决问题和计划
            mesInfomationList: formData.mesInfomationList,//
            todaySummary: formData.todaySummary,//当日工作内容小结
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
            otherDeptReportFile: typeof formData.otherDeptReportFile === 'string' ? formData.otherDeptReportFile : JSON.stringify(formData.otherDeptReportFile),
            reDeptReportFile: typeof formData.reDeptReportFile === 'string' ? formData.reDeptReportFile : JSON.stringify(formData.reDeptReportFile),
            personReportFile: typeof formData.personReportFile === 'string' ? formData.personReportFile : JSON.stringify(formData.personReportFile),
        }
        console.log(data,"!!!!")
        // debugger;
        await addTask(data)

       
    }

    ElMessage.success('操作成功')
    formVisible.value = visible
}



// // 编辑待办
// const handleEdit = async (row) => {
//     formVisible.value = true

//     let mesInfomationList = []
//     let params ={
//         productNos : row.productNos ,
//         projectId :  row.projectId ,
//      }
  
//     const strData= await getMesBaseLotNoList(params)

//     mesInfomationList = strData.data;
//     formData.value = { ...row,mesInfomationList }
// }

const handleEdit = async (row) => { 
    formVisible.value = true


    // console.log(row ,"这里有什么")
    rowId.value = { ...row }  //备份列表行数据

    // 调用接口获取表格数据
    let mesInfomationList = []
    let params ={
        projectId : row.projectId,
        productNos : row.productNos //.split(',') ,
     }
  
    const strData= await getMesBaseLotNoList(params)

    mesInfomationList = strData.data || [];

    
    formData.value = { ...row ,mesInfomationList }

}


</script>



<style lang="scss" scoped>
.calendarTodo {
    .header-title {
        font-size: 16px;
        font-weight: bold;
        color: #303133;
        margin: 0 10px;
        padding-left: 10px;
        padding-top: 8px;
        position: relative;
        border-bottom: 1px solid #ebeef5;
        padding-bottom: 8px;
        &:before {
            content: '';
            position: absolute;
            left: 0;
            top: 50%;
            transform: translateY(-50%);
            width: 4px;
            height: 16px;
            background-color: #409eff;
        }
    }
}
// ... rest of existing styles ...
.day-container {
    height: 100%;
    padding: 4px;

    .day-content {
        display: flex;
        flex-wrap: wrap;
        justify-content: space-between;
        overflow-y: auto;
        height: 34px;
        .todo-item {
            // width: 100%; //应该加个鼠标悬浮
                width: 49%;
            display: flex;
            align-items: center;
            padding: 4px;
            margin-bottom: 4px;
            border-radius: 4px;
            background: #f8f9fa;
            transition: all 0.3s;
            .more-text {
                font-size: 11px;
                margin-left: 4px;
                color: #303133;
                font-weight: 700;
            }
            &:hover {
                background: #f0f2f5;
            }

            .todo-status {
                width: 8px;
                height: 8px;
                border-radius: 50%;
                margin-right: 8px;

                &.completed {
                    background: #71ea35;
                }

                &.in-progress {
                    background: #f3ef03;
                }

                &.not-started {
                    background: #d4d4d4;
                }
            }

            .todo-info {
                flex: 1;
                width: 30px;

                .todo-title {
                    font-size: 12px;
                    width: auto;//new 
                    color: #303133;
                    margin-bottom: 2px;
                    white-space: nowrap;
                    overflow: hidden;
                    text-overflow: ellipsis;
                }

                .todo-time {
                    font-size: 11px;
                    color: #909399;
                }
            }
        }

        &::-webkit-scrollbar {
            width: 4px;
        }

        &::-webkit-scrollbar-thumb {
            background: #dcdfe6;
            border-radius: 2px;
        }
    }
}
</style>
