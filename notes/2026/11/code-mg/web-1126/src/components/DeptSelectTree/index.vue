<template>
    <div class="dept-select-tree">
        <el-tree-select
            v-model="deptValue"
            :data="treeData"
            multiple
            clearable
            show-checkbox
            check-on-click-node
            default-expand-all
            check-strictly
            :render-after-expand="false"
        />
    </div>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'

import { getAllOrgs } from '/@/api/backend/user/users'

import { listToTreeSelect } from '/@/utils/common'

const treeData = ref([])

const props = defineProps({
    deptValue: {
        type: Array,
        default: () => [],
    },
})

const emit = defineEmits(['update:deptValue'])

const deptValue = computed({
    get() {
        return props.deptValue
    },
    set(val) {
        emit('update:deptValue', val)
    },
})

const init = async () => {
    const t = await getAllOrgs()
    // 将name id 装换成label value
    const tt = t.result.map((item) => {
        return {
            ...item,
            label: item.name,
            value: item.id,
        }
    })
    treeData.value = listToTreeSelect(tt)
}

onMounted(() => {
    init()
})
</script>
<style lang="scss" scoped>
.dept-select-tree {
    width: 100%;
}
</style>
