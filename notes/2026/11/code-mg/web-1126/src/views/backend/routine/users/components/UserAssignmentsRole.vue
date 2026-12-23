<!-- 角色分配   2025年12月9日17:53:51  修改-->
<template>
    <el-dialog v-model="useUserRoleDialog" title="角色分配A" width="600px">
        <div class="user-assignments-role">
            <el-form :model="roleForm" ref="roleFormRef" :rules="rules" label-width="80px">
                <el-form-item label="角色名称" prop="name">
                    <el-input v-model="roleForm.roleNames" placeholder="请输入角色名称" readonly @click="useUserRoleTable = true" />
                </el-form-item>
            </el-form>
        </div>
        <template #footer>
            <span class="dialog-footer">
                <el-button @click="useUserRoleDialog = false">取消</el-button>
                <el-button type="primary" @click="onSubmit">确定</el-button>
            </span>
        </template>
    </el-dialog>

    <el-dialog v-model="useUserRoleTable" title="角色分配C" width="900px">
        <div class="search-container">
            <el-input
                style="width: 240px; margin-bottom: 8px"
                v-model="searchKey"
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
        :data="roleList" 
        stripe 
        border 
        :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }" 
        @row-click="handleRowClick">

        <!-- 要求 ,可多选-->
            <el-table-column width="55" align="center">
                <template #default="scope">
                    <el-checkbox :model-value="roleForm.roleIds" :label="scope.row.id" @click.stop="selectRow(scope.row)"></el-checkbox>
                </template>
            </el-table-column>
            <el-table-column prop="name" label="角色名称" />
            <el-table-column prop="id" label="角色ID" width="310" />
            <el-table-column prop="status" label="状态" width="80">
                <template #default="scope">
                    <el-tag :type="scope.row.status !== 1 ? 'success' : 'danger'">{{ scope.row.status !== 1 ? '启用' : '禁用' }}</el-tag>
                </template>
            </el-table-column>
        </el-table>
        <template #footer>
            <span class="dialog-footer">
                <el-button @click="useUserRoleTable = false">取消</el-button>
                <el-button type="primary" @click="useUserRoleTable = false">确定</el-button>
            </span>
        </template>
    </el-dialog>
</template>

<script setup>
import { ref, computed } from 'vue'

import { Search } from '@element-plus/icons-vue'

import { getRoleList } from '/@/api/backend/routine/role'

const searchKey = ref('')
const roleFormRef = ref(null)
const roleList = ref([])
const useUserRoleTable = ref(false)

const rules = {
    name: [
        {
            required: true,
            message: '请输入角色名称',
            trigger: 'blur',
        },
    ],
}

const emit = defineEmits(['update:userRoleDialog', 'update:roleForm', 'onSubimit'])

const props = defineProps({
    userRoleDialog: {
        type: Boolean,
        default: false,
    },
    roleForm: {
        type: Object,
        default: () => ({
            name: '',
        }),
    },
})

const roleForm = computed({
    get: () => props.roleForm,
    set: (val) => {
        emit('update:roleForm', val)
    },
})

const useUserRoleDialog = computed({
    get: () => props.userRoleDialog,
    set: (val) => {
        emit('update:userRoleDialog', val)
    },
})

// 选中行（点击单选按钮或整行）
const selectRow = (row) => {
    // selectedRowId.value = row.id
    roleForm.value.roleIds = row.id
    roleForm.value.roleNames = row.name
}

// 点击行时触发选中
const handleRowClick = (row) => {
    selectRow(row)
}

const handleSearchClear = () => {
    searchKey.value = ''
    initRoleList()
}

const handleSearch = () => {
    initRoleList()
}

const onSubmit = async () => {
    const t = await roleFormRef.value.validate()
    useUserRoleDialog.value = false
    t && emit('onSubimit')
}

const initRoleList = async () => {
    const params = {
        page: 1,
        pageSize: 10,
        key: searchKey.value,
    }
    const { result } = await getRoleList(params)
    roleList.value = result
}

initRoleList()
</script>
<style scoped>
:deep(.el-radio__label) {
    display: none;
}
</style>
