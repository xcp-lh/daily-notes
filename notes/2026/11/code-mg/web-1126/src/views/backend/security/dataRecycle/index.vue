<!-- 任务管理--任务审批 2025年11月11日11:56:55 -->
<template>
    <div class="default-main ba-table-box" :style="layoutMainScrollbarStyle">
        <!-- 表格工具栏 -->
        <div class="table-header">
            <el-input v-model="searchQuery" placeholder="任务名称..." style="width: 200px" @input="handleSearch" />

            &nbsp; &nbsp;
             <el-input v-model="managerNames" placeholder="管理负责人.." style="width: 200px" @input="handleSearch" />
               &nbsp; &nbsp;
            <el-button type="primary" @click="handleAdd">
                <el-icon><Search /></el-icon>搜索
            </el-button>

            <el-button type="primary" @click="handleAdd">
                <el-icon><Search /></el-icon>刷新
            </el-button>
        </div>
        <!-- 表格主体 -->
        <el-table
            stripe
            :data="tableData"
            border
            style="width: 100%"
            :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
            :default-sort="{ prop: 'startTime', order: 'descending' }"
        >
            <el-table-column
                v-for="(item, index) in cloumns"
                :key="index"
                :prop="item.prop"
                :label="item.label"
                :width="item.width"
                :formatter="item.formatter"
                :align="item.align || 'left'"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
                <template #default="scope">
                    <div class="display-center" v-if="item.prop === 'operation'">
                        <!-- <el-button type="primary" size="small" plain :icon="Tickets" @click="showtaskDetail(scope.row)">详情</el-button> -->
                        <!-- <el-button type="primary" size="small" plain :icon="Tickets" @click="initDetail(scope.row)">汇报记录</el-button> -->
                        <el-button type="success" size="small" plain :icon="SetUp" @click="handleEdit(scope.row)">审批</el-button>

                       
                    </div>
                </template>
            </el-table-column>
        </el-table>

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
import { ref ,onMounted } from 'vue'

import { Tickets, SetUp, Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'

import { layoutMainScrollbarStyle } from '/@/stores/refs'

import { getApproveTaskList, approveTask } from '/@/api/backend/taskManage/taskMains'
import { taskDetail } from '/@/api/backend/taskManage/list'

import popupForm from './popupForm.vue'
import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'
import taskDetails from '/@/components/taskDetail/index.vue'
import { useAdminInfo } from '/@/stores/adminInfo'

const userInfo = useAdminInfo();
const dialogTimelIneRef = ref(null)
const detailData = ref([])

const taskDetailRef = ref(null)
const formData = ref({})
const searchQuery = ref('')
const managerNames = ref('')
const formVisible = ref(false)
const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(50)
const total = ref(0)
const rowId = ref({ id: '', projectId: '' })

const cloumns = [
    {
        label: '序号',
        prop: 'index',
        width: '60px',
        align: 'center',
        formatter: (row: any, column: any, cellValue: any, index: number) => {
            return index + 1
        },
    },
    {
        label: '项目名称',
        width: '300px',
        prop: 'topTaskName',
    },

    {
        label: '任务名称',
        width: '180px',
        prop: 'taskName',
    },

    // {
    //     label: '任务进度',
    //     prop: 'progress',
    //     formatter: (row: any) => {
    //         return row.progress + '%'
    //     },
    // },
    {
        label: '开始时间',
        width: '120px',
        prop: 'planStartTime',
    },
    {
        label: '结束时间',
        width: '120px',
        prop: 'planEndTime',
    },
    // {
    //     label: '创建人',
    //     prop: 'createUser',
    //     showOverflowTooltip: true,
    // },
    {
        label: '负责人', 
        prop: 'ownerNames',
        width: '100px',
        showOverflowTooltip: true,
    },
    {
        label: '直属上级', 
        prop: 'bak3',
        width: '100px',
        showOverflowTooltip: true,
    },
    {
        label: '任务状态',
        prop: 'taskStatus',
        width: '180px',
        formatter: (row: any) => {

            if(row.taskLabel ==="工艺开发项目" ||  row.taskLabel ==="工艺实验项目"){
                        //    console.log(row," 看能不能拿到taskLabel的数据")

                return '已完成(待管理负责人审核)'
            }
            else if(row.taskLabel ==="二极管研发项目" ||  row.taskLabel ==="封装研发项目" ||    row.taskLabel ==="MOS研发项目"
             ||  row.taskLabel ==="设备导入项目" ||     row.taskLabel ==="芯片其他研发项目"){
                    if(row.taskStatus ==='已完成'){
                        return '已完成(待管理负责人审核)'
                    }
                    else if(row.taskStatus ==='已完成(待直属上级审核)'){
                        return row.taskStatus 
                    }else{
                         return row.taskStatus 
                    }
            }
            else{//电源的
                    if(row.taskStatus ==='已完成'){
                        return '已完成(待负责人审核)'
                    }
                    else if(row.taskStatus ==='已完成(待部门领导审核)'){
                        return row.taskStatus 
                    }
            }


            
            return "未知"
        },
    },
    {
        label: '待审核人', // 
        prop: 'approvalName',
        width: '180px',
        showOverflowTooltip: true,
    },
        {
        label: '接收时间', // 
        prop: 'subTime',
        width: '180px',
        showOverflowTooltip: true,
    },
    // {
    //     label: '任务内容',
    //     prop: 'taskContent',
    //     formatter: (row: any) => {
    //         return row.taskContent || '-'
    //     },
    // },
    {
        label: '操作',
        prop: 'operation',
        width: '270px',
    },
]

const init = async () => {
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        orgId: localStorage.getItem("loginOrgId")?.toString(),
        search: searchQuery.value,
        managerNames : managerNames.value
    }
    const t = await getApproveTaskList(params)
    if (t.data.length) {
        total.value = t.count
       
        userInfo.setApprovalCount ( t.count)
        tableData.value = t.data.sort((a, b) => {
            return b.sort - a.sort || new Date(b.planStartTime).getTime() - new Date(a.planStartTime).getTime()
        })

        ElMessage.success("操作成功")
    }else{
        total.value = 0
        tableData.value = []
    }
}

onMounted(() =>{

    init()
})

const handleSearch = async () => {
     init()
}

const handleAdd = async () => {
    init()
}


// this is approveTask  API
const addTask = async (formData: any) => {
    const data = {
        taskId: rowId.value?.id,
        projectId: rowId.value?.projectId,
        approveStatus: formData.approveStatus,
        taskStatus: formData.taskStatus,
        orgId:localStorage.getItem("loginOrgId")?.toString(),
        approveContent: formData.approveContent,
    }

    console.log(data,"审核提交参数")
     await approveTask(data)
}

// const showtaskDetail = async (row: any) => {
//     const t = await taskDetail({ id: row.id })
//     detailData.value = t.result
//     taskDetailRef.value.showDialog()
// }

// const initDetail = async (row: any) => {
//     dialogTimelIneRef.value.showDialog()
//     const params = {
//         page: currentPage.value,
//         limit: pageSize.value,
//         TaskId: row.id,
//         ProjectId: row.projectId,
//     }
//     const t = await getTaskSubmitLo(params)
//     detailData.value = t.data
// }

const handleFormSubmit = async (formData: any, visible: boolean) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {
        // const data = {
        //     taskId: rowId.value?.id,
        //     projectId: rowId.value.projectId,
        //     ownerList: formData.ownerList,
        // }
        await addTask(formData)
    }
    await init() // 重新加载数据
    ElMessage.success('操作成功')
    formVisible.value = visible
}

const handleEdit = async (row: any) => {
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
    height: 100%;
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
