<template>
    <div class="default-main ba-table-box" :style="layoutMainScrollbarStyle">
        <!-- 表格工具栏 -->
        <div class="table-header">
            <el-button type="primary" @click="addPro">
                <el-icon><Plus /></el-icon>新增
            </el-button>
            <el-input v-model="searchQuery" placeholder="搜索..." style="width: 200px; margin-left: 10px" />
            <el-button type="primary" @click="handleAdd">
                <el-icon><Search /></el-icon>搜索
            </el-button>
        </div>
        <!-- 表格主体 -->
        <el-table stripe :data="tableData" border style="width: 100%" :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }">
            <el-table-column
                v-for="(item, index) in cloumns"
                :key="index"
                :prop="item.prop"
                :label="item.label"
                :formatter="item.formatter"
                :fixed="item.fixed"
                :width="item.width"
                :align="item.align || 'left'"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
                <template #default="scope">
                    <div class="display-center" v-if="item.prop === 'operation'">
                        <!-- <el-button type="primary" size="small" @click="handleEdit(scope.row, '2')">
                            <el-icon color="#fff" class="margin-r-4"><SetUp /></el-icon>
                            <span style="color: #fff">详情</span>
                        </el-button> -->

                        <el-button type="primary" size="small" plain :icon="SetUp" @click="handleEdit(scope.row, '2')">详情</el-button>
                        <el-button type="success" size="small" plain :icon="SetUp" @click="handleEdit(scope.row, '1')">编辑</el-button>
                        <el-button type="danger" size="small" plain :icon="SetUp" @click="deletePro(scope.row)">删除</el-button>
                        <!-- <el-button type="primary" size="small" color="#f56c6c" @click="deletePro(scope.row)">
                            <el-icon class="margin-r-4" color="#fff"><Delete /></el-icon>
                            <span style="color: #fff">删除</span>
                        </el-button> -->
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

        <popupForm ref="popupForms" :visible-model:visible="formVisible" :row="formData" @submit="handleFormSubmit" />
    </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'

import { Delete, SetUp, Search, Plus } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'

import { layoutMainScrollbarStyle } from '/@/stores/refs'

import { projectlist, addproject, updateproject, deleteproject } from '/@/api/backend/auth/group'

import popupForm from './add.vue'

const popupForms = ref(null)
const formData = ref({
    bak1: '',
    projectNumber: '',
    recordNumber: '',
    projectType: '1',
    projectName: '',
    creationDate: '',
    suggestedBy: '',
    projectOwner: '',
    projectBackground: '',
    qualityObjectives: '',
    timeSchedule: '',
    costObjectives: '',
    deliveryResults: '',
    projectSchedulePlan: '',
    evaluationCriteria: '',
    personnelAllocation: '',
    estimatedCost: '',
    otherResourceSupport: '',
    projectManager: '',
    generalManager: '',
    isHandle: '0',
})
const searchQuery = ref('')
const formVisible = ref(false)
const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const rowId = ref({ id: '' })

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
        prop: 'bak1',
    },
    {
        label: '项目编号',
        prop: 'projectNumber',
    },

    {
        label: '记录编号',
        prop: 'recordNumber',
    },
    {
        label: '项目类型',
        prop: 'projectType',
        formatter: (row: any) => {
            const projectTypeMap = {
                '1': '工程建设',
                '2': '设备采购',
                '3': '设备优化升级',
                '4': '研发项目（工艺研发、产品研发）',
                '5': '其他',
            }
            return projectTypeMap[row.projectType] || '其他'
        },
    },
    {
        label: '建议部门/人',
        prop: 'suggestedBy',
    },
    {
        label: '制作日期',
        prop: 'creationDate',
    },
    {
        label: '项目责任主体',
        prop: 'projectOwner',
    },
    {
        label: '操作',
        prop: 'operation',
        fixed: 'right',
        width: '250px',
    },
]

// 获取列表数据
const init = async () => {
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        key: searchQuery.value,
    }
    const t = await projectlist(params)
    if (t.data.length) {
        total.value = t.count
        tableData.value = t.data
    } else {
        total.value = 0
        tableData.value = []
    }
}
init()

const handleAdd = async () => {
    init()
}
const handleFormSubmit = async (rows: any) => {
    const api = rowId.value.id ? updateproject : addproject

    try {
        const response = await api(rows)
        if (response.code === 200) {
            ElMessage.success('操作成功')
            formVisible.value = false
            init()
        } else {
            ElMessage.error(response.message || '操作失败')
        }
    } catch (error) {
        ElMessage.error('操作失败，请稍后再试')
    }
}

const addPro = () => {
    formData.value = {
        bak1: '',
        projectNumber: '',
        recordNumber: '',
        projectType: '1',
        projectName: '',
        creationDate: '',
        suggestedBy: '',
        projectOwner: '',
        projectBackground: '',
        qualityObjectives: '',
        timeSchedule: '',
        costObjectives: '',
        deliveryResults: '',
        projectSchedulePlan: '',
        evaluationCriteria: '',
        personnelAllocation: '',
        estimatedCost: '',
        otherResourceSupport: '',
        projectManager: '',
        generalManager: '',
        isHandle: '0',
    }
    rowId.value.id = ''
    popupForms.value?.openDialog()
}

const handleEdit = async (row: any, isEdit: string) => {
    popupForms.value?.openDialog()
    rowId.value.id = row.id
    formData.value = { ...row, isHandle: isEdit == '1' ? '1' : '2' }
}

const handleSizeChange = (val: number) => {
    pageSize.value = val
    init()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    init()
}

const deletePro = async (row: any) => {
    ElMessageBox.confirm('确定要删除吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
    })
        .then(async () => {
            try {
                await deleteproject([row.id])
                ElMessage.success('删除成功')
                init()
            } catch (error) {
                console.error('删除失败', error)
                ElMessage.error('删除失败，请稍后再试')
            }
        })
        .catch(() => {})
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
