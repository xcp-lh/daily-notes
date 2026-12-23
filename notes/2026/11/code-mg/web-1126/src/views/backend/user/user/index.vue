<!-- 划分阶段 好像 跟 任务分配 ，工作汇报也是用的同一个借口-->
<template>
    <div class="default-main ba-table-box">
        <!-- 表格工具栏 @input="handleSearch"  -->
        <div class="table-header">
            <el-input v-model="searchQuery" placeholder="搜索..." style="width: 200px" />
            <el-button type="primary" @click="handleSearch">
                <el-icon><Search /></el-icon>搜索
            </el-button>
            <el-button type="primary" @click="handleRefresh">
                <el-icon><Refresh /></el-icon>刷新
            </el-button>
        </div>
        <!-- 表格主体            :row-class-name="tableRowClassName"    default-expand-all -->
        <el-table
            stripe
            :style="{ width: '100%', height: 'calc(100vh - 170px)' }"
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
                :width="item.width"
                :label="item.label"
                :formatter="item.formatter"
                :fixed="item.fixed"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
                <template #default="scope">
                    <div class="display-center" v-if="item.prop === 'operation'">
                        <el-button type="primary" size="small" plain :icon="Tickets" @click="initDetail(scope.row)">详情</el-button>

                        <!-- <el-button type="success" size="small" plain :icon="Tickets" @click="handleEdit(scope.row)">项目拆分</el-button> -->
                        <el-button v-if="scope.row.taskLevel === 1" type="success" size="small" plain :icon="Tickets" @click="handleEdit(scope.row)">划分阶段</el-button>
                        <el-button   v-if="isShowDeleteButton"  type="danger" size="small" plain :icon="Delete" @click="handleDelete(scope.row)">删除</el-button>

              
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
                :page-sizes="[20, 30, 50, 100]"
                layout="total, sizes, prev, pager, next"
                @size-change="handleSizeChange"
                @current-change="handleCurrentChange"
            />
        </div>

        <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />

        <taskDetails ref="taskDetailRef" :detailData="detailData" />
    </div>
</template>

<script setup lang="ts">
import { ref ,onMounted} from 'vue'
import { useRouter } from 'vue-router'
const router = useRouter()

import { Tickets, SetUp, Search, Delete, Refresh } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'

// 用 getPhaseDivisionList 替换 掉 getNewTree 
import { splitProject, getNewTree,phaseLoadChildren, getPhaseDivisionList,deleteTask, taskDetail } from '/@/api/backend/taskManage/list'

import popupForm from './popupForm.vue'

import taskDetails from '/@/components/taskDetail/index.vue'

const formData = ref({})
const taskDetailRef = ref(null)
const detailData = ref({})
const searchQuery = ref('')

const showTooltip = ref(false)

const isShowDeleteButton = ref(false)  // 2026年2月10日17:46:22 、 -

const formVisible = ref(false)
const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(20)
const total = ref(0)
const rowId = ref({ id: '', projectId: '' })

const cloumns = [
    {
        label: '项目名称',
        prop: 'taskName',
        width: '320px',
        className: 'ellipsis-text',
        showOverflowTooltip: true,
    },
    {
        label: '负责人',
        prop: 'ownerNames',
        width: '220px',
        className: 'ellipsis-text',
        showOverflowTooltip: true,
        formatter: (row: any) => {
            return row.ownerNames || '-'
        },
    },
    {
        label: '任务状态',
        prop: 'taskStatus',
        width: '90px',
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
        label: '开始时间',
        prop: 'startTime',
        width: '150px',
        formatter: (row: any) => {
            return row.startTime || '-'
        },
        showOverflowTooltip: true,
    },
    {
        label: '结束时间',
        prop: 'endTime',
        width: '150px',
        formatter: (row: any) => {
            return row.endTime || '-'
        },
        showOverflowTooltip: true,
    },
    {
        label: '计划开始时间',
        prop: 'planStartTime',
        width: '150px',
        formatter: (row: any) => {
            return row.planStartTime || '-'
        },
        showOverflowTooltip: true,
    },
    {
        label: '计划结束时间',
        prop: 'planEndTime',
        width: '150px',
        formatter: (row: any) => {
            return row.planEndTime || '-'
        },
        showOverflowTooltip: true,
    },

    {
        label: '项目内容',
        prop: 'taskContent',
        width: '150px',
        showOverflowTooltip: true,
    },
    // {
    //     label: '项目序号',
    //     prop: 'sort',
    //     width: '90px',
    //     formatter: (row: any) => {
    //         return row.sort || '-'
    //     },
    // },

    {
        label: '操作',
        prop: 'operation',
        width: '260px',
        fixed: 'right',
        align: 'center',
    },
]

onMounted(()=>{

    if(localStorage.getItem('isAdministrators') ==='false')   isShowDeleteButton.value  =false
    else  isShowDeleteButton.value  =true
    init()


})


const initDetail = async (row: any) => {
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
}

const init = async () => {
    const params = {
        search: searchQuery.value,
        page :1,
        orgId :localStorage.getItem("loginOrgId")?.toString(),
        limit :20
    }
    const t = await getPhaseDivisionList(params)
    if (t.data.length) {

        total.value = t.count
       
        console.log(tableData.value,"第三方")
         tableData.value = t.data  // 树 数据结构返回从后端来

    }else{
          total.value = 0
          tableData.value = []
    }
}


const loadChildren = async(row,treeNode,resolve) =>{
    console.log("正在加载子节点:" ,row.id)

   try{
      const t = await phaseLoadChildren({ id : row.id , taskLevel : row.taskLevel})
     
     console.log(t ,"loadChildren")
     resolve(t.data)
   }catch(error){
    console.error("加载子节点失败")
    resolve([])
   }
}



const handleSearch = async () => {
      init()
}

const handleRefresh = async () => {
   
        tableData.value =[] //
         init()
    //  const params = {
    //     search: searchQuery.value,
    //     page :1,
    //     orgId :localStorage.getItem("loginOrgId")?.toString(),
    //     limit :20
    // }
    // const t = await getPhaseDivisionList(params)
    // if (t.data.length) {

    //     total.value = t.count
       
    //     // console.log(tableData.value,"第三方")
    //  // t.data  ]
    //      tableData.value = t.data

    // }else{
    //       total.value = 0
    //       tableData.value = []
    // }
    ElMessage.success("刷新成功")
}

const addTask = async (formData: any) => {
    const t = await splitProject(formData)
}

const handleFormSubmit = async (formData: any, visible: boolean) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {

        console.log(formData.planEndTime,"计划结束时间")
        let params ={
            ...formData,
            id: rowId.value?.id,
            orgId:localStorage.getItem("loginOrgId")?.toString(),
            projectId: rowId.value.projectId,
            ownerList: formData.ownerList.join(),
            planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD'),
            planEndTime: formData.planEndTime !="" ? dayjs(formData.planEndTime).format('YYYY-MM-DD') :'', //计划时间非必填
        }

        console.log(params ,"怎么每个页面都是一样的问题")
        await addTask(params)
    }
    await init() // 重新加载数据
    ElMessage.success('操作成功')
    formVisible.value = visible
}

const handleEdit = async (row: any) => {
    formVisible.value = true
    rowId.value = { ...row }
    // formData.value = { ...row }
}

const handleSizeChange = (val: number) => {
    pageSize.value = val
    init()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    init()
}

const handleDelete = async (row:any) => {
    try {
        // console.log(row ,"1111")
        await ElMessageBox.confirm('确定要删除这条记录吗？', '提示', {
            type: 'warning',
        })


        await deleteTask([row.id])
        // 这里添加删除API调用
        ElMessage.success('删除成功')
        // if(row.taskLevel ===2){  //这里GPT建议用vxe-table管理树 会更好（因为它的API更完善)
        //     row.children = row.children.filter(x => x.id !== row.id)
        //     // loadChildren(row,null,null)
        //     tableData.value  = JSON.parse(JSON.stringify(tableData.value))
        // }

        // else if(row.taskLevel ===1){
              init() // 
        // }
      
    } catch {
        // 用户取消删除
    }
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
