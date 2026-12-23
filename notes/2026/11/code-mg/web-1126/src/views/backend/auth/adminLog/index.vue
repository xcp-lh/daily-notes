 <!-- 任务执行====> 工作汇报-->
<template>
    <div class="default-main ba-table-box">
        <!-- 表格工具栏 工作汇报页面-->
        <div class="table-header">
            <el-input v-model="searchQuery" placeholder="搜索..." style="width: 200px" @input="handleSearch" />
            <el-button type="primary" @click="handleAdd">
                <el-icon><Search /></el-icon>搜索
            </el-button>
        </div>
        <!-- 表格主体 -->
        <!-- <el-table stripe :data="tableData" border style="width: 100%" :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }">
            <el-table-column v-for="(item, index) in cloumns" :key="index" :prop="item.prop" :label="item.label">
                <template #default="scope">
                    <div class="display-center" v-if="item.prop === 'operation'">
                        <el-button type="primary" size="small" @click="initDetail(scope.row)">
                            <el-icon class="margin-r-4"><Tickets /></el-icon>详情
                        </el-button>
                        <el-button type="primary" size="small" color="#67c23a" @click="handleEdit(scope.row)">
                            <el-icon color="#fff" class="margin-r-4"><SetUp /></el-icon>
                            <span style="color: #fff">工作汇报</span>
                        </el-button>
                    </div>
                </template>
            </el-table-column>
        </el-table>       default-expand-all   -->
        <div class="ba-table-scrollbar">
            <el-table
                stripe
                row-key="id"
            
                :data="tableData"
                :tree-props="{ children: 'children' ,hasChildren :'hasChildren'}"
                style="width: 100%"
                :default-sort="{ prop: 'planStartTime', order: 'descending' }"
                :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
            >
                <el-table-column
                    v-for="(item, index) in cloumns"
                    :key="index"
                    :prop="item.prop"
                    :label="item.label"
                    :width="item.width"
                    :formatter="item.formatter"
                    :fixed="item.fixed"
                    :show-overflow-tooltip="item.showOverflowTooltip"
                >
                    <template #default="scope">
                        <div class="display-center" v-if="item.prop === 'operation'">
                            <el-button type="primary" size="small" plain :icon="Tickets" @click="showDetail(scope.row)">详情</el-button>
                                         <!--取消1,2级节点的工作汇报-->
                            <el-button
                              v-if="scope.row.taskLevel > 0"
                             type="primary" size="small" plain :icon="Tickets" @click="initDetail(scope.row)">汇报记录</el-button>
               
                            <el-button
                             v-if="scope.row.taskLevel > 1"
                              type="success"
                              size="small"
                              plain 
                              :icon="SetUp"     
                              @click="handleEdit(scope.row)">
                              工作汇报
                            </el-button>
                        </div>
                    </template>
                </el-table-column>
            </el-table>
        </div>

        <!-- 分页 -->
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

        <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />
        <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" />
        <taskDetails ref="taskDetailRef" :detailData="detailData" />


    </div>
</template>

<script setup lang="ts">
import { ref , onMounted} from 'vue'

import { Tickets, SetUp, Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'


import { workReport, getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'

import {  getNewTree ,taskDetail,getMesBaseLotNoList } from '/@/api/backend/taskManage/list'

import popupForm from './popupForm.vue'
// import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'
import dialogTimelIne from '/@/components/dialogTimelIne/index0928.vue'  //组件文件夹下 只允许有一个index.vue文件夹

import taskDetails from '/@/components/taskDetail/index.vue'
import { useAdminInfo } from '/@/stores/adminInfo'

const adminInfo = useAdminInfo()
const dialogTimelIneRef = ref(null)

// const popupForms = ref(null)


const taskDetailRef = ref(null)
const detailData = ref([])
const formData = ref({})
const searchQuery = ref('')
const formVisible = ref(false)
const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const rowId = ref({ id: '', projectId: '' })




const cloumns = [
    {
        label: '项目名称',
        // prop: 'name', 这里又是name 服了
                prop: 'taskName',
        // width: '180px',
        width: '320px',
        showOverflowTooltip: true,
    },
    {
        label: '项目进度',
        prop: 'progress',
        formatter: (row: any) => {
            return `${row.progress}%`
        },
    },
    {
        label: '计划开始时间',
        prop: 'planStartTime',
        width: '160px',
        showOverflowTooltip: true,
    },
    {
        label: '计划结束时间',
        prop: 'planEndTime',
        width: '160px',
        showOverflowTooltip: true,
    },
    {
        label: '开始时间',
        prop: 'startTime',
        formatter: (row: any) => {
            return row.startTime || '-'
        },
        showOverflowTooltip: true,
    },
    {
        label: '结束时间',
        prop: 'endTime',
        formatter: (row: any) => {
            return row.endTime || '-'
        },
        showOverflowTooltip: true,
    },
    // {
    //     label: '创建人',
    //     prop: 'createUser',
    // },
    {
        label: '负责人',
        prop: 'ownerNames',
        showOverflowTooltip: true,
    },
    {
        label: '任务状态',
        prop: 'taskStatus',
    },
    // {
    //     label: '节点层级',   //这里是在前端计算的
    //     prop: 'level',
    // },
    {
        label: '操作',
        prop: 'operation',
        width: 280,
        fixed: 'right',
    },
]



const init = async () => {
    const params = {
        // page: currentPage.value,
        // limit: pageSize.value,
        orgId:localStorage.getItem("loginOrgId")?.toString(),
        search: searchQuery.value,
    }
    const t = await getNewTree(params)

    if (t.data.length) {
        total.value = t.count
        // tableData.value = t.data
        // tableData.value = buildTree(t.data)
        tableData.value = t.data  // 后端直接返回
        // console.log( tableData.value ,"96969696")
    }else{
        tableData.value =  []
        total.value =  0
    }
}

onMounted(() =>{

    init()
    // console.log("执行挂载方法")
})


const handleSearch = async () => {}

const handleAdd = async () => {
    init()
}

const addTask = async (formData: any) => {
    console.log(formData ,"这1是工作汇报接口传入参数")
   // if(formData.projectId ===""){
    //    ElMessage.warning('项目ID不能为空')
    //    return 
   // }

    const str = JSON.stringify(formData.problemsAndPlansToBeMade)

    formData.problemsAndPlansToBeMade = str; //需要解决的问题和计划
    formData.mesInfomationList = JSON.stringify(formData.mesInfomationList)
    //  formData.mesInfomationList 
      formVisible.value = false
    const t = await workReport(formData)
}

const showDetail = async (row: any) => {
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
}

const initDetail = async (row: any) => { //进入汇报记录页面
    dialogTimelIneRef.value.showDialog()
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        TaskId: row.id,
        ProjectId: row.projectId,
    }
    const t = await getTaskSubmitLo(params)
    detailData.value = t.data
}

const handleFormSubmit = async (formData: any, visible: boolean) => {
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
            taskContent: formData.taskContent,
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
        // console.log(data,"!!!!")
        // debugger;
        await addTask(data)

    
    }
    // await init() // 重新加载数据   工作汇报提交后 不刷新整个列表页（因为会它自动树形节点展开）
    ElMessage.success('操作成功')
    formVisible.value = visible
}

const handleEdit = async (row: any) => { //工作汇报弹窗
    formVisible.value = true
    rowId.value = { ...row }  //备份列表行数据

    // 调用接口获取表格数据
    let mesInfomationList = []
    let params ={
        projectId : row.projectId,
        productNos : row.productNos //.split(',') ,
     }
  
    const strData= await getMesBaseLotNoList(params)

    mesInfomationList = strData.data || [];

    // 【关键】 给formData复制：明确拆分3个部分，不混合
    // console.log(row.rootProductNos ,"继承根节点的产品编号")
    // formData.value = { ...row ,mesInfomationList ,problemsAndPlansToBeMade}

    
    formData.value = { ...row ,mesInfomationList }

}

const handleSizeChange = (val: number) => {
    pageSize.value = val
    init()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    init()
}
</script>

<style scoped lang="scss">
.ba-table-scrollbar {
    overflow-y: auto;
    height: calc(100vh - 200px); /* Adjust height as needed */
}
.display-center {
    display: flex;
    align-items: center;
}
.margin-r-4 {
    margin-right: 4px;
}
.table-header-operate {
    margin-left: 12px;
    margin-bottom: 10px;
}
.table-header {
    margin-bottom: 10px;
}
.table-header-operate-text {
    margin-left: 6px;
}
.ba-table-box {
    background-color: #fff;
    padding: 8px;
    border-radius: 4px !important;
    height: calc(100vh - 120px);
    overflow: hidden;
}
.pagination-container {
    margin-top: 8px;
    text-align: right;
    display: flex;
    justify-content: flex-end;
    :deep(.el-pagination) {
        margin-left: auto;
    }
}
</style>
