<template>
    <el-dialog v-model="dialogVisible" title="角色分配可见菜单" width="800px" :before-close="handleClose">
        <div class="role-menu-container">
            <div class="menu-tree-container">
                <el-tree
                    ref="menuTree"
                    :data="menuData"
                    show-checkbox
                    node-key="id"
                    :props="defaultProps"
                    :default-expand-all="true"
                    :expand-on-click-node="true"
                    :check-strictly="false"
                    @check="handleCheckChange"
                />
            </div>
        </div>

        <template #footer>
            <span class="dialog-footer">
                <el-button @click="handleClose">取消</el-button>
                <el-button type="primary" @click="handleConfirm">确认</el-button>
            </span>
        </template>
    </el-dialog>
</template>

<script setup>
import { ref, reactive, onMounted, computed, watch, nextTick } from 'vue'
import { ElMessage } from 'element-plus'

const props = defineProps({
    // 是否显示弹窗
    visible: {
        type: Boolean,
        default: false,
    },
    // 菜单数据
    menuData: {
        type: Array,
        default: () => [],
    },
    // 已分配的菜单ID数组
    assignedMenuIds: {
        type: Array,
        default: () => [],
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

// 角色表单
const roleForm = reactive({
    name: '',
    code: '',
})

// 树形控件配置
const defaultProps = {
    children: 'children',
    label: 'name',
    disabled: (data) => {
        return false
    },
}

// 树形控件引用
const menuTree = ref(null)

// 初始化角色信息
onMounted(() => {
    if (props.roleInfo) {
        roleForm.name = props.roleInfo.name
        roleForm.code = props.roleInfo.code
    }

    // 初始化时设置已选中的菜单
    if (props.assignedMenuIds && props.assignedMenuIds.length > 0 && menuTree.value) {
        nextTick(() => {
            menuTree.value.setCheckedKeys(props.assignedMenuIds)
        })
    }
})

// 监听角色信息变化
watch(
    () => props.roleInfo,
    (newVal) => {
        if (newVal) {
            roleForm.name = newVal.name
            roleForm.code = newVal.code
        }
    }
)

// 监听菜单数据变化
watch(
    () => props.menuData,
    (newVal) => {
        if (newVal && newVal.length > 0 && menuTree.value) {
            nextTick(() => {
                // 如果已有选中的菜单，重新设置
                if (props.assignedMenuIds && props.assignedMenuIds.length > 0) {
                    menuTree.value.setCheckedKeys(props.assignedMenuIds)
                }
            })
        }
    }
)

// 监听已分配菜单ID变化
watch(
    () => props.assignedMenuIds,
    (newVal) => {
        if (newVal && newVal.length > 0 && menuTree.value) {
            nextTick(() => {
                menuTree.value.setCheckedKeys(newVal)
            })
        }
    }
)

// 展开所有节点
const expandAll = () => {
    if (menuTree.value) {
        menuTree.value.setCurrentKey(null)
        menuTree.value.setCheckedKeys([])
        const nodes = menuTree.value.store.nodesMap
        for (const node of Object.values(nodes)) {
            menuTree.value.store._setExpanded(node, true)
        }
    }
}

// 折叠所有节点
const collapseAll = () => {
    if (menuTree.value) {
        menuTree.value.setCurrentKey(null)
        menuTree.value.setCheckedKeys([])
        const nodes = menuTree.value.store.nodesMap
        for (const node of Object.values(nodes)) {
            menuTree.value.store._setExpanded(node, false)
        }
    }
}

// 处理节点勾选变化
const handleCheckChange = (data, checked, indeterminate) => {
    console.log('菜单选择变化:', data, checked, indeterminate)
    // 这里可以添加额外的处理逻辑
}

// 确认分配
const handleConfirm = () => {
    if (menuTree.value) {
        const checkedKeys = menuTree.value.getCheckedKeys()
        const halfCheckedKeys = menuTree.value.getHalfCheckedKeys()
        const allCheckedKeys = [...checkedKeys, ...halfCheckedKeys]

        if (allCheckedKeys.length === 0) {
            ElMessage.warning('请至少选择一个菜单')
            return
        }

        emit('confirm', allCheckedKeys)
        dialogVisible.value = false
    }
}

// 取消
const handleClose = (done) => {
    emit('cancel')

    dialogVisible.value = false
    done()
}

// 暴露方法给父组件
defineExpose({
    expandAll,
    collapseAll,
})
</script>

<style scoped>
.role-menu-container {
    display: flex;
    height: 60vh;
}

.role-info {
    width: 30%;
    padding-right: 20px;
    border-right: 1px solid #ebeef5;
}

.menu-tree-container {
    width: 98%;
    padding-left: 20px;
}

.tree-header {
    margin-bottom: 10px;
    display: flex;
    align-items: center;
    gap: 10px;
}

.el-tree {
    height: calc(100% - 40px);
    overflow: auto;
}
</style>
