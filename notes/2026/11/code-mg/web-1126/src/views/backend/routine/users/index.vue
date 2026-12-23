<template>
    <div class="users-menu-container default-main">
        <div class="users-tree-container">
            <div class="header-user">
                <el-button type="primary" size="small" @click="allUser" :icon="User">全部用户</el-button>
            </div>
            <el-tree
                ref="menuTree"
                :data="menuData"
                node-key="id"
                :props="defaultProps"
                :default-expand-all="true"
                :expand-on-click-node="true"
                :check-strictly="true"
                highlight-current
                @node-click="handleNodeClick"
            />
        </div>
        <div class="users-table-container">
            <div class="search-container">
                <el-button type="primary" @click="handleAdd" :icon="Plus">新增用户</el-button>
                <el-input
                    style="width: 240px; margin-left: 10px"
                    v-model="userParams.key"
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
            <el-table
                ref="userTableRef"
                :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
                stripe
                :data="allUserData"
                border
                style="width: 100%"
            >
                <el-table-column type="selection" width="55" />
                <template v-for="item in columns" :key="item.prop">
                    <el-table-column v-if="item.prop === 'actions'" label="操作" :formatter="item.format" :width="item.width">
                        <template #default="scope">
                            <el-button type="primary" size="small" plain :icon="Edit" @click="handleEdit(scope.row)">编辑</el-button>
                            <el-button type="success" size="small" plain :icon="Notification" @click="handleRole(scope.row)">分配角色</el-button>
                            <el-popconfirm title="确认停用该用户吗？" @confirm="handleDelete(scope.row.id)">
                                <template #reference>
                                    <el-button size="small" type="danger" plain :icon="CircleClose" style="margin-left: 8px"> 停用 </el-button>
                                </template>
                            </el-popconfirm>
                        </template>
                    </el-table-column>
                    <el-table-column v-else-if="item.prop === 'status'" :label="item.label" :prop="item.prop">
                        <template #default="scope">
                            <el-tag :type="scope.row.status !== 1 ? 'success' : 'danger'">{{ scope.row.status !== 1 ? '启用' : '禁用' }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column
                        v-else
                        :label="item.label"
                        :prop="item.prop"
                        :width="item.width"
                        :show-overflow-tooltip="item.showOverflowTooltip"
                    />
                </template>
            </el-table>
            <div class="pagination-container">
                <el-pagination
                    v-model:current-page="userParams.page"
                    v-model:page-size="userParams.limit"
                    :page-sizes="[10, 20, 50, 100]"
                    layout="total, sizes, prev, pager, next, jumper"
                    :total="userParams.totalCount"
                    @size-change="handleSizeChange"
                    @current-change="handleCurrentChange"
                />
            </div>
        </div>
        <!-- 新增编辑用户 -->
        <PopUserInfo ref="popUserInfoRef" v-model:popVisible="userDialogVisible" :user-info="userInfoData" @onSubimit="handPopUserInfo" />

        <!-- 角色分配 -->
        <user-assignments-role
            ref="userAssignmentsRoleRef"
            v-model:userRoleDialog="roleDialogVisible"
            v-model:roleForm="userInfoData"
            @onSubimit="handPopRoleInfo"
        />
    </div>
</template>
<script setup>
import { onMounted, reactive, ref } from 'vue'
import { Edit, CircleClose, User, Search, Plus, Notification } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'

import { cloneDeep } from 'lodash-es'

import { getorgsList } from '/@/api/backend/routine/config'

import { getUserList, changeUserStatus, addOrUpdateUser } from '/@/api/backend/user/users'

import { AssignRoleUsersMenu } from '/@/api/backend/routine/role'

import { listToTreeSelect } from '/@/utils/common'

import PopUserInfo from './components/PopUserInfo.vue'
import UserAssignmentsRole from './components/UserAssignmentsRole.vue'

const columns = ref([
    {
        label: '姓名',
        prop: 'name',
        showOverflowTooltip: true,
    },
    {
        label: '账号',
        prop: 'account',
        showOverflowTooltip: true,
    },
    {
        label: '所属部门',
        prop: 'organizations',
        showOverflowTooltip: true,
    },
    {
        label: '职务',
        prop: 'positionName',
        showOverflowTooltip: true,
    },
    {
        label: '岗位',
        prop: 'titleName',
        showOverflowTooltip: true,
    },
    {
        label: '角色',
        prop: 'roleNames',
        showOverflowTooltip: true,
    },
    {
        label: '工作时长',
        prop: 'workTime',
        showOverflowTooltip: true,
    },
    {
        label: '入职时间',
        prop: 'inDate',
        showOverflowTooltip: true,
    },
    {
        label: '直属上级',
        prop: 'parentName',
        showOverflowTooltip: true,
    },
    {
        label: 'PIN',
        prop: 'pin',
        showOverflowTooltip: true,
    },
    {
        label: '状态',
        prop: 'status',
        showOverflowTooltip: true,
    },
    {
        label: '操作',
        prop: 'actions',
        width: 272,
    },
])

const roleDialogVisible = ref(false)

const userDialogVisible = ref(false)
const userInfoData = ref({
    name: '',
    account: '',
    jobNo: '',
    password: '',
    status: 0,
    organizationIds: [],
    parentId: [],
    parentName: [],
    workTime: 8,
    pin: '',
    description: '',
})

const menuData = ref([])
const allUserData = ref([])
const userParams = reactive({
    page: 1,
    limit: 15,
    orgId: '',
    key: '',
    totalCount: 0,
})

// 树形控件配置
const defaultProps = {
    children: 'children',
    label: 'name',
    disabled: (data) => {
        return false
    },
}
// 新增用户
const handleAdd = () => {
    userInfoData.value = {
        name: '',
        account: '',
        jobNo: '',
        password: '',
        status: 0,
        organizationIds: [],
        parentId: [],
        parentName: [],
        workTime: 8,
        pin: '',
        description: '',
    }
    userDialogVisible.value = true
}

const handleRole = (row) => {
    roleDialogVisible.value = true
    userInfoData.value = row
}

// 编辑用户
const handleEdit = (row) => {
    userInfoData.value = {
        ...row,
        // 去除数组空元素
        organizationIds: !row.organizationIds ? [] : row.organizationIds.indexOf(',') > -1 ? row.organizationIds.split(',') : [row.organizationIds],
        parentId: !row.parentId ? [] : row.parentId.indexOf(',') > -1 ? row.parentId.split(',') : [row.parentId],
        parentName: !row.parentName ? [] : row.parentName.indexOf(',') > -1 ? row.parentName.split(',') : [row.parentName],
    }
    userDialogVisible.value = true
}

// 用户弹窗返回
const handPopUserInfo = async (data) => {
    const dts = cloneDeep(data)
    if (dts.organizationIds) {
        dts.organizationIds = dts.organizationIds.join(',')
    }
    if (dts.parentId) {
        dts.parentId = dts.parentId.join(',')
    }
    if (dts.parentName) {
        dts.parentName = dts.parentName.join(',')
    }
    const t = await addOrUpdateUser(dts)
    if (t.code === 200) ElMessage.success('操作成功')
    userDialogVisible.value = false
    initUser()
}

const handPopRoleInfo = async () => {
    // console.log(userInfoData.value)

    let params ={
        type: 'UserRole',
        firstId: userInfoData.value.id,
        secIds:  userInfoData.value.roleIds.split(','), // 转换为数组//[userInfoData.value.roleIds], 不然会导致在用户管理 分配角色后 用户登录不进去
    }
    const t = await AssignRoleUsersMenu(params)
    if (t.code === 200) ElMessage.success('操作成功')
    roleDialogVisible.value = false
    initUser()
}

const initUser = async () => {
    const t = await getUserList({ ...userParams })
    userParams.totalCount = t.count || 0
    allUserData.value = t.data || []
}

// 停用角色
const handleDelete = async (id) => {
    const t = await changeUserStatus({
        Id: id,
        Status: 1,
    })
    if (t.code === 200) {
        ElMessage.success('停用成功')
        initUser()
    }
}

const allUser = () => {
    userParams.page = 1
    userParams.key = ''
    userParams.orgId = ''
    initUser()
}

const handleNodeClick = ({ id }) => {
    userParams.key = ''
    userParams.orgId = id
    initUser()
}

// 清除搜索
const handleSearchClear = () => {
    userParams.key = ''
    initUser()
}

const handleSearch = () => {
    userParams.page = 1
    initUser()
}

// 分页大小改变
const handleSizeChange = (val) => {
    userParams.limit = val
    initUser()
}

// 当前页改变
const handleCurrentChange = (val) => {
    userParams.page = val
    initUser()
}

onMounted(async () => {
    const t = await getorgsList()
    menuData.value = listToTreeSelect(t.result)
    initUser()
})
</script>
<style scoped lang="scss">
.users-menu-container {
    display: flex;
    overflow: hidden;
    .header-user {
        width: 100%;
        margin: 10px;
        box-sizing: border-box;
    }
    .users-tree-container {
        overflow-y: auto;
        overflow-x: hidden;
        width: 220px;
        background-color: #fff;
        height: calc(100vh - 140px);
    }
    .users-table-container {
        flex: 1;
        background-color: #fff;
        margin-left: 10px;
        padding: 10px;
        .search-container {
            margin-bottom: 8px;
        }
        .pagination-container {
            margin-top: 20px;
            display: flex;
            justify-content: flex-end;
        }
    }
}
</style>
