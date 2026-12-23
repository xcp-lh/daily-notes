  <!-- 试验任务是  2025年11月3日16:41:39-->
<template>
    <div class="default-main ba-table-box">
        <!-- 表格工具栏 -->
        <div class="table-header">
            <el-input v-model="searchQuery" placeholder="搜索..." style="width: 200px" />
            <el-button type="primary" @click="handleSearch">
                <el-icon><Search /></el-icon>搜索
            </el-button>
        </div>
        <!-- 表格主体   :default-sort="{ prop: 'planStartTime', order: 'descending' }" -->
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
             
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
                

                <template #default="scope">
                <div class="display-center" v-if="item.prop === 'operation'">
            <!-- v-if="scope.row.taskLevel === 3" , 试验任务 -->
 
            <!--   handleFormToOA  下周一更新 1.12     @click="handleNewBuAdd(scope.row)"-->
             <el-button
                    
                    type="primary"
                    size="small"
                    plain
                    :icon="Edit"
                    @click="handleFormToOA(scope.row)"  
                    >
                    工艺开发项目申请
                    </el-button>

                    <!-- <el-button
                    
                    type="primary"
                    size="small"
                    plain
                    :icon="Edit"
                    @click="handleBuAdd(scope.row)"  
                    >
                    工艺实验任务
                    </el-button> -->

                    
                   
                
                </div>

                <!-- 其他列  ，2025年10月27日17:24:47  这里好像没什么用吧 -->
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
   


        <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" />
        <taskDetails ref="taskDetailRef" :detailData="detailData" />
        <buAddForm  ref="buAddFormRef"   v-model:visible="formBuAddVisible" :form-data="formData"  :row="newTaskSingleData" @submit="handleTestFormSubmit" />


        <!--新表-->
        <buNewAddForm  ref="buNewAddFormRef"   v-model:visible="formBuNewAddVisible" :form-data="formData"  :row="newTaskSingleData" @submit="handleNewTestFormSubmit" />
    </div>
</template>

<script setup lang="ts">
import { ref ,onMounted } from 'vue'
import Cookies from 'js-cookie'
import buAddForm from '/@/views/backend/auth/bussinessForm/add.vue' 
import buNewAddForm from '/@/views/backend/auth/bussinessForm/newAdd.vue' 
import { Tickets, SetUp, Search, Edit, Delete } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import { decompositionProject,getOptimizationTree,getWorkReportTaskByTeam,
    loadChildrenApi, mainUpdateTask, taskDetail,loginToOA } from '/@/api/backend/taskManage/list'
import { addCore} from '/@/api/backend/bussinessForm/operate'
import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'
import taskDetails from '/@/components/taskDetail/index.vue'
import { useAdminInfo } from '/@/stores/adminInfo' 


const userInfo = useAdminInfo();
const taskDetailRef = ref(null)

const dialogTimelIneRef = ref(null) //汇报记录
const showTooltip = ref(false)
const detailData = ref([])
const formData = ref({})  //这个formData是什么data  2025年10月28日19:47:42 
const searchQuery = ref('')
const formVisible = ref(false)

const formBuAddVisible = ref(false)  // 试验任务

const formBuNewAddVisible = ref(false) 
const buAddFormRef = ref(null) // 新增表单

const buNewAddFormRef = ref(null)

const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const rowId = ref({ id: '', projectId: '' })

const newTaskSingleData = ref({  //点击行数据
    parent_id: '1', //
    project_id: '2',
    // formId :  ''
})

const columns = [
    {
        label: '项目名称',
        prop: 'taskName',
        width: '380px',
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
        prop: 'planStartTime', 
        width: '160px',
    },
    {
        label: '计划结束时间',
        prop: 'planEndTime', 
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
    {
        label: '负责人',
           width: '180px',
        prop: 'ownerNames',
    },
    {
        label: '操作', // fixed:"right" , 这样在这里没用         //  align:"center",
        prop: 'operation',
        width: 340,
    },
]

const init = async () => {
    const params = {
            page: currentPage.value,
            isSkip:2,
        limit: pageSize.value,
        taskName: searchQuery.value, 
    }

    // const t = await getOptimizationTree(params) 
    const t = await getWorkReportTaskByTeam(params) 
    
    
    if (t.data.length) {
        // console.log(t.count ,"no")
        total.value = t.count
      
        tableData.value = t.data   // （现在是通过后端生成 ，而不是前端
      
    }else{
         tableData.value = []
           total.value = 0
    }
}


const loadChildren = async(row,treeNode,resolve) =>{
    console.log("正在加载子节点:" ,row.id)

   try{
      const t = await loadChildrenApi({ id : row.id , taskLevel : row.taskLevel})
     
     console.log(t ,"loadChildren")
     resolve(t.data)
   }catch(error){
    console.error("加载子节点失败")
    resolve([])
   }
}

onMounted(() =>{
    init()
})


// const handleNewBuToOA = async(row : any) => //参考之前做了的报告上传 ==》跳转OA的问题
// {

// }

const handleFormToOA  =  (async (row : any) =>{ 
    const OAToken = Cookies.get('X-Token'); //获取指定KEY的cookie
    // Cookies.get();// 获取所有Cookie
    // Cookies.remove('key')
    console.log(OAToken ,"能拿到吗")
    if(OAToken !="" && OAToken !=undefined ){
    /*********** 上述代码没问题 ，问题是我该如何拿到 OA的token呢  掉OA的接口？ */
     // 这里不是跳转详情页面 而是流程审批的发起||上传 页面
        window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/plm/process_dev_project/apply/index?parentId=${row.parentId}`+'&projectId='+row.projectId, "_blank")
    }
    else{
         // 那我这里从 PLM的API 直接调用OA的登录接口 从而拿到OA的X-token .
    
         const oaResult = await loginToOA({
            Account:userInfo.id,
            Password:userInfo.password,
            AppKey :'openauth'
        })
        console.log(oaResult,"用户今天还没有登录过OA")
        if(oaResult.code === 200) {
                     Cookies.set('X-Token' ,oaResult.result,{
                expires:9,
                path:'/',// 全站生效
                // secure:true 
            })
        }else{
               ElMessage.success('OA接口请求失败')
               return 
        }
        window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/plm/process_dev_project/apply/index?parentId=${row.parentId}`+'&projectId='+row.projectId, "_blank")

    }
})


const handleNewBuAdd = async (row : any) => {
      ElMessage.success('进入业务表单填写发起页面:'+row.taskName)
formBuAddVisible.value =true

     
    newTaskSingleData.value ={
        project_id  : row.projectId,
        // formId :import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK,
        parent_id  : row.id   // 这里必须和API的大小写一致
    }
    console.log(newTaskSingleData ,"自定义行数据")

    formData.value = {
        org_id:userInfo.org_id,
        leader: '', //负责人
        application_date: '', //申请时间
        pre_product_name: '',
        pre_product_model: '',
        required_quantity: 0,//需求片数
        budget: 0,
        test_purpose: '',//试验目的
        main_tasks_division: '关键是我在这里传了默认值也没有变化 说明之前我的思路是错的',// 试验主要任务及分工
        current_conditions_measures: '',
        expected_benefits: '',//预期的技术和经济效益
        required_date: '',//要求日期
        completed_date: '',
        prepared_by: '', // 编制 默认发起人
        review: '',   // 既然是动态的表单组件  我为什么还要手写传过去呢？
         approve: '', 
        isHandle: '0', //表示add?
        project_id :'TESTID'
    }
    rowId.value.id = ''


    // // 调用子组件暴露的方法
    buAddFormRef.value?.openDialog()    //旧表
    buAddFormRef.value?.setFormValue('project_id' ,'')
}


const handleBuAdd = async (row : any) => {
    ElMessage.success('进入业务表单填写发起页面:'+row.taskName)
    formBuNewAddVisible.value =true
     
    newTaskSingleData.value ={
        project_id  : row.projectId,
        // formId :import.meta.env.VITE_VFORM3_PROCESS_TRIAL_OLD_TASK,
        parent_id  : row.id   // 这里必须和API的大小写一致
    }

    formData.value = {
        org_id:userInfo.org_id,
        leader: '', //负责人
        application_date: '', //申请时间
        pre_product_name: '',
        pre_product_model: '',
        required_quantity: 0,//需求片数
        budget: 0,
        test_purpose: '',//试验目的
        main_tasks_division: '',// 试验主要任务及分工
        current_conditions_measures: '',
        expected_benefits: '',//预期的技术和经济效益
        required_date: '',//要求日期
        completed_date: '',
        prepared_by: '', // 编制 默认发起人
        file_upload: '',
        review: '',   // 既然是动态的表单组件  我为什么还要手写传过去呢？
         approve: '', 
        isHandle: '0', //表示add?
        project_id :'TESTID'  //这里的数据没用
    }
    rowId.value.id = ''


    // 调用子组件暴露的方法
    buNewAddFormRef.value?.openDialog()
    buNewAddFormRef.value?.setFormValue('project_id' ,'')
}

/********试验任务 == 》新增的逻辑 */
const handleTestFormSubmit = async (formData: any, visible: boolean) => { // 这是页面的回调逻辑吧    
    console.log(formData)

    if (rowId.value) {  // 从add.vue 回到了 index.vue 页面  , { id:'',projectId:''} 
        // let str =formData.dept_countersign
        formData.Id = new Date().getTime()+"A" //提交的时候传入动态参数-
        formData.org_id = userInfo.org_id
        // formData.parent_id = 111 
        // const fFile = [
        //     { name:"员工test手册.docx" ,url :"http://google.com"} ,
        //     { name:"在路上.jpg" ,url:"http://192.168.2.14:90/ee/11.jpg"}
        //  ]  // 临时测试
        // formData.file_upload = JSON.stringify(fFile)
        // let defaultTestArray = [ 'LY001102' , 'LY001004', 'LY001006']
        let    postObj  = {
            id: undefined,
            code: new Date().getTime(),
            dbName: 'process_trial_task', // 关联的数据库名
            frmType: 2, // 表单类型 0：默认动态表单，1：用户自定义页面  2可拖拽表单
            description: '',
            orgId: userInfo.org_id,
            customName: "工艺开发项目书流程",
            createUserId:userInfo.id,//?
            frmData: JSON.stringify(formData), 
            frmId: import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK,
            schemeId: '', //
            NodeDesignateType: '', //如果下个执行节点是运行时指定执行者。需要传指定的类型.RUNTIME_SPECIAL_ROLE、RUNTIME_SPECIAL_USER
            NodeDesignates: [], //如果下个执行节点是运行时指定执行者。该值表示具体的执行者
            NodeDesignateTxts: '', //选中执行者显示的文本
        }

        await addCore(postObj); //暂时注释
    }
    // await getList() // 重新加载数据
    ElMessage.success('操作成功')
    formBuAddVisible.value = visible //操作成功后关闭弹出
}


// 项目申请 
const handleNewTestFormSubmit = async (formData: any, visible: boolean) => { // 这是页面的回调逻辑吧    
    console.log(formData)
    // console.log(visible ,"这里应该是在流程申请页面 正常提交后 ，值为false 表示关闭弹窗组件")
    if (rowId.value) {  // 从add.vue 回到了 index.vue 页面  , { id:'',projectId:''} 
        let str =formData.dept_countersign
        formData.Id = new Date().getTime()+"A" //提交的时候传入动态参数-
        formData.org_id = userInfo.org_id
   
        let    postObj  = {
            id: undefined,
            code: new Date().getTime(),
            dbName: 'process_trial_task_b', // 关联的数据库名
            frmType: 2, // 表单类型 0：默认动态表单，1：用户自定义页面  2可拖拽表单
            description: '',
            orgId: userInfo.org_id,
            customName: "工艺实验任务流程",
            createUserId:userInfo.id,//?
            frmData: JSON.stringify(formData), 
            frmId: import.meta.env.VITE_VFORM3_PROCESS_TRIAL_OLD_TASK,
            schemeId: '', //import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK_FLOWINSTANCE , //流程ID
            NodeDesignateType: '', //如果下个执行节点是运行时指定执行者。需要传指定的类型.RUNTIME_SPECIAL_ROLE、RUNTIME_SPECIAL_USER
            NodeDesignates: [], //如果下个执行节点是运行时指定执行者。该值表示具体的执行者
            NodeDesignateTxts: '', //选中执行者显示的文本
        }

        await addCore(postObj); //暂时注释
    }
    // await getList() // 重新加载数据
    ElMessage.success('操作成功')
    formBuAddVisible.value = visible //操作成功后关闭弹出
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
}



const handleFormSubmit = async (formData: any, visible: boolean) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {
        const api = formData.type === 'edit' ? mainUpdateTask : addTask
        // console.log(111111)
        let params ={
            ...formData,
            planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD HH:mm:ss'),
            planEndTime: dayjs(formData.planEndTime).format('YYYY-MM-DD HH:mm:ss'),
            id: rowId.value?.id,
            projectId: rowId.value.projectId,
            ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
        };

        await api(params)
    }
    await init()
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

// const handleDelete = async (row : any) => {
//     try {
//         await ElMessageBox.confirm('确定要删除这条记录吗？', '提示', {
//             type: 'warning',
//         })
//         await deleteTask([row.id])
//         // 这里添加删除API调用
//         ElMessage.success('删除成功')
//         init() // 重新加载数据
//     } catch {
//         // 用户取消删除
//     }
// }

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
