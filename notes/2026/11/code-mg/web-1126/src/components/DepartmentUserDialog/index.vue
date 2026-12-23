<template>
    <el-dialog v-model="dialogVisible" :title="title" width="1000px" :before-close="handleClose">
        <div class="department-user-dialog">
            <div class="left-panel">
                <div>
                    <el-button type="primary" size="small" @click="allUser" :icon="User">全部用户</el-button>
                </div>
                <el-tree
                    ref="departmentTree"
                    :data="departmentData"
                    :props="defaultProps"
                    default-expand-all
                    node-key="id"
                    highlight-current
                    @node-click="handleNodeClick"
                />
            </div>
            <div class="right-panel">
                <div class="search-box">
                    <el-input
                        style="width: 240px"
                        v-model="searchQuery"
                        placeholder="搜索用户"
                        clearable
                        size="small"
                        @clear="handleSearchClear"
                        @keyup.enter="handleSearch"
                    >
                        <template #append>
                            <el-button :icon="Search" @click="handleSearch" />
                        </template>
                    </el-input>
                </div>
                <div class="hasSelected" v-if="selectedUsers.length">
                    已选择：
                    <el-tag v-for="item in selectedUsers" :key="item.id" style="margin-right: 4px; margin-bottom: 4px">
                        <el-icon>
                            <User />
                        </el-icon>
                        {{ item.name }}
                    </el-tag>
                </div>
                <el-table
                    ref="userTableRef"
                    :data="allUserData"
                    border
                    style="width: 100%"
                    @row-click="handleCurrentcheckChange"
                    @selection-change="handleSelectionChange"
                >
                    <el-table-column type="selection" width="55" />
                    <el-table-column prop="name" label="姓名" />
                    <el-table-column prop="account" label="账号" />
                    <el-table-column prop="organizations" label="所属部门" />
                    <el-table-column prop="status" label="状态">
                        <template #default="scope">
                            <el-tag :type="scope.row.status === 1 ? 'danger' : 'success'">
                                {{ scope.row.status === 1 ? '停用' : '正常' }}
                            </el-tag>
                        </template>
                    </el-table-column>
                </el-table>
                <div class="pagination">
                    <el-pagination
                        v-model:current-page="currentPage"
                        v-model:page-size="pageSize"
                        :page-sizes="[10, 20, 50, 100]"
                        layout="total, sizes, prev, pager, next, jumper"
                        :total="totalCount"
                        @size-change="handleSizeChange"
                        @current-change="handleCurrentChange"
                    />
                </div>
            </div>
        </div>
        <template #footer>
            <span class="dialog-footer">
                <el-button @click="handleCancel">取消</el-button>
                <el-button type="primary" @click="handleConfirm">确认</el-button>
            </span>
        </template>
    </el-dialog>
</template>

<script setup>
import { ref, computed, watch, onMounted, nextTick } from 'vue'
import { Search, User } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'

import { getUserList } from '/@/api/backend/user/users'

const props = defineProps({
    // 弹窗标题
    title: {
        type: String,
        default: '选择用户',
    },
    // 部门数据
    departmentData: {
        type: Array,
        default: () => [],
    },
    // 需要默认选中的用户ID数组
    selectedUserIds: {
        type: Array,
        default: () => [],
    },
    // 是否显示
    visible: {
        type: Boolean,
        default: false,
    },
})

const emit = defineEmits(['update:visible', 'confirm', 'cancel'])

// 控制弹窗显示
const dialogVisible = computed({
    get() {
        return props.visible
    },
    set(value) {
        emit('update:visible', value)
    },
})

// 部门树配置
const defaultProps = {
    children: 'children',
    label: 'name',
}

// 搜索相关
const searchQuery = ref('')
const currentorganizationIds = ref('')
const currentDepartmentId = ref(null)
const userTableRef = ref(null)

// 分页相关
const currentPage = ref(1)
const totalCount = ref(1)
const pageSize = ref(10)

// 用户数据相关
const allUserData = ref([])
const selectedUsers = ref([])

const allUser = () => {
    currentorganizationIds.value = ''
    searchQuery.value = ''
    initUser()
}

const initUser = async () => {
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        orgId: currentorganizationIds.value,
        key: searchQuery.value.trim(),
    }
    const t = await getUserList(params)
    allUserData.value = t.data
    totalCount.value = t.count

    filterSelectUsers(selectedUsers.value)
}

onMounted(() => {
    initUser()
})

// // 监听选中的用户ID变化
watch(
    () => props.selectedUserIds,
    (newVal) => {
        selectedUsers.value = newVal
        if (newVal && newVal.length > 0) {
            nextTick(() => {
                filterSelectUsers(newVal)
            })
        }
    }
)

const filterSelectUsers = (newVal) => {
    if (!newVal.length) return
    const ids = newVal.map((id) => id.id)
    const selected = allUserData.value.filter((user) => ids.includes(user.id))
    try {
        nextTick(() => {
            userTableRef.value.clearSelection()
            selected.forEach((user) => {
                userTableRef.value.toggleRowSelection(user, true)
                console.log(user)
            })
        })
    } catch (error) {}
}

// 处理部门节点点击
const handleNodeClick = (data) => {
    currentDepartmentId.value = data.id
    currentorganizationIds.value = data.id
    currentPage.value = 1
    initUser()
}

// 搜索用户
const handleSearch = () => {
    currentPage.value = 1
    initUser()
}

// 清除搜索
const handleSearchClear = () => {
    searchQuery.value = ''
    handleSearch()
}

// 分页大小变化
const handleSizeChange = (val) => {
    pageSize.value = val
    initUser()
}

// 当前页变化
const handleCurrentChange = (val) => {
    currentPage.value = val
    initUser()
}

const handleCurrentcheckChange = (row) => {
    userTableRef.value.toggleRowSelection(row)
}

// 用户选择变化
const handleSelectionChange = (selection) => {
    const selectedUserIds = selectedUsers.value.map((user) => user.id)
    const t = allUserData.value.filter((user) => selectedUserIds.includes(user.id))
    // 在判断selection中是否包含t中的元素 如果没有包含 则说明删除了
    const deletedUsers = t.filter((user) => !selection.includes(user))
    if (deletedUsers.length) {
        // 更新已选中的用户列表
        deletedUsers.forEach((user) => {
            selectedUsers.value = selectedUsers.value.filter((selectedUser) => selectedUser.id !== user.id)
        })
    } else {
        // 新增用户,去重已选中的
        selection.forEach((user) => {
            if (!selectedUsers.value.some((selectedUser) => selectedUser.id === user.id)) {
                selectedUsers.value.push(user)
            }
        })
    }
}

// 确认选择
const handleConfirm = () => {
    if (selectedUsers.value.length === 0) {
        ElMessage.warning('请至少选择一个用户')
        return
    }
    emit('confirm', selectedUsers.value)
    // 初始化参数
    initAll()
    dialogVisible.value = false
}

const initAll = () => {
    // 初始化参数
    selectedUsers.value = []
    currentPage.value = 1
    totalCount.value = 1
    pageSize.value = 10
    searchQuery.value = ''
    currentorganizationIds.value = ''
    currentDepartmentId.value = null
    userTableRef.value.clearSelection()
}

// 取消
const handleCancel = () => {
    emit('cancel')
    initAll()
    dialogVisible.value = false
}

// 关闭弹窗
const handleClose = (done) => {
    handleCancel()
    done()
}
</script>

<style scoped>
.hasSelected {
    margin-bottom: 8px;
}
.department-user-dialog {
    display: flex;
    height: 60vh;
}

.left-panel {
    width: 220px;
    padding-right: 10px;
    border-right: 1px solid #ebeef5;
    overflow: auto;
}

.right-panel {
    width: 70%;
    padding-left: 10px;
    display: flex;
    flex-direction: column;
}

.search-box {
    margin-bottom: 10px;
}

.pagination {
    margin-top: 10px;
    display: flex;
    justify-content: flex-end;
}
</style>
