<template>
    <div class="default-main ba-table-box">
        <!-- 表格工具栏 -->
        <div class="table-header">
            <el-button type="primary" @click="handleAdd" style="margin-right: 10px">
                    <el-icon><Plus /></el-icon>流程申请
                </el-button>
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
                :formatter="item.formatter"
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
                    <el-button
                    type="primary"
                    size="small"
                    plain
                    :icon="Edit"
                    :disabled="scope.row.isFinish != -1 && scope.row.isFinish != 4"
                    @click="handleEdit(scope.row, 'edit')"
                    >
                    编辑
                    </el-button>

                    <!-- 更多按钮 -->
                    <el-dropdown>
                    <el-button size="small" text type="primary" class="more-btn">
                        更多
                        <el-icon class="el-icon--right"><arrow-down /></el-icon>
                    </el-button>
                    <template #dropdown>
                        <el-dropdown-menu>
                        <el-dropdown-item
                            @click="handleEdit(scope.row, getList)"
                            :disabled="!isShow(scope.row)"
                        >
                            撤销
                        </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleEdit(scope.row, getList)"
                            :disabled="scope.row.isFinish != -1 && scope.row.isFinish != 4"
                        >
                            启动
                        </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleEdit(scope.row)"
                            :disabled="scope.row.isFinish != 0"
                        >
                            催审
                        </el-dropdown-item>
                        <el-dropdown-item
                            @click="handleEdit([scope.row])"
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
                :total="100"
                :page-sizes="[10, 20, 50, 100]"
                layout="total, sizes, prev, pager, next"
                @size-change="handleSizeChange"
                @current-change="handleCurrentChange"
            />
        </div>


        <popupForm ref="popupForms" :visible-model:visible="formVisible" :row="formData" @submit="handleFormSubmit" />
        <!-- <taskDetails ref="taskDetailRef" :detailData="detailData" /> --> <!-- 这玩意干嘛的  ==》 查看详情-->
    </div>
</template>

<script setup lang="ts">

import { ref } from 'vue'
import { useRouter } from 'vue-router'
const router = useRouter()

import { Tickets, SetUp, Search} from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'

import { layoutMainScrollbarStyle } from '/@/stores/refs'
import dayjs from 'dayjs'

import { decompositionProject, getProjectListByUserToTree, updateTask, deleteTask, taskDetail } from '/@/api/backend/taskManage/list'
import { getCustomData ,getLoad ,addCore,getLoadByMe} from '/@/api/backend/bussinessForm/operate'

import popupForm from './add.vue'
import { useFormStore } from '/@/stores/formStore'
import { buildTree } from '/@/utils/common'

import taskDetails from '/@/components/taskDetail/index.vue'
import { Rowing } from '@icon-park/vue-next'

const formStore = useFormStore()
// console.log('A表单结构:', formStore.formSchema)  // no problem
const popupForms = ref(null) // 新增/编辑表单
const taskDetailRef = ref(null)
const showTooltip = ref(false)
const detailData = ref([])
const formData = ref({})
const searchQuery = ref('')
const formVisible = ref(false)
const tableData = ref([])
const currentPage = ref(1)  //page
const pageSize = ref(10)
const total = ref(1000)
const rowId = ref({ id: '', projectId: '' })

const cloumns = [
    {
        label: '项目名称',
        prop: 'project_name',
        width: '180px',
        showOverflowTooltip: true,
    },
    {
        label: '项目类型',
        prop: 'project_type',
        width: '90px',
        // formatter: (row: any) => {
        //     return `${row.progress || '0'}%`
        // },
    },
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

function getTagType(status) {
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

function getTagText(status) {
  switch (status) {
    case -1: return '草稿/未提交'
    case 0: return '审批中'
    case 1: return '已通过'
    case 2: return '已拒绝'
    case 3: return '已撤销'
    case 4: return '已删除'
    default: return '未知'
  }
}
const init = async () => {
    // const params = {
    //     search: searchQuery.value,
    //     page:1,
    //     limit:2
    // }
       const params = {
        page: currentPage.value,
        limit: pageSize.value,
        key: searchQuery.value,
    }

    // pageSize =params.limit;
    // const t = await getLoad(params)
     const t = await getLoadByMe(params)
    if (t.data.length) {
        // console.log(t.data)
        total.value = t.count
        console.log(total.value,"AA")
        // tableData.value = buildTree(t.data)
            tableData.value = t.data
        console.log( tableData.value  ,"11111")
    }
}
init()

//判断是否显示
const isShow = function (row) {
  if (row.flowInstance && row.flowInstance.previousId.includes('start round mix')) {
    return true
  }
  return false
}

const initialize = async (row: any) => {
    // router.push(`/admin/auth/rule/info?projectId=${row.id}`)
    // const t = await taskDetail({ id: row.id })
    // detailData.value = t.result
    // taskDetailRef.value.showDialog()
    // formData.value = { ...row, type: type }
    // rowId.value = { ...t?.result, projectId: row.projectId }
    // formVisible.value = true
    // if (row.parentId == '0') {
    // } else {
    //     taskDetailRef.value.showDialog()
    //     const params = {
    //         page: currentPage.value,
    //         limit: pageSize.value,
    //         TaskId: row.id,
    //         ProjectId: row.projectId,
    //     }
    //     const t = await taskDetail({id: row.id})
    //     detailData.value = t.data
    // }
}

const handleAdd = async () => {
    // init()
    ElMessage.success('进入业务表单填写发起页面')

    formData.value = {
        // bak1: '',
        // projectNumber: '',
        // recordNumber: '',
        project_type: 1, //必须int 类型 和表单设计器里面的字段类型需要一直
        project_name: '',
        record_code: '',
        version: '',
        responsible_dept: '',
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
        prepared_by: '',
        isHandle: '0',
    }
    rowId.value.id = ''
    popupForms.value?.openDialog()
}



const handleSearch = async () => {
    init()
}

const handleEdit = async (row: any, isEdit: string) => {
    popupForms.value?.openDialog()
    rowId.value.id = row.id
    formData.value = { ...row, isHandle: isEdit == '1' ? '1' : '2' }
}

const checkEllipsis = (event) => {
    const target = event.target
    showTooltip.value = target.scrollWidth > target.clientWidth
}

// // 新增任务
// const addTask = async (formData: any) => {
//     const t = await decompositionProject(formData)
// }

const handleFormSubmit = async (formData: any, visible: boolean) => { // 这是页面的回调逻辑吧
    // 这里添加提交表单的逻辑
    // debugger
    console.log(rowId.value , "什么值呢")  //id and projectId
    console.log(formData)
    if (rowId.value) {  // 从add.vue 回到了 index.vue 页面
        // const api = formData.type === 'edit' ? updateTask : addTask

        // console.log(api, "这是什么 API ")
        let    postObj  = {
            id: undefined,
            code: new Date().getTime(),
            dbName: '', // 关联的数据库名
            frmType: 2, // 表单类型 0：默认动态表单，1：用户自定义页面  2可拖拽表单
            description: '',
            customName: '工艺试验任务书流程',
            frmData: JSON.stringify(formData), 
            schemeId: 'db139b27-aecd-47d6-9a56-35626ee8aed0',
            NodeDesignateType: '', //如果下个执行节点是运行时指定执行者。需要传指定的类型.RUNTIME_SPECIAL_ROLE、RUNTIME_SPECIAL_USER
            NodeDesignates: [], //如果下个执行节点是运行时指定执行者。该值表示具体的执行者
            NodeDesignateTxts: '', //选中执行者显示的文本
        }
        // let params ={

        //     ...formData,
        //     code:
        //     // planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD HH:mm:ss'),
        //     // planEndTime: dayjs(formData.planEndTime).format('YYYY-MM-DD HH:mm:ss'),
        //     // id: rowId.value?.id,
        // };

        // debugger;
        await addCore(postObj);
        // await api({
        //     ...formData,
        //     planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD HH:mm:ss'),
        //     planEndTime: dayjs(formData.planEndTime).format('YYYY-MM-DD HH:mm:ss'),
        //     id: rowId.value?.id,
        //     projectId: rowId.value.projectId,
        //     ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
        //     filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
        // })
    }
    await init() // 重新加载数据
    ElMessage.success('操作成功')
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
    init()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    init()
}
const handleDelete = async (row) => {
    try {
        await ElMessageBox.confirm('确定要删除这条记录吗？', '提示', {
            type: 'warning',
        })
        await deleteTask([row.id])
        // 这里添加删除API调用
        ElMessage.success('删除成功')
        init() // 重新加载数据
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
