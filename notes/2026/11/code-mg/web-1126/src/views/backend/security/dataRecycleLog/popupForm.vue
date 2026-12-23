<!--编辑项目和项目分解 共用同一个页面-->
<template>
    <el-dialog :title="ruleForm.type === 'edit' ? '编辑项目' : '项目分解'" :width="'60%'" v-model="dialogVisible" @close="handleClose">
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="120px">
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务信息</span>
            </div>
            <div class="form-grid">
                <el-form-item label="任务名称" prop="taskName">
                    <el-input v-model="ruleForm.taskName" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目负责人" prop="ownerList">
                    <el-input v-model="ruleForm.ownerNames" readonly @click="handleOwner" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目进度" prop="progress">
                    <el-input v-model="ruleForm.progress" type="number" autocomplete="off" :max="100" :min="0">
                        <template #append>%</template>
                    </el-input>
                </el-form-item>

                <!-- v-if="ruleForm.taskLevel > 1" -->
                <!-- <el-form-item  label="GanttType" prop="ganttType">
                    <el-select v-model="ruleForm.ganttType" placeholder="请选择GanttType">
                           <el-option label="项目" value="Project"></el-option>
                        <el-option label="任务" value="Task"></el-option>
                        <el-option label="阶段" value="Stage"></el-option>
                     
                    </el-select>
                </el-form-item> -->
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
            
                <el-form-item label="计划开始时间" prop="planStartTime">
                    <el-date-picker v-model="ruleForm.planStartTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="计划结束时间" prop="planEndTime">
                    <el-date-picker v-model="ruleForm.planEndTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>

                <el-form-item label="协助人" prop="assistantList">
                    <el-input v-model="ruleForm.assistantNames" readonly @click="handleAssistant" type="text" autocomplete="off" />
                </el-form-item>
            </div>
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务内容</span>
            </div>
            <el-form-item label="附件" prop="filePath">
                <el-upload
                    v-model:file-list="ruleForm.filePath"
                    class="upload-demo"
                    :headers="tokenHeader"
                    :on-change="handleChange"
                    :action="uploadUrl"
                    multiple
                    name="files"
                    :limit="5"
                    :on-exceed="handleExceed"
                >
                    <el-button size="small" type="primary"> 上传附件 </el-button>
                </el-upload>
            </el-form-item>
            <el-form-item label="项目内容" prop="taskContent" class="full-width">
                <el-input v-model="ruleForm.taskContent" type="textarea" :rows="3" autocomplete="off" />
            </el-form-item>


            <el-form-item label="完成标准" prop="completionStandard" class="full-width">
                <el-input v-model="ruleForm.completionStandard" type="textarea" :rows="3" autocomplete="off" />
            </el-form-item>

            <el-form-item class="form-footer">
                <div class="action-footer">
                    <el-button @click="resetForm(ruleFormRef)">取消</el-button>
                    <el-button type="primary" @click="submitForm(ruleFormRef)">提交</el-button>
                </div>
            </el-form-item>
        </el-form>
        <selectUser ref="selectUserRef" v-model:users="ruleForm.ownerList" v-model:names="ruleForm.ownerNames" />

        <selectUser ref="selectAssistantUserRef" v-model:users="ruleForm.assistantList" v-model:names="ruleForm.assistantNames" />
    </el-dialog>
</template>

<script setup>
import { ref, computed, watch } from 'vue'

import { Connection } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import selectUser from '/@/components/selectUser/users.vue'

const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + 'api/Files/Upload'
// const tokenHeader = { 'X-Token': window.localStorage.getItem('token') }
const tokenHeader = { 'Authorization': window.localStorage.getItem('token') } //0813 修改

const props = defineProps({
    visible: Boolean,
    formData: {
        type: Object,
        default: () => ({}),
    },
})

const emit = defineEmits(['update:visible', 'submit'])

const selectUserRef = ref(null)
const selectAssistantUserRef = ref(null)
const ruleFormRef = ref(null)
const dialogVisible = computed(() => props.visible)

const ruleForm = ref({
    startTime: '',
    filePath: [],
    remark: '',
    parentId: '0',
    endTime: '',
    color: '',
    createUser: '',
    taskContent: '',
    completionStandard: '',// 完成标准
    projectName: '',
    taskName: '',
    progress: 0,
    ownerList: [],
    ownerNames: [],
    assistantList: [], // 协助人
    assistantNames: [],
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
    // newplanStartTime: '', //新 计划开始时间
    // newplanEndTime: '',
})

const rules = {
    taskName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
    ownerList: [{ required: true, message: '请选择项目负责人', trigger: 'blur' }],
    planStartTime: [{ required: true, message: '请输入计划开始时间', trigger: 'blur' }],
    planEndTime: [{ required: true, message: '请输入计划结束时间', trigger: 'blur' }],
    // ... 其他验证规则
}

const handleExceed = (files, fileList) => {
    ElMessage({
        message: `当前限制选择 5 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`,
        type: 'warning',
    })
}

watch(
    () => props.formData,
    (newVal) => {
        ruleForm.value = { ...newVal }
    },
    { deep: true }
)

const handleChange = (file, fileList) => {
    try {
        ruleForm.value.filePath = fileList
            .filter((u) => u.status === 'success')
            .map((u) => u.response.result[0])
            .map((u) => {
                return {
                    name: u.fileName,
                    url: u.filePath,
                }
            })
    } catch (err) {
        ElMessage.error('上传失败')
    }
}

const handleOwner = () => {
    selectUserRef.value.showUserDialog()
}

const handleAssistant = () => {
    selectAssistantUserRef.value.showUserDialog()
}

const handleClose = () => {
    emit('update:visible', false)
}

const resetForm = () => {
    emit('update:visible', false)
}

const submitForm = async () => {


    // console.log(ruleFormRef.value,"submitForm的数据结构是什么样子的")
    
      // 二次确认
    await ElMessageBox.confirm(
      `确认操作吗`, //【${row.team_name}】
      '提交确认',
      { confirmButtonText: '确认', cancelButtonText: '取消', type: 'warning' }
    )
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
