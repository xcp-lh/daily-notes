  <!-- 任务编辑页面 2025年11月13日11:45:08 update -->
<template>
    <div class="default-main ba-table-box">
        <!-- 表格工具栏 -->
        <div class="table-header">
            <el-input v-model="searchQuery" placeholder="搜索..." style="width: 200px" />
           <!-- &nbsp;        &nbsp; -->
             <!-- <el-input v-model="searchOwnerNames" placeholder="请输入负责人" style="width: 200px" /> -->
            <el-button type="primary" @click="handleSearch">
                <el-icon><Search /></el-icon>搜索
            </el-button>

                  <el-button type="primary" @click="handleRefresh">
                <el-icon><Refresh /></el-icon>刷新
            </el-button>
        </div>
        <!-- 表格主体         default-expand-all-->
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
                    <!-- 管理员才可以编辑 ，其他英超 2026年9月2日14:56:33 -->
                <div class="display-center" v-if="item.prop === 'operation' && isShowDeleteButton">
                   
                    <el-button
                    type="primary"
                    size="small"
                    plain
                    :icon="Tickets"
                
                    @click="handleEdit(scope.row,'edit')" 
                    >
                    编辑
                    </el-button>
                                            <el-button
                    type="primary"
                    size="small"
                    plain
                    :icon="Tickets"
                @click="initialize(scope.row)"
                    >
                    详情
                    </el-button>

                    <el-button
                    type="primary"
                    size="small"
                    plain
                    :icon="Tickets"
               @click="handleEdit(scope.row, 'cutOff')"  
                    >
                    项目分解
                    </el-button>

                    <!--管理员角色可以删除根节点-->
                    <el-button
                    v-if="isShowDeleteButton "
                    type="danger"
                    size="small"
                    plain
                    :icon="Delete"
                  @click="handleDelete(scope.row)"  
                    >
                    删除
                    </el-button>

                <!--非管理员 角色 ，负责人可删除子节点
                  <el-button  
                    v-else-if="  scope.row.taskLevel > 1"
                    type="danger"
                    size="small"
                    plain
                    :icon="Delete"
                  @click="handleDelete(scope.row)"  
                    >
                    删除
                    </el-button>  2026年5月7日14:37:26  都不准删除-->
                
                        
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

        <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />

        <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" />
        <taskDetails ref="taskDetailRef" :detailData="detailData" />

   
    </div>
</template>

<script setup lang="ts">
import { ref ,onMounted } from 'vue'


import { Tickets, SetUp, Search, Edit, Delete } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'

import dayjs from 'dayjs'

import { decompositionProject, getWorkReportTaskByTeam, getTaskEditorList,loadChildrenApi ,mainUpdateTask,deleteTask, taskDetail } from '/@/api/backend/taskManage/list'

// import {   addCore} from '/@/api/backend/bussinessForm/operate'
import popupForm from './popupForm.vue'
import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'


import taskDetails from '/@/components/taskDetail/index.vue'
import { useAdminInfo } from '/@/stores/adminInfo' 


const userInfo = useAdminInfo();
const taskDetailRef = ref(null)

const dialogTimelIneRef = ref(null) //汇报记录
const showTooltip = ref(false)
const detailData = ref([])
const formData = ref({})
const searchQuery = ref('')
// const searchOwnerNames = ref('')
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
        width: '350px',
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
        width: '180px',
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
        prop: 'ownerNames',
    },

    // {
    //     label: '项目内容',
    //     prop: 'taskContent',
    // },
    {
        label: '操作',
        // fixed:"right" , 这样在这里没用
        //  align:"center",
        prop: 'operation',
        width: 340,
    },
]

onMounted(() =>{
    // console.log("这里是任务管理下的任务编辑页面")
    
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
const handleDelete = async (row : any) => {
    try {
        await ElMessageBox.confirm('确定要删除这条记录吗？', '提示', {
            type: 'warning',
        })
        await deleteTask([row.id])

        // const parentRow = row._parent

        // console.log(parentRow ,"没用")
        // if(parentRow){
        //     parentRow.children = (parentRow.children || []).filter(
        //         child => child.id !== row.id
        //     )
        // }
        // 这里添加删除API调用
         tableData.value = []
        ElMessage.success('删除成功')
        handleSearch()

        
        // init() // 重新加载数据
    } catch {
        // 用户取消删除
    }
}

const init = async () => {
    const params = {
        limit :120,
        isSkip:0,
         orgId: localStorage.getItem("loginOrgId")?.toString(),
        taskName: searchQuery.value, //这里项目名称 、 任务名称 有点乱
    }

    // const t = await getTaskEditorList(params) 
       const t = await getWorkReportTaskByTeam(params) 
    if (t.data.length) {
        // console.log("是否执行成功")
        total.value = t.count
        tableData.value = t.data   // （现在是通过后端生成 ，而不是前端  console.log( tableData.value  ,"生成的树结构")
       
    }else{
        tableData.value = []
        total.value = 0
    }
}






const initialize = async (row: any) => {
   
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
 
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
