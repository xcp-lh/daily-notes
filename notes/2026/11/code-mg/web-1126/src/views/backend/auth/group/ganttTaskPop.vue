<script setup>
import { toRefs, ref } from 'vue'

const dialogVisible = ref(false)

const props = defineProps({
    taskObject: {
        type: Object,
        default: () => {},
    },
})

const emit = defineEmits(['update:dialogVisible'])

const showDialog = () => {
    dialogVisible.value = !dialogVisible.value
}
defineExpose({
    showDialog,
})
</script>
<template>
    <div class="my-dialog">
        <el-dialog v-model="dialogVisible" class="auth-dialog" title="任务详情" width="500" style="padding: 10px">
            <template #header>
                <Icon name="el-icon-Grid" color="var(--el-menu-active-color)" class="nav-menu-FullScreen" size="18"></Icon>
                <span>项目详情</span>
            </template>
            <div class="dialog-content">
                <ul>
                    <li>
                        <span class="left-width">任务名称：</span><span>{{ taskObject.title }}</span>
                    </li>
                    <li>
                        <span class="left-width">输出文件：</span><span>{{ taskObject.owner || '-' }}</span>
                    </li>
                    <li>
                        <span class="left-width">任务状态：</span><span>{{ taskObject.level }}</span>
                    </li>
                    <li>
                        <span class="left-width">责任人：</span><span>{{ taskObject.owner || '-' }}</span>
                    </li>
                    <li>
                        <span class="left-width"> 研发天数：</span><span>{{ taskObject.progress }}天</span>
                    </li>
                    <li>
                        <span class="left-width"> 开始时间：</span><span>{{ taskObject.start }}</span>
                    </li>
                    <li>
                        <span class="left-width">结束时间：</span><span>{{ taskObject.end }}</span>
                    </li>
                </ul>
            </div>
            <template #footer>
                <div class="dialog-footer">
                    <!-- <el-button @click="emit('update:dialogVisible', $event.target.value)">取消</el-button> -->
                    <el-button size="small" type="primary" @click="dialogVisible = false"> 确定 </el-button>
                </div>
            </template>
        </el-dialog>
    </div>
</template>
<style scoped lang="scss">
.my-dialog {
    .auth-dialog {
        .dialog-content {
            font-size: 14px;
            li {
                margin-bottom: 8px;
                display: flex;
                align-items: center;
                span {
                    color: #333;
                }
                .left-width {
                    width: 150px;
                    text-align: right;
                    margin-right: 8px;
                    color: #666;
                }
            }
        }
    }
    :deep(.el-dialog__footer) {
        padding-top: 0;
    }
    :deep(.el-dialog__header) {
        padding-bottom: 10px;
        display: flex;
        align-items: center;
        .el-icon {
            margin-right: 6px;
        }
        .el-dialog__title {
            font-size: 16px;
        }
    }
}
</style>
