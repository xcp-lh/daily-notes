<template>
    <el-dialog title="工作汇报" :width="'80%'" v-model="dialogVisible" @close="handleClose">
        <!-- label-width="120px" 120px 对某些表单字段标签名 太短了，设置自动会对界面更友好 -->
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="auto">
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务信息</span>
            </div>
            <div class="form-grid">
                <el-form-item label="任务名称" prop="taskName">
                    <el-input disabled v-model="ruleForm.taskName" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目负责人" prop="ownerList">
                    <el-input disabled v-model="ruleForm.ownerNames" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目状态" prop="taskStatus">
                    <el-select disabled v-model="ruleForm.taskStatus" placeholder="请选择任务状态">
                        <el-option label="未开始" value="未开始"></el-option>
                        <el-option label="进行中" value="进行中"></el-option>
                        <el-option label="已完成" value="已完成"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="排序" prop="sort">
                    <el-input disabled v-model="ruleForm.sort" type="number" autocomplete="off" />
                </el-form-item>
                <el-form-item label="计划开始时间" prop="planStartTime">
                    <el-date-picker disabled v-model="ruleForm.planStartTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="计划结束时间" prop="planEndTime">
                    <el-date-picker disabled v-model="ruleForm.planEndTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
            </div>
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>A任务汇报</span>
            </div>

            <el-form-item label="AAA当前任务进度" prop="progress">
                <el-input
                    style="width: 230px"
                    v-model="ruleForm.progress"
                    type="number"
                    :max="100"
                    :min="0"
                    :rows="3"
                    autocomplete="off"
                    @input="handleInput"
                >
                    <template #append>%</template>
                </el-input>
                <el-button type="primary" @click="ruleForm.progress = 100">已完成</el-button>

                <el-form-item label="今日工时" prop="workingHoursOfToday">
                 
                 <el-input-number
                    v-model="ruleForm.workingHoursOfToday"
                    :min="0"
                    style="width: 230px"
                    />

            </el-form-item>
            </el-form-item>

            <el-form-item label="当日工作内容小结" prop="todaySummary">
                <el-input v-model="ruleForm.todaySummary" type="textarea" />
            </el-form-item>
           <!-- 附件, 工作内容附件-->
            <el-form-item label="工作内容附件" prop="filePath">
                <el-upload
                    class="upload-demo"
                    :headers="tokenHeader"
                    :on-change="handleChange"
                    :action="uploadUrl"
                    multiple
                    name="files"
                    :limit="3"
                    :on-exceed="handleExceed"
                >
                    <el-button size="small" type="primary"> 上传附件 </el-button>
                </el-upload>
            </el-form-item>

 
            <el-form-item label="制品流动状态" prop="productFlowState">
                <el-input v-model="ruleForm.productFlowState" type="textarea" />
            </el-form-item>

      
                <el-form-item label="需解决问题和计划" prop="problemsAndPlansToBeMade">
                <ProblemPlanTable
                    v-model="ruleForm.problemsAndPlansToBeMade"
                    :upload-url="uploadUrl"
                    :token-header="tokenHeader"
                />
                </el-form-item>

   
        </el-form>
    </el-dialog>
</template>

<script setup>
import { ref, computed, watch,onMounted } from 'vue'

import { Connection, Plus } from '@element-plus/icons-vue'

import ProblemPlanTable from '/@/views/backend/auth/adminLog/components/ProblemPlanTable.vue'
// import ProblemPlanTable from "./components/ProblemPlanTable.vue";
import { ElMessage, ElMessageBox } from 'element-plus'

const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + 'api/Files/Upload'
// const tokenHeader = { 'X-Token': window.localStorage.getItem('token') }
const tokenHeader = { 'Authorization': window.localStorage.getItem('token') } //0813 修改
const props = defineProps({
    visible: Boolean,
    formData: { // 这里直接把列表的数据通过props传入过来了
        type: Object,
        default: () => ({}),
    },
    testWorkReportArray: { 
        type: Object,
        default: () => ([]),
    },
})



const emit = defineEmits(['update:visible', 'submit'])  // 关闭页面触发？

const ruleFormRef = ref(null)

const ruleFormListRef = ref([])

const dialogVisible = computed(() => props.visible)

const ruleForm = ref({
    startTime: '',
    filePath: '',
    remark: '',
    parentId: '0',
    endTime: '',
    color: '',
    createUser: '',
    taskContent: '',
    projectName: '',
    taskName: '测试任务',
    progress: 0,
    ownerList: '',
    sort: 0,
    workingHoursOfToday: 0, //今日工时
    productFlowState: '',//制品流动状态
      problemsAndPlansToBeMade: [
    { content: "", files: [], fileList: [] }
  ],
    todaySummary: '',//当日工作内容小结
    taskLevel: 0,
    taskStatus: '',
    taskLabel: '',
    createTime: '',
    planEndTime: '',
    projectId: props.formData.projectId,
    planStartTime: '',
    ganttType: '',
    projectInfo: '',
})

const rules = {
    progress: [{ required: true, message: '请输入当前任务进度', trigger: 'blur' }],
    productFlowState: [{ required: true, message: '请输入制品流动状态', trigger: 'blur' }],
        todaySummary: [{ required: true, message: '请输入当日工作内容小结', trigger: 'blur' }],
 workingHoursOfToday: [{ required: true, message: '请输入今日工时', trigger: 'blur' }],
//  filePath: [{ required: true, message: '请上传工作内容附件', trigger: 'blur' }],
//   problemsAndPlansToBeMade: [{ required: true, message: '请输入需解决问题和计划', trigger: 'blur' }],
    // ... 其他验证规则
}

watch(
    () => props.formData,
    (newVal) => {
        ruleForm.value = { ...newVal }
    },
    { deep: true }
)

onMounted(()=>{


    console.log(props.formData.projectId,"工作汇报提交页面项目ID")
})

const handleInput = (val) => {
    // 过滤非数字字符
    let num = val.replace(/[^\d]/g, '')

    // 限制范围
    if (num !== '') {
        num = Math.min(100, Math.max(0, parseInt(num)))
    }

    ruleForm.value.progress = num === '' ? '' : num
}

const handleClose = () => {
    emit('update:visible', false)
}

// const resetForm = () => {
//     emit('update:visible', false)
// }

// const submitForm = async () => {
   
//     console.log(props.formData.projectId,"项目ID")
//     await ruleFormRef.value.validate()

//     // console.log(ruleForm.value.problemsAndPlansToBeMade[0].content)
//     if(ruleForm.value.problemsAndPlansToBeMade[0].content ===""){
//             ElMessage.error('请输入需解决问题和计划')
//         return ;
//     }

//     emit('submit', ruleForm.value)
// }

const handleExceed = (files, fileList) => {
    ElMessage({
        message: `当前限制选择 3 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`,
        type: 'warning',
    })
}

const handleChange = (file, fileList) => {
    try {
        ruleForm.value.filePath = fileList
            .filter((u) => u.status === 'success')
            .map((u) => u.response.result[0])
            .map((u) => {
                return {
                    fileName: u.fileName,
                    filePath: u.filePath,
                }
            })
    } catch (err) {
        ElMessage.error('上传失败')
    }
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
