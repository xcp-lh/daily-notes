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
            style="width: 100%; height: calc(100vh - 165px)"
            row-key="id"
            lazy
            :data="tableData"
            :load="loadChildren"
            :tree-props="{ children: 'children' ,hasChildren:'hasChildren'}"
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
                               
                  
               
                            <el-button
                             v-if="scope.row.taskLevel > 0"
                              type="success"
                              size="small"
                              plain 
                              :icon="SetUp"     
                              @click="handleEdit(scope.row)">
                              任务分派
                            </el-button>
                        </div>
                    </template>
                </el-table-column>
            </el-table>
        </div>

        <!-- 分页 -->
        <!-- <div class="pagination-container">
            <el-pagination
                v-model:current-page="currentPage"
                v-model:page-size="pageSize"
                :total="total"
                :page-sizes="[10, 20, 50, 100]"
                layout="total, sizes, prev, pager, next"
                @size-change="handleSizeChange"
                @current-change="handleCurrentChange"
            />
        </div> -->

         <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />

     
        <taskDetails ref="taskDetailRef" :detailData="detailData" />

        <!-- <copyFormPop v-model:visible="copyDialogVisible" :form-data="copyForm" @submit="submitCopyForm" /> -->


    </div>
</template>

<script setup lang="ts">
import { ref , onMounted} from 'vue'

import { Tickets, SetUp, Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'


import { assignTask ,getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'

import {  taskDetail,newAssignTaskList,getWorkReportTaskByTeam,loadChildrenApi } from '/@/api/backend/taskManage/list'

import popupForm from './popupForm.vue'


import taskDetails from '/@/components/taskDetail/index.vue'
import { useAdminInfo } from '/@/stores/adminInfo'

const adminInfo = useAdminInfo()
const dialogTimelIneRef = ref(null)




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
        prop: 'taskName',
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
        isSkip:2,
        orgId: localStorage.getItem("loginOrgId")?.toString(),
        search: searchQuery.value,
    }
    // const t = await getNewTree(params)
//    const t = await newAssignTaskList(params)
     const t = await getWorkReportTaskByTeam(params)

    if (t.data.length) {
        total.value = t.count
       
        tableData.value = t.data  // 后端直接返回
     
    }else{
        tableData.value =  []
        total.value =  0
    }
}

onMounted(() =>{

    init()

})



const loadChildren = async(row,treeNode,resolve) =>{
   

   try{
      const t = await loadChildrenApi({ id : row.id , taskLevel : row.taskLevel})
     
     console.log(t ,"loadChildren")
     resolve(t.data)
   }catch(error){
    console.error("加载子节点失败")
    resolve([])
   }
}
const handleSearch = async () => {}

const handleAdd = async () => {
    init()
}

// const addTask = async (formData: any) => {



//     // const str = JSON.stringify(formData.problemsAndPlansToBeMade)

//     // console.log(str,"111111111")

//     // formData.problemsAndPlansToBeMade = str; //需要解决的问题和计划
//     // formData.mesInfomationList = JSON.stringify(formData.mesInfomationList)
//       formVisible.value = false
//     // const t = await workReport(formData)
//     const t = await assignTask(formData)
// }

const addTask = async (formData: any) => {
    const t = await assignTask(formData)
}


const showDetail = async (row: any) => {
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
}

const initDetail = async (row: any) => { 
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

const handleFormSubmit = async (formData, visible) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {
        const data = {
            taskId: rowId.value?.id,
            projectId: rowId.value.projectId,
            // 这个 ownerList有问题 ， 选择的时候 有时候会有异常
            ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
        }
        await addTask(data)
    }
    await init() // 重新加载数据
    ElMessage.success('操作成功')
    formVisible.value = visible
}

const handleEdit = async (row :any) => {
    formVisible.value = true
    rowId.value = { ...row }
    formData.value = { ...row }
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
