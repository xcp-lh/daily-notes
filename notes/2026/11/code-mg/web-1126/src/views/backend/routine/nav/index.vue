<template>
    <div class="menu-management default-main">
        <div class="header">
            <el-button type="primary" @click="handleAddRootMenu">添加根菜单</el-button>
        </div>

        <div class="content">
            <!-- 菜单树 -->
            <div class="menu-tree">
                <el-table
                    stripe
                    row-key="id"
                    default-expand-all
                    :data="menuTreeData"
                    :tree-props="{ children: 'children' }"
                    border
                    style="width: 100%"
                    :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
                    @row-click="handleNodeClick"
                >
                    <el-table-column
                        v-for="(item, index) in cloumns"
                        :key="index"
                        :prop="item.prop"
                        :width="item.width"
                        :label="item.label"
                        :formatter="item.formatter"
                        :align="item.align"
                        :fixed="item.fixed"
                        :show-overflow-tooltip="item.showOverflowTooltip"
                    >
                        <template #default="scope">
                            <div v-if="item.prop === 'iconName'">
                                <el-icon>
                                    <component :is="getIconComponent(scope.row.iconName)" />
                                </el-icon>
                            </div>
                            <div class="display-center" v-if="item.prop === 'action'">
                                <el-button type="primary" plain size="small" :icon="Plus" @click.stop="handleAddChild(scope.row)">
                                    添加子菜单
                                </el-button>
                                <el-button type="primary" plain size="small" :icon="Edit" @click.stop="handleEdit(scope.row)"> 编辑 </el-button>
                                <el-button type="danger" plain size="small" :icon="Delete" @click.stop="handleDelete(scope.row)"> 删除 </el-button>
                            </div>
                        </template>
                    </el-table-column>
                </el-table>
            </div>

            <!-- 菜单表单 -->
            <div class="menu-form">
                <el-form ref="menuFormRef" :model="currentMenu" :rules="menuRules" label-width="100px" v-if="showForm">
                    <el-form-item label="菜单名称" prop="name">
                        <el-input v-model="currentMenu.name" placeholder="请输入菜单名称" />
                    </el-form-item>
                 <el-form-item label="所属组织" prop="orgName">
                        <el-input v-model="currentMenu.orgName" placeholder="请输入所属组织" />
                    </el-form-item>
                    <el-form-item label="菜单URL" prop="url">
                        <el-input v-model="currentMenu.url" placeholder="请输入菜单URL" />
                    </el-form-item>

                    <el-form-item label="组件URL" prop="component">
                        <el-input v-model="currentMenu.component" placeholder="请输入菜单URL" />
                    </el-form-item>

                    <el-form-item label="上级菜单" prop="parentId">
                        <el-tree-select
                            v-model="currentMenu.parentId"
                            :data="modulesTreeRoot"
                            :render-after-expand="false"
                            check-strictly
                            check-on-click-node
                        />
                    </el-form-item>
                    <el-form-item label="启用缓存" prop="keepAlive">
                        <el-switch v-model="currentMenu.keepAlive" />
                    </el-form-item>

                    <el-form-item label="图标名称" prop="iconName">
                        <IconSelector v-model="currentMenu.iconName" />
                        <div class="icon-preview" v-if="currentMenu.iconName">
                            <span>当前图标：</span>
                            <el-tag>
                                <el-icon>
                                    <component :is="getIconComponent(currentMenu.iconName)" />
                                </el-icon>
                                {{ currentMenu.iconName }}
                            </el-tag>
                        </div>
                    </el-form-item>

                    <el-form-item label="排序号" prop="sortNo">
                        <el-input-number v-model="currentMenu.sortNo" :min="0" />
                    </el-form-item>

                    <el-form-item label="状态" prop="status">
                        <el-radio-group v-model="currentMenu.status">
                            <el-radio :label="0">启用</el-radio>
                            <el-radio :label="1">禁用</el-radio>
                        </el-radio-group>
                    </el-form-item>

                    <el-form-item>
                        <el-button type="primary" @click="submitForm">保存</el-button>
                        <el-button @click="cancelForm">取消</el-button>
                    </el-form-item>
                </el-form>

                <div class="empty-tip" v-else>
                    <el-empty description="请选择菜单节点或添加新菜单" />
                </div>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Edit, Delete } from '@element-plus/icons-vue'

import * as Icons from '@element-plus/icons-vue'
import * as IconParkIcons from '@icon-park/vue-next'

import { listToTreeSelect } from '/@/utils/common'

import { cloneDeep } from 'lodash-es'

import IconSelector from '/@/components/IconSelector/index.vue'

import { navModules, addNav, deleteNav, updateNav, getNavByList } from '/@/api/backend/routine/config'

// 原始菜单数据
const originalMenuData = ref([])
const modulesTreeRoot = ref([])

const cloumns = ref([
    {
        label: '菜单名称',
        prop: 'name',
        showOverflowTooltip: true,
        width: 130,
    },
    {
        label: '菜单URL',
        prop: 'url',
        showOverflowTooltip: true,
    },
    {
        label: '组件URL',
        prop: 'component',
        showOverflowTooltip: true,
    },
    {
        label: '图标名称',
        prop: 'iconName',
        align: 'center',
    },
    {
        label: '排序号',
        prop: 'sortNo',
        align: 'center',
    },
    {
        label: '操作',
        prop: 'action',
        fixed: 'right',
        width: 280,
    },
])

// 转换为树形结构需要的数据格式
const menuTreeData = computed(() => {
    // 根据sortNo排序
    return originalMenuData.value
        .map((menu) => ({
            ...menu.item,
            children: menu.children.map((child) => child.item).sort((a, b) => a.sortNo - b.sortNo),
        }))
        .sort((a, b) => a.sortNo - b.sortNo)
})

// 当前选中的菜单
const currentMenu = ref({
    id: '',
    name: '',
    url: '',
    iconName: '',
    status: 0,
    sortNo: 0,
    parentId: null,
    component: '',
    parentName: '',
    cascadeId: '',
    keepAlive: false,
})

// 表单显示状态
const showForm = ref(false)
// 表单操作类型：add | edit
const formAction = ref('add')
// 表单引用
const menuFormRef = ref(null)

// 表单验证规则
const menuRules = {
    name: [{ required: true, message: '请输入菜单名称', trigger: 'blur' }],
    iconName: [{ required: true, message: '请选择图标名称', trigger: 'blur' }],
    sortNo: [{ required: true, message: '请输入排序号', trigger: 'blur' }],
}

// 根据图标名称获取图标组件
const getIconComponent = (iconName) => {
    const allIcons = {
        'element-plus': Icons,
        'icon-park': IconParkIcons,
    }
    for (const lib of ['element-plus', 'icon-park']) {
        if (allIcons[lib] && allIcons[lib][iconName]) {
            return allIcons[lib][iconName]
        }
    }
    return 'Menu'
}

// 生成级联ID
const generateCascadeId = (parentCascadeId) => {
    if (!parentCascadeId) return '.0.'
    const parts = parentCascadeId.split('.').filter(Boolean)
    parts.push('0')
    return `.${parts.join('.')}.`
}

// 处理节点点击
const handleNodeClick = (data) => {
    formAction.value = 'edit'
    currentMenu.value = { ...data }
    showForm.value = true
}

// 添加根菜单
const handleAddRootMenu = () => {
    formAction.value = 'add'
    currentMenu.value = {
        id: '',
        name: '',
        url: '',
        iconName: '',
        status: 0,
        sortNo: 0,
        parentId: null,
        component: '',
        parentName: '',
        cascadeId: generateCascadeId(null),
        keepAlive: false,
    }
    showForm.value = true
}

// 添加子菜单
const handleAddChild = (data) => {
    formAction.value = 'add'
    currentMenu.value = {
        id: '',
        name: '',
        url: '',
        iconName: '',
        status: 0,
        sortNo: 0,
        component: '',
        parentName: '',
        parentId: data.id,
        cascadeId: generateCascadeId(data.cascadeId),
        keepAlive: false,
    }
    showForm.value = true
}

// 编辑菜单
const handleEdit = (data) => {
    formAction.value = 'edit'
    currentMenu.value = { ...data }
    showForm.value = true
}

// 删除菜单
const handleDelete = async (data) => {
    try {
        await ElMessageBox.confirm(`确定要删除菜单 "${data.name}" 吗？删除后无法恢复！`, '警告', {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            type: 'warning',
        })

        // 实际项目中这里应该调用API删除
        const t = await deleteNav([data.id])
        if (t.code === 200) {
            init()
            ElMessage.success('删除成功')
            showForm.value = false
        }
    } catch (error) {
        ElMessage.info('已取消删除')
    }
}

// 提交表单
const submitForm = async () => {
    try {
        await menuFormRef.value.validate()
        const api = formAction.value === 'add' ? addNav : updateNav
        const data = cloneDeep(currentMenu.value)
        const t = await api({ ...data, parentId: data.parentId === '根节点' ? '' : data.parentId })
        if (t.code === 200) {
            init()
            initList()
            ElMessage.success('保存成功')
            showForm.value = false
        }
    } catch (error) {
        console.error('表单验证失败:', error)
    }
}

const cancelForm = () => {
    showForm.value = false
}

const init = async () => {
    const t = await navModules()
    originalMenuData.value = t.result//.filter(e=>e.status ===0)
}

const initList = async () => {

    console.log(localStorage.getItem("loginOrgId").toString()," 我想成为Android逆向")
    const t = await getNavByList()
    const tree = t.result.map(function (item) {
        return {
            sortNo: item.sortNo,
            value: item.id,
            label: item.name,
            id: item.id,
            name: item.name,
            iconName: item.iconName,
            parentId: item.parentId || null,
            code: item.code,
            url: item.url,
            cascadeId: item.cascadeId,
            isSys: item.isSys,
            keepAlive: item.keepAlive,
        }
    })

    const trt = [
        {
            name: '根节点',
            parentId: null,
            id: '',
            value: '根节点',
            label: '根节点',
        },
    ]
    modulesTreeRoot.value = t.result.length ? listToTreeSelect(tree) : []
    modulesTreeRoot.value = modulesTreeRoot.value.concat(trt)
}

onMounted(() => {
    // 可以在这里加载菜单数据
    init()
    initList()
})
</script>

<style scoped>
.menu-management {
    padding: 20px;
    height: 100%;
    background-color: #fff;
    overflow-y: hidden;
}

.header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.content {
    display: flex;
}

.menu-tree {
    width: 50%;
    padding-right: 20px;
    border-right: 1px solid #eee;
    height: calc(100vh - 230px);
    overflow-y: auto;
}

.menu-form {
    width: 50%;
    padding-left: 20px;
    overflow-y: auto;
}

.custom-tree-node {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 14px;
    padding-right: 8px;
}

.menu-icon {
    margin-right: 5px;
}

.node-actions {
    margin-left: 10px;
}

.icon-preview {
    margin-top: 5px;
    display: flex;
    align-items: center;
    gap: 5px;
}

.empty-tip {
    height: 100%;
    display: flex;
    align-items: center;
    justify-content: center;
}
</style>
