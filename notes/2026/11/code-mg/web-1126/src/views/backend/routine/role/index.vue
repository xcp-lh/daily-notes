<template>
    <div class="role-management-container default-main">
        <el-card class="box-card" shadow="never">
            <template #header>
				
                <div class="card-header">
                    <div class="header-actions">
						<el-button type="primary" @click="handleAddRole" :icon="Plus"> 新增角色 </el-button>
                        <el-input
                            v-model="searchText"
                            placeholder="搜索角色名称"
                            style="width: 240px; margin-left: 10px"
                            clearable
                            @clear="handleSearchClear"
                            @keyup.enter="handleSearch"
                        >
                            <template #append>
                                <el-icon><Search /></el-icon>
                            </template>
                        </el-input>
                    </div>
                </div>
            </template>

            <el-table
                :data="filteredRoles"
                v-loading="loading"
                style="width: 100%"
                row-key="id"
                :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
                :default-sort="{ prop: 'createTime', order: 'descending' }"
                stripe
                border
            >
                <el-table-column prop="name" label="角色名称" sortable>
                    <template #default="{ row }">
                        <el-tag :type="getRoleTagType(row.name)" effect="light">
                            {{ row.name }}
                        </el-tag>
                    </template>
                </el-table-column>
                <el-table-column prop="createTime" label="创建时间" sortable>
                    <template #default="{ row }">
                        {{ formatDateTime(row.createTime) }}
                    </template>
                </el-table-column>
                <el-table-column prop="typeName" label="角色类型">
                    <template #default="{ row }">
                        {{ row.typeName || '未分类' }}
                    </template>
                </el-table-column>
                <el-table-column prop="createId" label="创建人">
                    <template #default="{ row }">
                        {{ row.createId || '系统' }}
                    </template>
                </el-table-column>

                <el-table-column prop="status" label="状态" align="center">
                    <template #default="{ row }">
                        <el-tag :type="!row.status ? 'success' : 'danger'" effect="light">
                            {{ !row.status ? '启用' : '禁用' }}
                        </el-tag>
                    </template>
                </el-table-column>
                <el-table-column label="操作" fixed="right" width="530px">
                    <template #default="{ row }">
                        <el-button size="small" type="primary" plain @click="handleEdit(row)" :icon="Edit"> 编辑 </el-button>
                        <el-button size="small" type="warning" plain @click="handleEdit(row)" disabled :icon="Setting"> 角色分配资源 </el-button>
                        <el-button size="small" type="primary" plain @click="showdepUserDialog(row)" :icon="Setting"> 添加角色用户 </el-button>
                        <el-button size="small" type="success" plain @click="showdepUserMenuDialog(row)" :icon="Setting"> 角色分配模块 </el-button>
                        <el-popconfirm title="确认删除该角色吗？" @confirm="handleDelete(row.id)">
                            <template #reference>
                                <el-button size="small" type="danger" plain :icon="Delete" style="margin-left: 8px"> 删除 </el-button>
                            </template>
                        </el-popconfirm>
                    </template>
                </el-table-column>
            </el-table>

            <div class="pagination-container">
                <el-pagination
                    v-model:current-page="currentPage"
                    v-model:page-size="pageSize"
                    :page-sizes="[10, 20, 30, 50]"
                    layout="total, sizes, prev, pager, next, jumper"
                    :total="filteredRoles.length"
                    @size-change="handleSizeChange"
                    @current-change="handleCurrentChange"
                />
            </div>
        </el-card>

        <!-- 新增/编辑角色对话框 -->
        <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑角色' : '新增角色'" width="500px" :close-on-click-modal="false">
            <el-form ref="roleFormRef" :model="roleForm" :rules="rules" label-width="100px">
                <el-form-item label="角色名称" prop="name">
                    <el-input v-model="roleForm.name" placeholder="请输入角色名称" />
                </el-form-item>
                <el-form-item label="状态" prop="status">
                    <el-switch v-model="roleForm.status" :active-value="0" :inactive-value="1" active-text="启用" inactive-text="禁用" />
                </el-form-item>
            </el-form>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogVisible = false">取消</el-button>
                    <el-button type="primary" @click="submitForm"> 确认 </el-button>
                </span>
            </template>
        </el-dialog>

        <!-- 选择用户 -->
        <department-user-dialog
            v-model:visible="dialogdepUserVisible"
            :department-data="departmentData"
            :user-data="userData"
            :selected-user-ids="selectedUserIds"
            @confirm="handleConfirm"
        />
        <role-menu-dialog
            v-model:visible="dialogVisibleMenu"
            :menu-data="menuData"
            :assigned-menu-ids="assignedMenuIds"
            @confirm="handleConfirmMenu"
            ref="roleMenuDialog"
        />
    </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { Search, Plus, Edit, Delete, Setting } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'

import { getRoleList, loadAll, loadForUser, add, update, del, AssignRoleUsers, AssignRoleUsersMenu } from '/@/api/backend/routine/role'
import { getorgsList, loadForRole } from '/@/api/backend/routine/config'

import { getNavByList } from '/@/api/backend/routine/config'

import { listToTreeSelect } from '/@/utils/common'

import { loadByRole, getUserList } from '/@/api/backend/user/users'

import DepartmentUserDialog from '/@/components/DepartmentUserDialog/index.vue'
import RoleMenuDialog from '/@/components/RoleMenuDialog/index.vue'

const roles = ref([])

// 角色添加用户
const dialogdepUserVisible = ref(false)
const selectedUserIds = ref([])
const departmentData = ref([])
const userData = ref([])

// 角色列表相关字段
const loading = ref(false)
const searchText = ref('')
const currentPage = ref(1)
const pageSize = ref(10)
const dialogVisible = ref(false)
const roleForm = ref({
    id: '',
    name: '',
    status: 1,
    typeName: '',
})
const roleFormRef = ref(null)
const isEdit = ref(false)

// 角色分配菜单
const dialogVisibleMenu = ref(false)
const menuData = ref([])

const assignedMenuIds = ref([])

// 表单验证规则
const rules = ref({
    name: [{ required: true, message: '请输入角色名称', trigger: 'blur' }],
})

const init = async () => {
    loading.value = true
    try {
        const res = await getRoleList({ page: currentPage.value, limit: pageSize.value })
        roles.value = res.result
    } catch (error) {
        console.error(error)
    } finally {
        loading.value = false
    }
}

onMounted(() => {
    init()
})

const handleConfirmMenu = async (selectedMenuIds) => {
    const data = {
        firstId: roleForm.value.id,
        roleId: roleForm.value.id,
        secIds: selectedMenuIds,
        type: 'RoleModule',
    }
    const t = await AssignRoleUsersMenu(data)
    if (t.code == 200) ElMessage.success('分配成功')
    else ElMessage.error('分配失败')
}

const showdepUserDialog = async (row) => {
    roleForm.value.id = row.id
    const t = await getorgsList()

    const res = await loadByRole(row.id)
    selectedUserIds.value = res.data

    departmentData.value = listToTreeSelect(t.result)
    dialogdepUserVisible.value = true
}

const showdepUserMenuDialog = async (row) => {
    roleForm.value.id = row.id

    dialogVisibleMenu.value = true

    const t = await loadForRole(row.id)
    assignedMenuIds.value = t.result.map((item) => item.id)

    const res = await getNavByList()
    menuData.value = listToTreeSelect(res.result)
}

const handleConfirm = async (selectedUsers) => {
    const t = await AssignRoleUsers({ roleId: roleForm.value.id, userIds: selectedUsers.map((item) => item.id) })
    dialogdepUserVisible.value = false
    if (t.code == 200) ElMessage.success('分配成功')
    else ElMessage.error('分配失败')
}

// 过滤后的角色列表
const filteredRoles = computed(() => {
    let result = roles.value
    if (searchText.value) {
        result = result.filter((item) => {
            return item.name.toLowerCase().includes(searchText.value.toLowerCase())
        })
    }
    return result
})

// 格式化日期时间
const formatDateTime = (datetime) => {
    if (!datetime) return ''
    return datetime.replace('T', ' ').substring(0, 16)
}

// 获取角色标签类型
const getRoleTagType = (roleName) => {
    const roleTypes = {
        管理员: 'danger',
        副总经理: 'warning',
        部门领导: 'success',
        IT角色: 'info',
        员工: '',
    }
    return roleTypes[roleName] || 'primary'
}

// 搜索处理
const handleSearch = () => {
    currentPage.value = 1
    init()
}

// 清除搜索
const handleSearchClear = () => {
    searchText.value = ''
    currentPage.value = 1
}

// 分页大小改变
const handleSizeChange = (val) => {
    pageSize.value = val
    init()
}

// 当前页改变
const handleCurrentChange = (val) => {
    currentPage.value = val
    init()
}

// 新增角色
const handleAddRole = () => {
    isEdit.value = false
    roleForm.value = {
        id: '',
        name: '',
        status: 1,
        typeName: '',
    }
    dialogVisible.value = true
}

// 编辑角色
const handleEdit = (row) => {
    isEdit.value = true
    roleForm.value = { ...row }
    dialogVisible.value = true
}

// 删除角色
const handleDelete = async (id) => {
    loading.value = true
    await del([id])
    ElMessage.success('角色删除成功')
    init()
    loading.value = false
}

// 提交表单
const submitForm = async () => {
    await roleFormRef.value.validate(async (valid) => {
        if (valid) {
            loading.value = true
            const api = isEdit.value ? update : add
            await api(roleForm.value)
            init()
            ElMessage.success(isEdit.value ? '角色更新成功' : '角色新增成功')
            dialogVisible.value = false
        }
    })
}
</script>

<style scoped>
.box-card {
    border-radius: 8px;
    border: none;
}

.card-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
}

.title {
    font-size: 18px;
    font-weight: 600;
    color: #303133;
}

.header-actions {
    display: flex;
    align-items: center;
}

.pagination-container {
    margin-top: 20px;
    display: flex;
    justify-content: flex-end;
}

.el-table {
    margin-top: 16px;
}

.el-tag {
    font-weight: 500;
}

:deep(.el-table__row:hover) {
    background-color: #f5f7fa !important;
}

:deep(.el-table .cell) {
    padding: 0 8px;
}
</style>
