<template>
    <div class="calendarTodo">
        <div class="header-title">工作待办</div>
        <!-- 日历 -->
        <el-calendar v-model="currentDate" @panel-change="onPanelChange"> <!-- 必须绑定要 el-calendar 的这个标签上,这个目前有bug -->
            <template  #date-cell="{ data }">
                <div class="day-container">
                    <div class="day-header">

                        <!-- 每个具体日期的值-->
                        <span> {{ data.day.split('-').slice(1).join('-') }}</span>

                                <!-- <span> {{ data.month.slice(1) }}</span> -->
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
                            <div class="todo-item" @click="openTodoDialog(data.day)" v-if="isHaveItem(item, data.day)">
                                 <!-- <div class="todo-item" @click="openTodoDialog(data.day)">   -->
                                <div
                                    :class="[
                                        'todo-status',
                                        item.progress === 100 ? 'completed' : item.progress === 0 ? 'not-started' : 'in-progress',
                                    ]"
                                ></div>
                                <div class="todo-info">
                                    <div class="todo-title">{{ item.jobContent || '-' }}</div>
                                </div>
                            </div>
                        </template>
                    </div>
                </div>
            </template>
        </el-calendar>
        <div style="display: none;"> {{ displayYearMonth }}</div>
        <!-- 待办事项管理弹框 -->

        <el-dialog v-model="todoDialogVisible" title="待办事项管理" width="80%" :close-on-click-modal="false">
            <div class="todo-dialog-content">
                <div class="search-container">
                    <el-input
                        style="width: 240px; margin-bottom: 8px"
                        v-model="searchQuery"
                        placeholder="负责人"
                        clearable
                        size="small"
                        @clear="handleSearchClear"
                        @keyup.enter="handleSearch"
                    >
                        <template #append>
                            <el-button :icon="Search" @click="handleSearch" />
                        </template>
                    </el-input>
                </div>
                <!--        :data="todoTableData"-->
                <el-table
                    :data="todoNewTableData"
                    border
                    style="width: 100%; height: 400px; overflow-y: auto"
                    :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
                >

                    <el-table-column label="项目名称" prop="topTaskName"> <!--topTaskName 顶级任务名称-->
                        <template #default="{ row }">
                            <span>{{ row.topTaskName || '-' }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column label="任务名称" prop="taskName">
                        <template #default="{ row }">
                            <span class="clickable-text" @click="initDetail(row)">{{ row.taskName || '-' }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="创建时间" prop="startTime">
                        <template #default="{ row }">
                            <span>{{ row.createTime }}</span>
                        </template>
                    </el-table-column>

                    <!-- <el-table-column label="任务内容" prop="endTime">
                        <template #default="{ row }">
                            <span>{{ row.jobContent || '-' }}</span>
                        </template>
                    </el-table-column> -->

                    <el-table-column label="附件" prop="filePath">
                        <template #default="{ row }">
                            <div v-if="row.filePath">
                                <template v-for="item in getPathSrc(row.filePath)" :key="item.filePath">
                                    <!-- <el-link style="font-size: 12px" type="success" @click="formatUrl(item.filePath)" target="_blank">{{
                                        item.fileName
                                    }}</el-link> -->
                                        <!-- 用以下组件替换之前的EL-LINK -->
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                            </div>
                            <div v-else>-</div>
                        </template>
                    </el-table-column>
                    <el-table-column label="状态" prop="status">
                        <template #default="{ row }">
                            <span>{{ row.progress }} %</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="负责人" prop="owner">
                        <template #default="{ row }">
                            <span>{{ row.createUser }}</span>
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

        <!-- <viewAnyFile :fileUrl="fileUrl" ref="viewAnyFileRef" /> -->

                <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" />
        <!--工作汇报详情  多条数据版-->
      
         <TaskReportDialog ref="reportDialog"   v-model:visible="dialogVisible"/>
         
    </div>
</template>


<script setup>
import { ref ,onMounted ,watch , reactive,computed} from 'vue'
import dialogTimelIne from '/@/components/dialogTimelIne/index0928.vue'
import { getProjectDailyProgress , getAllCalendarList,getProjectDailyDetail} from '/@/api/backend/taskManage/list'
import { ElMessage } from 'element-plus'



import TaskReportDialog  from '/@/components/dialogTimelIne/index.vue'
import AttachmentList from '/@/components/AttachmentList/index.vue'


import { Search } from '@element-plus/icons-vue'
import { workReport, getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'

const baseURL = import.meta.env.VITE_BASE_API // api的base_url
const props = defineProps({
    projectId: {
        type: String,
        default: '',
    },
})

const fileUrl = ref('')
const viewAnyFileRef = ref(null)

// const currentDate = ref('') // old
/*** 1.默认值绑定当前日期 */
const currentDate = ref(new Date())  //当前选中日期
const panelDate = ref(new Date())  //当前日历面板显示的年月

const todoTableData = ref([])  //全部数据的待办任务表格数据

const todoNewTableData = ref([]) 
const reportDialog = ref()   // 2025年10月21日16:29:41 
const dialogTimelIneRef = ref(null) //new
const detailData = ref([]) //new
const currentPage = ref(1)
const pageSize = ref(88) //直接取100条没烦恼
const total = ref(0)
const todoDialogVisible = ref(false)
const searchQuery = ref('')


const queryParms = reactive({
    month:"",
    projectId:"",
    owner :'', //甘特图组件的负责人
    managerNames:'', // 甘特图组件的管理负责人
})

/**** 2. 计算 年+ 月 */

const displayYearMonth = computed(()=>{  //要在template中 使用才会执行

    const year = panelDate.value.getFullYear()
    const month = panelDate.value.getMonth() + 1 //月份从0开始 记得 +1

    const str =`${year}-${month < 10 ? '0' + month :month}`;

        // console.log(str,"为什么这里没进入计算") //因为必须要在template中使用到
    return  str
})

onMounted(() => {
 

    initData()
    // const defaultMonth = currentDate.value.getMonth() + 1
        // console.log(defaultMonth,"initData执行完后的一行代码")
    // console.log(yearMonth) //这里目前拿不到值 ，应该是日历组件还没有渲染出来

        panelDate.value = currentDate.value;
})


const onPanelChange =(date) =>{

    console.log("1 触发了没")
}

function viewReports(data) {

    reportDialog.value.openDialog(data)  //打卡工作汇报列表弹窗组件
}

const openInitOctober =  (date) => { //点击具体日期只查当天的

    const params = {
        ProjectId:  '', // queryParms.projectId, 
        StartTime:  date,
        EndTime:  date+" 23:59:59",
        departmentType :1,
        page: 1,
        managerNames: queryParms.managerNames !='' ? queryParms.managerNames:'', //管理负责人
        owner: queryParms.owner !='' ? queryParms.owner:'', 
        limit: 500,//pageSize.value,
        key: '',
    }

    // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理
     getProjectDailyDetail(params).then(res =>{

        // console.log("执行Next逻辑 ：接口返回结果:" ,res.data)
        
          viewReports(res.data)  // 执行Next逻辑 
     }).catch(err =>{

        console.log("获取数据失败" ,err)
     })

     return []
    // return returnData
}

const handleSizeChange = (size) => {
    pageSize.value = size
    initData(props.projectId)
}
const handleCurrentChange = (page) => {
    currentPage.value = page
    console.log(props ,"handleCurrentChange 整个props有什么 有日期吗")
    initData(props.projectId)
}


const initDetail = async (row) => { //进入汇报记录页面
        // console.log(row,"传的ID有问题")
    dialogTimelIneRef.value.showDialog()
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        TaskId:   row.taskId,
        //  TaskId:   '4e1b9edd-5ff8-4007-8102-3bc90361d695', //这里可以 就是row.id不知道对不对
        ProjectId: row.projectId,
    }
    console.log(row.id,"taskId")
    const t = await getTaskSubmitLo(params)
    detailData.value = t.data
}

// 打开待办弹框  || 打开工作汇报记录 
const openTodoDialog = (date) => {
    currentDate.value = date
    // console.log(date ,"具体日期")  // console 输出格式：2025-09-12
    // console.log("点击待办的日历数据？")
    // todoDialogVisible.value = true
    
    currentPage.value = 1
    queryParms.month = date;

    // initDataTest(date)  //9月的版本
       //10月的版本
    openInitOctober(date)
}

const initData = async (ProjectId) => {
 
    const params = {
        ProjectId: props.projectId,
        StartTime: '',//displayYearMonth._value, 取消初始化默认加时间查询,
        EndTime: '',
        departmentType :1,
        page: currentPage.value,
        orgId : localStorage.getItem("loginOrgId").toString(),
        limit: 500,//pageSize.value,
        jobNo: searchQuery.value,
    }

    queryParms.projectId =  props.projectId;
     queryParms.month =  params.StartTime;
    //  console.log(queryParms,"这里面到底是什么东西")
    if( queryParms.month!= "" ){
        params.StartTime = queryParms.month
    }

    // console.log(params,"请求详细信息参数")
    //const t = await getProjectDailyProgress(params)  // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理

    // const t = await getProjectDailyDetail(params) //
     const t = await getAllCalendarList(params) //  用于解决第一次加载日历数据慢的问题
    if (t.data.length) {
        todoTableData.value = t.data  
        total.value = t.count
    }
}

const initDataTest = async (date) => { //点击具体日期只查当天的
    const params = {
        ProjectId: '',
        StartTime: date,
        EndTime: date === undefined?'' : date+" 23:59:59",  // undefined 23:59:59
        page: currentPage.value,
        departmentType :1,
        limit: 199,//pageSize.value,
        jobNo: searchQuery.value,
    }

    queryParms.projectId =  props.projectId;
     queryParms.month =  params.StartTime;


    console.log(params,"所有项目 ---请求详细信息参数")
    const t = await getProjectDailyDetail(params)  // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理
    if (t.data.length) {
        todoNewTableData.value = t.data  
        total.value = t.count
    }else{
        // console.log("空数据 -怎么表格里面还有数据年 ")
        todoNewTableData.value = []
        total.value = 0
    }
}



const handleSearch = () => {  //模态框里面的查询
    currentPage.value = 1
    initDataTest(queryParms.month)
}
const handleSearchClear = () => {
    searchQuery.value = ''
    currentPage.value = 1
    // initDataTest()
}

const isHaveItem = (item, date) => { //判断日历组件的日期单元格 是否显示对应的点击事件
    
    if (item.createTime.includes(date)) {
        // console.log(date,"这个方法是干啥的true")
        return true
    }
    //    console.log(date,"false")
    return false
}

const getPathSrc = (arr) => {
    if (arr) {
        const tt = JSON.parse(arr)
        return tt
    } else {
        return '-'
    }
}



// 定义查询逻辑 , 接收父组件传递的参数  2025年10月21日16:59:39 
const queryTodoList = async (params) =>{  //点击甘特图组件里面的搜索 触发的方法

    // queryParms.month  这个时间在 这个页面 是有问题的
    // console.log(params,"执行工作待办查询")
    // initData()
    queryParms.owner = params.owner
    queryParms.managerNames = params.managerNames
    let thisParams ={
        page : 1,
        limit : 100,
        owner : queryParms.owner,
        managerNames : queryParms.managerNames  //输出这个管理负责人的下面的数据
    }
    // const t = await  getProjectDailyDetail(thisParams) 
     const t = await  getAllCalendarList(thisParams) 

    
    if (t.data.length) {
    
        //   ElMessage.success(t.data)
        todoTableData.value = t.data  
        total.value =   t.count
    }else{
       todoTableData.value = []
       total.value =  0   
    }
  
}

// 将查询方法暴露给父组件
defineExpose({
    queryTodoList
})

</script>
<style lang="scss" scoped>
.calendarTodo {
    .pagination-container {
        margin-top: 8px;
        text-align: right;
        display: flex;
        justify-content: flex-end;
        :deep(.el-pagination) {
            margin-left: auto;
        }
    }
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
        height: 54px;
        .todo-item {
            height: 24px;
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
                width: 30px;
                flex: 1;

                .todo-title {
                    font-size: 12px;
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
