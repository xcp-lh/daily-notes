<template>
    <div class="default-main ba-table-box">
        <!-- 表格工具栏  :  工艺实验任务 -->
        <div class="table-header">

            <el-input v-model="searchQuery" placeholder="搜索..." style="width: 200px" />
            <el-button type="primary" @click="handleSearch">
                <el-icon><Search /></el-icon>搜索
            </el-button>
        </div>
        <!-- 表格主体 -->
        <el-table
            stripe
            style="width: 100%; height: calc(100vh - 165px)"
            row-key="id"
            default-expand-all
            :data="tableData"
            :tree-props="{ children: 'children' }"
            :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
            :default-sort="{ prop: 'planStartTime', order: 'descending' }"
        >
            <el-table-column
                v-for="(item, index) in cloumns"
                :key="index"
                :prop="item.prop"
                :width="item.width"
                :label="item.label"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
                  <template v-if="item.prop === 'isFinish'" #default="{ row }">
                    <el-tag      :type="getTagType(row.isFinish)" disable-transitions>
                    {{ getTagText(row.isFinish) }}
                    </el-tag>
                </template>
                <!-- <template v-else #default="{ row }">
                    {{ row[item.prop] }}
                </template> -->

                <template #default="scope">
                <div class="display-center" v-if="item.prop === 'operation'">
                    <!-- 常用按钮 -->
                    <el-button
                    type="primary"
                    size="small"
                    plain
                    :icon="Tickets"
                    @click="initialize(scope.row)"
                    >
                    详情
                    </el-button>
    

                    <!-- 更多按钮 -->
                     &nbsp; &nbsp;
                    <el-dropdown>
                    <el-button  type="primary"
                    size="small"
                    plain
                    :icon="Tickets" class="el-dropdown-link">
                        更多<el-icon class="el-icon--right"><ArrowDown /></el-icon>
                    </el-button>
                    <template #dropdown>
                        <el-dropdown-menu>
                   
                    <el-dropdown-item
                        @click="handleFormToOA_Edit(scope.row)"
                        :disabled="scope.row.isFinish != -1 && scope.row.isFinish != 4">
                        编辑
                      </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleRecall(scope.row, getList)"
                            :disabled="!isShow(scope.row)"
                        >
                            撤销
                        </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleStart(scope.row, getList)"
                            :disabled="scope.row.isFinish != -1 && scope.row.isFinish != 4"
                        >
                            启动
                        </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleUrge(scope.row)"
                            :disabled="scope.row.isFinish != 0"
                        >
                            催审
                        </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleDelete(scope.row)"  
                            :disabled="scope.row.isFinish != -1 && scope.row.isFinish != 4"
                        >
                            删除
                        </el-dropdown-item>
                        </el-dropdown-menu>
                    </template>
                    </el-dropdown>
                </div>

                <!-- 其他列 -->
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


        <popupForm  ref="popupForms" :visible-model:visible="formVisible" :row="formData" @submit="handleFormSubmit" /> <!--新增-->
        <!--编辑-->
        <popupUpdateForm v-if="formVisible" ref="popupUpdateForms" :visible-model:visible="formVisible" :row="formData" @submit="handleFormOnlySaveSubmit" />
    </div>
</template>

<script setup lang="ts">
import { ref ,onMounted,nextTick} from 'vue'  //组合式API
import { useRouter } from 'vue-router'
const router = useRouter()
import Cookies from 'js-cookie'
import { Tickets, SetUp, Search,ArrowDown} from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'

import { handleUrge, handleStart, handleRecall } from '/@/utils/oa-method'

import { getCustomData ,getLoad ,addCore,getLoadByMe,getNewLoadByMe,deleteCore ,updateCore} from '/@/api/backend/bussinessForm/operate'
import popupForm from './add.vue'
import popupUpdateForm from './update.vue' //点击编辑时才挂载页面
import { useFormStore } from '/@/stores/formStore'  //在业务表单的列表页获取对应动态表单数据
import { useAdminInfo } from '/@/stores/adminInfo' 
import {loginToOA } from '/@/api/backend/taskManage/list'
// import { delrows } from '/@/utils/delRows.js'

const userInfo = useAdminInfo();
const formStore = useFormStore()
const itemFormText = '工艺开发项目书流程A'; //工艺试验任务书流程

const popupForms = ref(null) // 新增表单
const popupUpdateForms = ref(null) // 编辑表单  ==
const showTooltip = ref(false)
const formData = ref({})
const searchQuery = ref('')
const formVisible = ref(false)  // 由于之前写的是add ,update都是公用同一个页面 ，肯定是这个表单显示按钮也是同一个
const tableData = ref([])
const currentPage = ref(1)  //page
const pageSize = ref(10)
const total = ref(0)
const rowId = ref({ id: '', project_id: '' ,flowInstance_id:''}) //是在这里定义的

const cloumns = [  //列表显示列
    {
        label: '项目名称',
        prop: 'project_name',
        width: '180px',
        showOverflowTooltip: true,
    },
    // {
    //     label: '项目类型',
    //     prop: 'project_type',
    //     width: '90px',
    // },
     {
        label: '申请单编号',
        prop: 'application_code',
        width: '120px',
    },
    {
        label: '责任部门',
        prop: 'responsible_dept',
    },
    {
        label: '负责人',
        prop: 'leader',
    },
    {
        label: '申请时间',
        prop: 'application_date',
        width: '160px',
    },
    {
        label: '预用产品名称',
        prop: 'pre_product_name',
         width: '160px',
    },
        {
        label: '预用产品型号',
        prop: 'pre_product_model',
         width: '160px',
    },

    {
        label: '创建人',
        prop: 'create_id',
        width: '100px',
    },
    
    {
        label: '创建时间',
        prop: 'created_time',
        width: '100px',
    },
    {
        label: '当前节点',
        prop: 'activityName',
    },
    {
    label: '审批情况',
    prop: 'isFinish'
    },
    {
        label: '操作',
        prop: 'operation',
        width: 340,
    },
]


onMounted(async () => {

    getList()

})

const getList = async () => {
       const params = {
        page: currentPage.value,
        limit: pageSize.value,
        key: searchQuery.value,
    }

     const t = await getNewLoadByMe(params)
    if (t.data.length) {
        total.value = t.count
        tableData.value = t.data    
    }
}
// getList()  //  已经写在OnMounted

//判断是否显示
const isShow = function (row:any) {
//   if (row.flowInstance && row.flowInstance.previousId.includes('start round mix')) {
//     return true
//   }
  if (row.previousId.includes('start round mix')) {
    return true
  }
  return false
}

const initialize = async (row: any) => {
     window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/flowinstances/detail/${row.flowInstance_id}/11`, "_blank");

}

const handleAdd = async () => {
    ElMessage.success('进入业务表单填写发起页面')

    formData.value = {
        // project_type: '1000', //1是干嘛 ，默认单选
        // project_name: '',
        // record_code: '',
        // version: '',
        org_id:userInfo.org_id,
        // responsible_dept: '这里会有变化吗',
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
    }
    rowId.value.id = ''

//     nextTick(() => {
//         popupForms.value?.openDialog()
//     console.log(popupForms.value?.formConfig)
//   })
console.log(popupForms.value)
popupForms.value?.openDialog()

}

// /**
//  * 初始化表单数据（置空）  有bug
//  */
// function initFormData() {
//   return {
//     project_type: '1', // 1 是默认单选
//     project_name: '',
//     record_code: '',
//     version: '',
//     responsible_dept: '',
//     leader: '', // 负责人
//     application_date: '', // 申请时间
//     pre_product_name: '',
//     pre_product_model: '',
//     required_quantity: 0, // 需求片数
//     budget: 0,
//     test_purpose: '', // 试验目的
//     main_tasks_division: '', // 试验主要任务及分工
//     current_conditions_measures: '',
//     expected_benefits: '', // 预期的技术和经济效益
//     required_date: '', // 要求日期
//     completed_date: '',
//     prepared_by: '',
//     isHandle: '0', // 表示 add?
//   }
// }


const handleSearch = async () => {
    getList()
}

const handleEdit = async (row: any, isEdit: string) => {
    // formVisible.value = true
      ElMessage.info('驳回时编辑：这是在index页面 也就是'+row.flowInstance_id)
    // rowId.value.id = row.id
    //  rowId.value.flowInstance_id = row.flowInstance_id
    // formData.value = { ...row, isHandle: isEdit == '1' } 
    // console.log(formData.value, "BBBB这里有什么数据呢")
    // popupUpdateForms.value?.openDialog(formData.value, '1') // '1' 表示编辑
    
}

const handleFormToOA_Edit  =  (async (row : any) =>{ 
    const OAToken = Cookies.get('X-Token'); //获取指定KEY的cookie  ,这个X-token是OA登录后在cookie中存放的
 
    if(OAToken !="" && OAToken !=undefined ){

        //编辑时的页面 （驳回后可编辑）
        window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/flowinstances/update/${row.flowInstance_id}`, "_blank")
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
         window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/flowinstances/update/${row.flowInstance_id}`, "_blank")

    }
})


const checkEllipsis = (event) => {
    const target = event.target
    showTooltip.value = target.scrollWidth > target.clientWidth
}


/********新增的逻辑 */
const handleFormSubmit = async (formData: any, visible: boolean) => { // 这是页面的回调逻辑吧    // 这里添加提交表单的逻辑
    console.log(formData)
    console.log(visible ,"这里应该是在流程申请页面 正常提交后 ，值为false 表示关闭弹窗组件")
    if (rowId.value) {  // 从add.vue 回到了 index.vue 页面  , { id:'',projectId:''} 
        let str =formData.dept_countersign;
        formData.Id = new Date().getTime()+"A"; //提交的时候传入动态参数-
        formData.org_id = userInfo.org_id;;

        // let defaultTestArray = [ 'LY001102' , 'LY001004', 'LY001006']
        let    postObj  = {
            id: undefined,
            code: new Date().getTime(),
            dbName: '', // 关联的数据库名
            frmType: 2, // 表单类型 0：默认动态表单，1：用户自定义页面  2可拖拽表单
            description: '',
            orgId: userInfo.org_id,
            customName: itemFormText,
            createUserId:userInfo.id,//?
            frmData: JSON.stringify(formData), 
            frmId: import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK,
            schemeId: '', //import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK_FLOWINSTANCE , //流程ID
            NodeDesignateType: '', //如果下个执行节点是运行时指定执行者。需要传指定的类型.RUNTIME_SPECIAL_ROLE、RUNTIME_SPECIAL_USER
            NodeDesignates: [], //如果下个执行节点是运行时指定执行者。该值表示具体的执行者
            NodeDesignateTxts: '', //选中执行者显示的文本
        }
        // NodeDesignates 这个多个值 也可以放到后端去获取
        /***根据部门ID获取 对应的部门负责人工号  debug用 的*/
        // if(defaultTestArray.length > 0 && postObj.NodeDesignates.length == 0){
        //     postObj.NodeDesignates = defaultTestArray;  
        // }

        // 在流程撤回||召回 重新编辑的情况下，提交 仅仅只是保存表单数据，而不用重新提交流程。 只有启动操作才是重新提交流程
        //  现在OA启动直接提交了（提交流程），相当于 它这是两个操作了。。
        await addCore(postObj); //暂时注释
    }
    await getList() // 重新加载数据
    ElMessage.success('操作成功')
    formVisible.value = visible //操作成功后关闭弹出
}

//编辑
const handleFormOnlySaveSubmit = async (formData: any, visible: boolean) => { 
    console.log(formData,"formData")
    // debugger;
    if (rowId.value) {  // 从add.vue 回到了 index.vue 页面
 
        let    postObj  = {
            id: undefined,
            code: new Date().getTime(),
            dbName: '', // 关联的数据库名
            frmType: 2, // 表单类型 0：默认动态表单，1：用户自定义页面  2可拖拽表单
            description: '',
            customName: itemFormText,
            frmData: JSON.stringify(formData),   //
            formId :import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK, //正常来说只有传表单ID及够了 ，因为流程模板ID必关联表单
            schemeId:  '' ,//'db139b27-aecd-47d6-9a56-35626ee8aed0', import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK_FLOWINSTANCE
            NodeDesignateType: '', //如果下个执行节点是运行时指定执行者。需要传指定的类型.RUNTIME_SPECIAL_ROLE、RUNTIME_SPECIAL_USER
            NodeDesignates: [], //如果下个执行节点是运行时指定执行者。该值表示具体的执行者
            NodeDesignateTxts: '', //选中执行者显示的文本
        }
        //这个postObj.
        // console.log(postObj,"postObj");
        // debugger;
        // 在流程撤回||召回 重新编辑的情况下，提交 仅仅只是保存表单数据，而不用重新提交流程。 只有启动操作才是重新提交流程
        //  现在OA启动直接提交了（提交流程），相当于 它这是两个操作了。。
        await updateCore(postObj);
 
    }
    await getList() // 重新加载数据
//    ElMessage.success('操作--仅仅是保存成功')
    formVisible.value = visible
}

// const handleEdit = async (row: any, type: string) => {
//     const t = await taskDetail({ id: row.id })
//     const { filePath, taskName } = t.result
//     formVisible.value = true
//     formData.value = {
//         ...t.result,
//         taskName,
//         filePath: filePath
//             ? JSON.parse(filePath).map((item) => {
//                   return { name: item.fileName || item.name, url: item.filePath || item.url }
//               })
//             : [],
//         type: type,
//     }
//     rowId.value = { ...row }
// }

const handleSizeChange = (val: number) => {
    pageSize.value = val
    getList()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    getList()
}

// // // 多行删除
// const handleDelete = function (rows) {
//   delrows(formOverTimes, rows, getList) //这就要引用 业务表的CRUD API
// }

const handleDelete = async (row: any) => {
    // console.log(row.id)

  ElMessageBox.confirm('确定要删除吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
    })
        .then(async () => {
            try {
                await deleteCore([row.flowInstance_id])
                ElMessage.success('删除成功')
                getList()
            } catch (error) {
                console.error('删除失败', error)
                ElMessage.error('删除失败，请稍后再试')
            }
        })
        .catch(() => {})
}


function getTagType(status:any) {
  switch (status) {
    case -1: return 'warning'
    case 0: return 'info'
    case 1: return 'success'
    case 2:
    case 3:
    case 4: return 'danger'
    default: return ''
  }
}

function getTagText(status:any) {
  switch (status) {
    case -1: return '草稿'  //草稿/未提交
    case 0: return '审批中'
    case 1: return '已通过'
    case 2: return '已拒绝'
    case 3: return '已撤销'
    case 4: return  '驳回' //'已删除'
    default: return '未知'
  }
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
