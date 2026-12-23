
<template>
    <div class="default-main ba-table-box" :style="layoutMainScrollbarStyle">
        <!-- 表格工具栏 -->
        <div class="table-header">
              <div class="search-row"> 
            <el-input v-model="project_name" placeholder="项目名称..." style="width: 200px"  />

            &nbsp; &nbsp;
            <el-input v-model="searchForm.taskName" placeholder="任务名称..." style="width: 200px" />

            &nbsp; &nbsp; <!--  @input="handleSearch" -->
            <el-input v-model="searchForm.ownerNames" placeholder="负责人.." style="width: 200px"/>

               &nbsp; &nbsp;
             <el-input v-model="searchForm.managerNames" placeholder="管理负责人.." style="width: 200px"/>

               &nbsp; &nbsp;
            <el-input v-model="searchForm.directSuperior" placeholder="直属上级.." style="width: 200px"/>
               &nbsp; &nbsp;
        <el-input v-model="searchForm.approvalName" placeholder="审核人.." style="width: 200px"/>
               &nbsp; &nbsp;
            <!-- <el-form-item label="开始时间" prop="planStartTimeRange">
                <el-date-picker v-model="searchForm.planStartTimeRange" type="daterange"
                range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
                format="YYYY-MM-DD" value-format="YYYY-MM-DD" clearable style="width: 335px" />
            </el-form-item> -->

                       <el-form-item label="已处理项类型" prop="logContent" style="margin-left: 35px;">
            <el-select v-model="searchForm.logContent" clearable style="width: 180px">
                <el-option label="全部" value="" />
                <el-option label="审核通过" value="审批" />
                <el-option label="驳回" value="驳回" />

            </el-select>
            </el-form-item>
        
        </div>

 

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
            height="800"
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
                :fixed="item.fixed"
                :formatter="item.formatter"
                :align="item.align || 'left'"
                :sortable="item.sortable"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
                <template #default="scope" >
                    <div class="display-center" v-if="item.prop === 'operation'" >
                        <!-- <el-button type="primary" size="small" plain :icon="Tickets" @click="showtaskDetail(scope.row)">详情</el-button> -->
                        <!-- <el-button type="primary" size="small" plain :icon="Tickets" @click="initDetail(scope.row)">汇报记录</el-button> -->
                        <!-- <el-button type="success" size="small" plain :icon="SetUp" @click="handleEdit(scope.row)">详情</el-button> -->
                          <el-button type="success" size="small" plain :icon="SetUp" @click="initDetail(scope.row)">详情</el-button>

                       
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
                :page-sizes="[10, 20, 50, 100,500]"
                layout="total, sizes, prev, pager, next"
                @size-change="handleSizeChange"
                @current-change="handleCurrentChange"
            />
        </div>

        <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />

        <!-- <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" /> -->

        <taskDetails ref="taskDetailRef" :detailData="detailData" />

             <dialogTimelIne ref="dialogTimelIneRef" 
        :detailData="detailData" 
         :necessaryData="necessaryData" 
         :approvalHistory="approvalHistory" 
          :linefilePath="linefilePath" />
    </div>
</template>

<script setup lang="ts">
import { ref ,onMounted,reactive } from 'vue'

import { Tickets, SetUp, Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getTaskSubmitLo,GetTaskLogById } from '/@/api/backend/taskManage/taskMains'
import { layoutMainScrollbarStyle } from '/@/stores/refs'

import { getAllProcessedTask,approveTask } from '/@/api/backend/taskManage/taskMains'
import {  taskDetail} from '/@/api/backend/taskManage/list'
import popupForm from './popupForm.vue'
// import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'
import dialogTimelIne from '/@/components/dialogTimelIne/index0928.vue'
import taskDetails from '/@/components/taskDetail/index.vue'
import { useAdminInfo } from '/@/stores/adminInfo'
import dayjs from 'dayjs'

const userInfo = useAdminInfo();
const dialogTimelIneRef = ref(null)
const detailData = ref([])
// 接收父组件传递的唯一标识（用于隔离实例，可选)
// const dialogTimelIneRef = ref(null)
const taskDetailRef = ref(null)
const formData = ref({})
const searchQuery = ref('')
const project_name = ref('')
const managerNames = ref('')
const formVisible = ref(false)
const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const rowId = ref({ id: '', projectId: '' })

// 搜索表单
const searchForm = reactive({
    taskName: '',
    orgId:'',
    ownerNames: '', 
    approvalName: '', 
    managerNames: '', // 管理负责人
    directSuperior: '',
    logContent:"",
    projectSubName: '',  // 绑定项目简称下拉选择值
    projectNo: '',       // 绑定项目编号下拉选择值
    planStartTimeRange: [] as string[],
    planEndTimeRange: [] as string[],
})

const necessaryData = {
    projectId :'',
    taskName:'',
    sort :0,
    taskId:'',
    ownerNames:'', //项目负责人
    productNos :''
}

const linefilePath = ref('')
const approvalHistory = ref([
])

const cloumns = [
    {
        label: '序号',
        prop: 'index',
        width: '60px',
         fixed:'left',
        align: 'center',
        formatter: (row: any, column: any, cellValue: any, index: number) => {
            return index + 1
        },
    },
    {
        label: '项目名称',
        width: '300px',
        fixed:'left',
        prop: 'topTaskName',
    },

    {
        label: '任务名称',
        width: '180px',
        fixed:'left',
        prop: 'taskName',
    },

        {
        label: '负责人', 
        prop: 'ownerNames',
        showOverflowTooltip: true,
    },
        {
        label: '管理负责人', 
          width: '130px',
        prop: 'managerNames',
        showOverflowTooltip: true,
    },
    {
        label: '直属上级', 
        prop: 'bak3',
        width: '110px',
        showOverflowTooltip: true,
    },
    {
        label: '开始时间',
        width: '150px',
        prop: 'startTime',
        formatter: (row: any) => {

          return dayjs(row.startTime).format('YYYY-MM-DD')
 
        }
    },
    {
        label: '结束时间',
        width: '150px',
        prop: 'endTime',
        formatter: (row: any) => {

            // console.log( dayjs(row.planEndTime).format('YYYY-MM-DD'),"AAA")
          return dayjs(row.endTime).format('YYYY-MM-DD')
 
        }
    },

    {
        label: '提交人', // 其实就是任务负责人 【】
        prop: 'ownerNames',
    },
        {
        label: '接收时间',
                  width: '170px',
        prop: 'subTime',
    },
        {
        label: '审核人',
        prop: 'approvalName',
    },
        {
        label: '审核时间',
         width: '150px',
         sortable:true,
        prop: 'createTime',
    },
  
        {
        label: '已处理项',
      width: '110px',
        prop: 'logContent',
    },
    {
        label: '操作',
        prop: 'operation',
        fixed: 'right',
        width: '270px',
    },
]

const init = async () => {
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        orgId: localStorage.getItem("loginOrgId")?.toString(),
        // search: searchQuery.value,
        project_name : project_name.value,
        ownerNames : searchForm.ownerNames,
        managerNames : searchForm.managerNames,
         approvalName : searchForm.approvalName,
        logContent : searchForm.logContent,
        task_name : searchForm.taskName,
        directSuperior : searchForm.directSuperior,
    }
    const t = await getAllProcessedTask(params)
    if (t.data.length) {
        total.value = t.count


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

const initDetail = async (row) => {

    dialogTimelIneRef.value.showDialog()
    const params = {
        page: currentPage.value,
        limit: 300, //
        TaskId: row.taskId,
    }

    const tResult = await getTaskSubmitLo(params)
    detailData.value = tResult.data

    const historyResult = await GetTaskLogById(params)
    // console.log(historyResult,"data")
    approvalHistory.value  = historyResult.data

    const tt = await taskDetail({ id: row.taskId })

    // if(tt.result.projectId){
       
    //     necessaryData.projectId = tt.result.projectId
    //     necessaryData.productNos = tt.result.productNos
    //     necessaryData.taskName = tt.result.taskName
    //     necessaryData.ownerNames = tt.result.ownerNames
    //     necessaryData.sort = tt.result.sort
    //     necessaryData.taskId =  row.id
  
    // }

   
    if (tt.result.filePath) {
        linefilePath.value = JSON.parse(tt.result.filePath)
    }
}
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

// const handleEdit = async (row: any) => {
//     formVisible.value = true
//     rowId.value = { ...row }
//     formData.value = { ...row }
// }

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

    .search-row {
                    display: flex;
                    flex-wrap: wrap;
                    align-items: center;
                    margin-bottom: 8px;

                    .el-form-item {
                        margin-right: 24px;
                        margin-bottom: 8px;

                        .el-form-item__label {
                            font-weight: 500;
                            color: #606266;
                            margin-right: 8px;
                        }
                    }
                }
</style>
