<template>
    <el-dialog title="划分阶段" :width="'60%'" v-model="dialogVisible" @close="handleClose">
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="120px">
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务信息</span>
            </div>
            <div class="form-grid">
                <el-form-item label="任务名称" prop="taskName">
                    <el-input v-model="ruleForm.taskName" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目负责人" prop="ownerNames">
                    <el-input v-model="ruleForm.ownerNames" readonly @click="handleOwner" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目进度" prop="progress">
                    <el-input v-model="ruleForm.progress" type="number" autocomplete="off" :max="100" :min="0">
                        <template #append>%</template>
                    </el-input>
                </el-form-item>
                <el-form-item label="项目状态" prop="taskStatus">
                    <el-select v-model="ruleForm.taskStatus" placeholder="请选择任务状态">
                        <el-option label="未开始" value="未开始"></el-option>
                        <el-option label="进行中" value="进行中"></el-option>
                        <el-option label="已完成" value="已完成"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="排序" prop="sort">
                    <el-input v-model="ruleForm.sort" type="number" autocomplete="off" />
                </el-form-item>
                <!-- <el-form-item label="任务开始时间" prop="startTime">
                    <el-date-picker v-model="ruleForm.startTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="任务结束时间" prop="endTime">
                    <el-date-picker v-model="ruleForm.endTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item> -->
                <el-form-item label="计划开始时间" prop="planStartTime">
                    <el-date-picker v-model="ruleForm.planStartTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="计划结束时间" prop="planEndTime">
                    <el-date-picker v-model="ruleForm.planEndTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
            </div>
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务内容</span>
            </div>
            <el-form-item label="项目内容" prop="taskContent" class="full-width">
                <el-input v-model="ruleForm.taskContent" type="textarea" :rows="3" autocomplete="off" />
            </el-form-item>

            <el-form-item class="form-footer">
                <div class="action-footer">
                    <el-button @click="resetForm(ruleFormRef)">取消</el-button>
                    <el-button type="primary" @click="submitForm(ruleFormRef)">提交</el-button>
                </div>
            </el-form-item>
        </el-form>
        <selectUser ref="selectUserRef" v-model:users="ruleForm.ownerList" v-model:names="ruleForm.ownerNames" />
    </el-dialog>
</template>

<script setup>
import { ref, computed, watch } from 'vue'

import selectUser from '/@/components/selectUser/users.vue'

import { Connection } from '@element-plus/icons-vue'

const props = defineProps({
    visible: Boolean,
    formData: {
        type: Object,
        default: () => ({}),
    },
})

const emit = defineEmits(['update:visible', 'submit'])

const selectUserRef = ref(null)
const ruleFormRef = ref(null)
const dialogVisible = computed(() => props.visible)

const ruleForm = ref({
    startTime: '',
    remark: '',
    parentId: '0',
    endTime: '',
    color: '',
    createUser: '',
    taskContent: '',
    projectName: '',
    taskName: '',
    progress: 0,
    ownerList: [],
    ownerNames: [],
    sort: 0,
    taskLevel: 0,
    taskStatus: '',
    taskLabel: '',
    createTime: '',
    planEndTime: '',
    projectId: '',
    planStartTime: '',
    ganttType: '',
    projectInfo: '',
})

const rules = {
    taskName: [{ required: true, message: '请输入任务名称', trigger: 'blur' }],
    ownerNames: [{ required: true, message: '请选择负责人', trigger: 'blur' }],
    planStartTime: [{ required: true, message: '请选择计划开始时间', trigger: 'blur' }],
    sort: [{ required: true, message: '请输入排序', trigger: 'blur' }],

    // ... 其他验证规则
}

watch(
    () => props.formData,
    (newVal) => {
        ruleForm.value = { ...newVal }
    },
    { deep: true }
)

const handleOwner = () => {
    selectUserRef.value.showUserDialog()
}

const handleClose = () => {
    emit('update:visible', false)
}

const resetForm = () => {
    emit('update:visible', false)
}

const submitForm = async () => {
    await ruleFormRef.value.validate()
    emit('submit', ruleForm.value)
}
</script>
<style scoped lang="scss">
.form-grid-title {
    font-size: 14px;
    font-weight: bold;
    margin-bottom: 10px;
    display: flex;
    align-items: center;
    span {
        margin-left: 6px;
    }
}
.task-form {
    padding: 20px;

    .form-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
        gap: 20px;
    }

    .full-width {
        grid-column: 1 / -1;
    }

    .form-footer {
        margin-top: 24px;
    }
}

.action-footer {
    width: 100%;
    display: flex;
    justify-content: flex-end;
    gap: 12px;
}

:deep(.el-form-item__content) {
    width: 100%;
}

:deep(.el-input, .el-date-picker) {
    width: 100%;
}
</style>
