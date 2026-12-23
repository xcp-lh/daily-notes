<script setup>
import { ref, computed } from 'vue'
import AttachmentList from '/@/components/AttachmentList/index.vue'
import viewAnyFile from '/@/components/viewAnyFile/index.vue'

const dialogVisible = ref(false)

const fileUrl = ref('')
const viewAnyFileRef = ref(null)

const baseURL = import.meta.env.VITE_BASE_API // api的base_url

const props = defineProps({
    detailData: {
        type: Array,
        default: () => {
            return []
        },
    },
})

const ruleForm = computed(() => {
    return {
        ...props.detailData,
        // ownerNames: props.detailData[0].ownerList.map(item => item.name).join(', '),
    }
})

const showDialog = () => {
    dialogVisible.value = true
}

const getPathSrc = (arr) => {
    if (arr) {
        const tt = JSON.parse(arr)
        return tt
    } else {
        return '-'
    }
}

// const formatUrl = (url) => {
//     if (!url) return ''
//     fileUrl.value = url.filePath || url.url
//     viewAnyFileRef.value.open()
// }

defineExpose({
    showDialog,
})
</script>

<template>
    <el-dialog v-model="dialogVisible" title="任务详情" width="700">
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="120px">
            <div class="form-grid">
                <el-form-item label="任务名称" prop="taskName">
                    <el-input v-model="ruleForm.taskName" type="text" autocomplete="off" readonly />
                </el-form-item>
                <el-form-item label="项目负责人" prop="ownerList">
                    <el-input v-model="ruleForm.ownerNames" readonly @click="handleOwner" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目进度" prop="progress">
                    <el-input v-model="ruleForm.progress" type="number" autocomplete="off" readonly :max="100" :min="0">
                        <template #append>%</template>
                    </el-input>
                </el-form-item>
                <el-form-item label="项目状态" prop="taskStatus">
                    <el-select v-model="ruleForm.taskStatus" placeholder="请选择任务状态" readonly>
                        <el-option label="未开始" value="未开始"></el-option>
                        <el-option label="进行中" value="进行中"></el-option>
                        <el-option label="已完成" value="已完成"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="排序" prop="sort">
                    <el-input v-model="ruleForm.sort" type="number" autocomplete="off" readonly />
                </el-form-item>
                <el-form-item label="开始时间" prop="createTime">
                    <el-date-picker v-model="ruleForm.createTime" type="date" readonly placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="结束时间" prop="endTime">
                    <el-date-picker v-model="ruleForm.endTime" type="date" readonly placeholder="选择时间" :size="size" />
                </el-form-item>
            </div>
            <el-form-item label="附件" prop="filePath">
                <template v-if="ruleForm.filePath">
                    <el-tag style="cursor: pointer" v-for="tt in JSON.parse(ruleForm.filePath)" :key="tt.filePath || tt.url" >
                        <!-- {{ tt.fileName || tt.name }} -->
                                   <AttachmentList   
                                            :file-names="tt.fileName"
                                            :file-paths="tt.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                        </el-tag
                    >
                </template>
                <template v-else>-</template>
            </el-form-item>
            <el-form-item label="项目内容" prop="taskContent" class="full-width">
                <el-input v-model="ruleForm.taskContent" type="textarea" readonly :rows="3" autocomplete="off" />
            </el-form-item>
        </el-form>
        <template #footer>
            <div class="dialog-footer">
                <el-button type="primary" @click="dialogVisible = false"> 确定 </el-button>
            </div>
        </template>

        <viewAnyFile :fileUrl="fileUrl" ref="viewAnyFileRef" />
    </el-dialog>
</template>
<style scoped>
/* 基础卡片样式 */
.task-card {
    --primary-color: #409eff;
    --text-secondary: #909399;
    --border-color: #ebeef5;
    --card-bg: #ffffff;

    margin-bottom: 16px;
    border-radius: 12px;
    border: 1px solid var(--border-color);
    background: var(--card-bg);
    transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}

.displa-fl {
    display: flex;
    align-items: center;
}

/* 鼠标悬停效果 */
.task-card:hover {
    box-shadow: 0 6px 16px -4px rgba(0, 0, 0, 0.08);
    transform: translateY(-2px);
}

/* 内容区域布局 */
.task-card :deep(.el-card__body) {
    display: grid;
    gap: 12px;
    padding: 20px;
}

/* 进度显示增强 */
.task-card span[data-progress] {
    display: inline-block;
    position: relative;
    font-size: 16px;
    font-weight: 600;
    color: var(--primary-color);
    padding-left: 24px;
}

.task-card span[data-progress]::before {
    content: '';
    position: absolute;
    left: 0;
    top: 50%;
    transform: translateY(-50%);
    width: 16px;
    height: 16px;
    background: currentColor;
    mask: url("data:image/svg+xml,%3Csvg viewBox='0 0 24 24' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M9 16.2L4.8 12l-1.4 1.4L9 19 21 7l-1.4-1.4L9 16.2z' fill='%23000'/%3E%3C/svg%3E");
}

/* 负责人样式 */
.task-card h4 {
    margin: 0;
    font-size: 14px;
    color: var(--text-secondary);
    display: flex;
    align-items: center;
    gap: 8px;
}

.task-card h4::before {
    content: '👤';
    font-size: 12px;
}

/* 汇报内容排版 */
.task-card p {
    margin: 0;
    line-height: 1.6;
    color: #606266;
    display: -webkit-box;
    -webkit-line-clamp: 3;
    -webkit-box-orient: vertical;
    overflow: hidden;
}

/* 附件标签美化 */
.task-card .el-tag {
    --tag-bg: #f0f7ff;

    margin: 4px 6px 4px 0;
    border-radius: 4px;
    background: var(--tag-bg);
    border-color: var(--primary-color);
    color: var(--primary-color);
    padding: 0 8px;
    transition: all 0.2s;
}

.task-card .el-tag:hover {
    background: var(--primary-color);
    color: white;
    cursor: pointer;
}

/* 响应式处理 */
@media (max-width: 768px) {
    .task-card {
        margin-bottom: 12px;
        border-radius: 8px;
    }

    .task-card :deep(.el-card__body) {
        gap: 8px;
        padding: 16px;
    }

    .task-card span[data-progress] {
        font-size: 14px;
        padding-left: 20px;
    }

    .task-card span[data-progress]::before {
        width: 14px;
        height: 14px;
    }
}
</style>
