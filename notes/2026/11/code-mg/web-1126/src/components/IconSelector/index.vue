<template>
    <div class="icon-selector-wrapper">
        <el-input v-model="modelValue" placeholder="请选择图标" readonly v-bind="$attrs" @click="showDialog = true">
            <template #append>
                <el-button @click="showDialog = true">
                    <el-icon><Search /></el-icon>选择图标
                </el-button>
            </template>
            <template #prefix v-if="modelValue">
                <el-icon>
                    <component :is="getIconComponent(modelValue)" />
                </el-icon>
            </template>
        </el-input>

        <el-dialog v-model="showDialog" title="选择图标" width="800px" v-bind="dialogProps">
            <div class="icon-selector">
                <el-input v-model="searchText" placeholder="搜索图标..." clearable style="margin-bottom: 20px" />

                <el-scrollbar height="400px">
                    <div class="icon-grid">
                        <div
                            v-for="icon in filteredIcons"
                            :key="icon"
                            class="icon-item"
                            :class="{ 'icon-item-active': modelValue === icon }"
                            @click="handleSelect(icon)"
                        >
                            <el-icon :size="iconSize">
                                <component :is="getIconComponent(icon)" />
                            </el-icon>
                            <div class="icon-name">{{ icon }}</div>
                        </div>
                    </div>
                </el-scrollbar>
            </div>

            <template #footer>
                <el-button @click="showDialog = false">取消</el-button>
                <el-button type="primary" @click="showDialog = false">确定</el-button>
            </template>
        </el-dialog>
    </div>
</template>

<script setup>
import { ref, computed, defineProps, defineEmits } from 'vue'
import * as ElementPlusIcons from '@element-plus/icons-vue'
import * as IconParkIcons from '@icon-park/vue-next'

const props = defineProps({
    modelValue: {
        type: String,
        default: '',
    },
    // 图标大小
    iconSize: {
        type: Number,
        default: 24,
    },
    // 对话框属性
    dialogProps: {
        type: Object,
        default: () => ({}),
    },
    // 自定义图标库
    iconLibs: {
        type: Array,
        default: () => ['element-plus', 'icon-park'],
    },
})

const emit = defineEmits(['update:modelValue', 'change'])

const modelValue = computed({
    get() {
        return props.modelValue
    },
    set(value) {
        emit('update:modelValue', value)
    },
})

// 合并图标库
const allIcons = {
    'element-plus': ElementPlusIcons,
    'icon-park': IconParkIcons,
}

// 获取启用的图标库
const enabledIcons = computed(() => {
    const icons = {}
    props.iconLibs.forEach((lib) => {
        if (allIcons[lib]) {
            Object.assign(icons, allIcons[lib])
        }
    })
    return icons
})

// 图标列表
const iconList = computed(() => {
    return Object.keys(enabledIcons.value)
        .filter((name) => name !== 'Menu' && name !== 'Loading' && name.length < 20)
        .sort()
})

// 搜索文本
const searchText = ref('')
// 显示对话框
const showDialog = ref(false)

// 过滤后的图标列表
const filteredIcons = computed(() => {
    if (!searchText.value) return iconList.value
    return iconList.value.filter((icon) => icon.toLowerCase().includes(searchText.value.toLowerCase()))
})

// 获取图标组件
const getIconComponent = (iconName) => {
    for (const lib of props.iconLibs) {
        if (allIcons[lib] && allIcons[lib][iconName]) {
            return allIcons[lib][iconName]
        }
    }
    return enabledIcons.value['Menu']
}

// 选择图标
const handleSelect = (iconName) => {
    emit('update:modelValue', iconName)
    emit('change', iconName)
    // 可以立即关闭对话框，或者让用户点击确定按钮
    // showDialog.value = false;
}
</script>

<style scoped>
.icon-selector {
    padding: 10px;
}

.icon-grid {
    display: grid;
    grid-template-columns: repeat(6, 1fr);
    gap: 15px;
}

.icon-item {
    display: flex;
    flex-direction: column;
    align-items: center;
    padding: 15px;
    cursor: pointer;
    border-radius: 4px;
    transition: all 0.3s;
}

.icon-item:hover {
    background-color: #f5f7fa;
}

.icon-item-active {
    background-color: var(--el-color-primary-light-9);
    color: var(--el-color-primary);
}

.icon-name {
    margin-top: 8px;
    font-size: 12px;
    text-align: center;
    word-break: break-all;
}
</style>
