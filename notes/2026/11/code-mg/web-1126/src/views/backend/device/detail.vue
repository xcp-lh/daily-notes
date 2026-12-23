<template>

    <div class="default-main ba-table-box">
        <div class="small-panel-box"> 
            <el-row :gutter="8">
                <el-col :sm="12" :lg="6">
                    <div class="small-panel user-reg suspension">
                        <div class="small-panel-title">进行中</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#8595F4" size="20" name="fa fa-line-chart" />
                                <el-statistic :value="inProgress" :value-style="statisticValueStyle" />
                            </div>
                            <!-- <div class="content-right">+14%</div> -->
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel file suspension">
                        <div class="small-panel-title">已完成</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#AD85F4" size="20" name="fa fa-file-text" />
                                <el-statistic :value="completed" :value-style="statisticValueStyle" />
                            </div>
                            <!-- <div class="content-right">+80%</div> -->
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel users suspension" >
                        <div class="small-panel-title">超期项目</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#74A8B5" size="20" name="fa fa-users" />
                                <el-statistic :value="overDue" :value-style="statisticValueStyle" />
                            </div>
                            <!-- <div class="content-right">+28%</div> -->
                        </div>
                    </div>
                </el-col>
    
            </el-row>
        </div>

      <div class="default-main ba-table-box">


        <!-- Table toolbar -->
        <div class="table-header">
       
        </div>
        <!-- Table body -->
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
                v-for="(item, index) in columns"
                :key="index"
                :prop="item.prop"
                :width="item.width"
                :label="item.label"
                :formatter="item.formatter"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
              

                <template #default="scope">
                <div class="display-center" v-if="item.prop === 'operation'">
                   
               
                    
                  
                   
                              
           
                        
                </div>

              
                <el-tooltip
                    v-else
                    effect="dark"
                    :content="scope.row[item.prop] || '-'"
                    placement="top"
                    :disabled="!showTooltip"
                >
                    <span
                    v-if="item.prop === 'ownerNames'"
                    @mouseover="checkEllipsis"
                    class="is-ellipsis"
                    >
                    {{ scope.row[item.prop] || '-' }}
                    </span>
                    <span v-else-if="item.prop === 'progress'">
                    {{ scope.row[item.prop] || '0' }}%
                    </span>
                    <span v-else>
                    {{ scope.row[item.prop] || '-' }}
                    </span>
                </el-tooltip>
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

    

   
        </div>
    </div>

</template>





<script setup lang="ts">
import { ref ,onMounted } from 'vue'


import { Tickets, SetUp, Search, Edit, Delete } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'

import dayjs from 'dayjs'

import { decompositionProject, 
    getWorkReportTaskByTeam
    ,loadChildrenApi ,
    mainUpdateTask,
    getProjectSatistics,
    deleteTask, taskDetail } from '/@/api/backend/taskManage/list'


const props = defineProps({
    jobNo: {
        type: String,
        default: '',
    },
})


// 统计数据
const inProgress = ref(0)
const completed = ref(0)
const overDue = ref(0)
const addonsNumberOutput = ref(0)
const statisticValueStyle = ref({ fontSize: '18px' })



const showTooltip = ref(false)
const detailData = ref([])
const formData = ref({})  
const searchQuery = ref('')

const formVisible = ref(false)


const isShowDeleteButton = ref(false)  // 2026年2月11日14:04:40


const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const rowId = ref({ id: '', projectId: '' })



const columns = [
    {
        label: '项目名称',
        prop: 'taskName',
        width: '320px',
        showOverflowTooltip: true,
    },
    {
        label: '项目进度',
        prop: 'progress',
        width: '90px',
        formatter: (row: any) => {
            return `${row.progress || '0'}%`
        },
    },
    {
        label: '任务状态',
        prop: 'taskStatus',
    },
    {
        label: '计划开始时间',
        prop: 'planStartTime', //planStartTime
        width: '160px',
    },
    {
        label: '计划结束时间',
        prop: 'planEndTime', //planEndTime
        width: '160px',
    },
    {
        label: '开始时间',
        prop: 'startTime',
        width: '180px',
        showOverflowTooltip: true,
        formatter: (row: any) => {
            return row.startTime || '-'
        },
    },
    {
        label: '结束时间',
        prop: 'endTime',
        width: '160px',
        showOverflowTooltip: true,
        formatter: (row: any) => {
            return row.endTime || '-'
        },
    },

    // {
    //     label: '创建人',
    //     prop: 'createUser',
    // },
    {
        label: '负责人',
         width: '120px',
    
        prop: 'ownerNames',
    },
    {
        label: '完成标准',
         width: '280px',
        prop: 'completionStandard',
    },
     {
        label: '协助人',
        prop: 'assistantNames',
    },
]

onMounted(() =>{


    if(localStorage.getItem('isAdministrators') ==='false')   isShowDeleteButton.value  =false
    else  isShowDeleteButton.value  =true

    init()

})


const loadChildren = async(row,treeNode,resolve) =>{
   

   try{
      const t = await loadChildrenApi({ id : row.id , taskLevel : row.taskLevel})
     
     console.log(t ,"loadChildren")
     resolve(
        t.data.map(child =>({
            ...child,
            _parent:row
        }))
     )
   }catch(error){
    console.error("加载子节点失败")
    resolve([])
   }
}



const handleRefresh = async () => {
   
    tableData.value =[] //
        await init()

    ElMessage.success("刷新成功")
}

const init = async () => {
    const params = {
        limit :120,
        isSkip:1,
        userAccount:props.jobNo,
         orgId: localStorage.getItem("loginOrgId")?.toString(),
        taskName: searchQuery.value, 
    }

 
    const t = await getWorkReportTaskByTeam(params) 
    if (t.data.length) {
      
          const resSatistics = await getProjectSatistics({
                orgId:localStorage.getItem("loginOrgId")?.toString(),
                allDataFlag:"1",//研发项目
                owner:props.jobNo
          })  
       
          if(resSatistics.code === 200){
                inProgress.value = resSatistics.data.inProgress
                completed.value = resSatistics.data.completed 
                overDue.value = resSatistics.data.overDue 
                // overdueTableData.value = resSatistics.data.overDueList 
                // overdueTotal.value = resSatistics.data.overDueList.length// 总数设为15
          }
        total.value = t.count
        tableData.value = t.data   
       
    }else{
        tableData.value = []
        total.value = 0
    }
}







const handleSearch = async () => {
    init()
}

const checkEllipsis = (event) => {
    const target = event.target
    showTooltip.value = target.scrollWidth > target.clientWidth
}

// 新增任务
const addTask = async (formData: any) => {
    const t = await decompositionProject(formData)

    console.log(t,"新增OK ?")
    if(t.code === 200){
        ElMessage.success("分解成功")
        // rowI
    }
}



const handleFormSubmit = async (formData: any, visible: boolean) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {
        const api = formData.type === 'edit' ? mainUpdateTask : addTask
        // console.log(111111)
        if(formData.assistantList ==null) formData.assistantList =""  //赋值为空  防止后续join失败

        let params ={
            ...formData,
            planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD HH:mm:ss'),
            planEndTime: dayjs(formData.planEndTime).format('YYYY-MM-DD HH:mm:ss'),
            id: rowId.value?.id,
            orgId:localStorage.getItem("loginOrgId")?.toString(),
            projectId: rowId.value.projectId,
            completionStandard:formData.completionStandard ,
            ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
            assistantList: typeof formData.assistantList === 'string' ? formData.assistantList : formData.assistantList.join(),
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
        };


        // console.log(params)
        // debugger;
        await api(params)
    }

    
    // await init()
    await handleRefresh()
    ElMessage.success('操作成功')
    formVisible.value = visible
}

const handleEdit = async (row: any, type: string) => {
    const t = await taskDetail({ id: row.id })
    const { filePath, taskName } = t.result
    formVisible.value = true // 打开弹窗组件
    formData.value = {
        ...t.result,
        taskName,
        filePath: filePath
            ? JSON.parse(filePath).map((item) => {
                  return { name: item.fileName || item.name, url: item.filePath || item.url }
              })
            : [],
        type: type,
    }
    rowId.value = { ...row }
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
.ba-table-box {
    background-color: #fff;
    border-radius: 8px !important;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
    overflow: hidden;
    padding: 16px;
}
.small-panel-box {
    margin-bottom: 16px;
}

.small-panel {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    border-radius: 12px;
    padding: 25px;
    margin-bottom: 8px;
    color: white;
    position: relative;
    overflow: hidden;
    transition: all 0.3s ease;

    &::before {
        content: '';
        position: absolute;
        top: 0;
        right: 0;
        width: 100px;
        height: 100px;
        background: rgba(255, 255, 255, 0.1);
        border-radius: 50%;
        transform: translate(30px, -30px);
    }

    &:hover {
        transform: translateY(-5px);
        box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
    }

    &.user-reg {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    }

    &.file {
        background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    }

    &.users {
        background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
    }

    &.addons {
        background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
    }

    .small-panel-title {
        color: rgba(255, 255, 255, 0.9);
        font-size: 16px;
        font-weight: 500;
        position: relative;
        z-index: 1;
    }

    .small-panel-content {
        display: flex;
        align-items: flex-end;
        margin-top: 20px;
        color: white;
        position: relative;
        z-index: 1;

        .content-left {
            display: flex;
            align-items: center;
            font-size: 28px;
            font-weight: bold;

            .icon {
                margin-right: 15px;
                opacity: 0.9;
            }
        }

        .content-right {
            font-size: 18px;
            margin-left: auto;
            background: rgba(255, 255, 255, 0.2);
            padding: 4px 12px;
            border-radius: 20px;
            font-weight: 500;
        }
    }
}

:deep(.is-ellipsis) {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    display: inline-block;
    width: 100%;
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
