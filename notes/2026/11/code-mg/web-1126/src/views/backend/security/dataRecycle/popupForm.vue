<template>
    <el-dialog title="审批" :width="'60%'" v-model="dialogVisible" @close="handleClose">
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="120px">
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务信息</span>
            </div>
            <div class="form-grid">
                <el-form-item label="任务名称" prop="taskName">
                    <el-input disabled v-model="ruleForm.taskName" type="text" autocomplete="off" />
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
                <span>任务审批</span>
            </div>

            <el-form-item label="审批状态" prop="approveStatus">
                <el-radio-group v-model="ruleForm.approveStatus">
                    <el-radio value="1" size="large">通过</el-radio>
                    <el-radio value="0" size="large" >不通过</el-radio>
                </el-radio-group>
            </el-form-item>
            <el-form-item label="审批意见" prop="approveContent">
                <el-input v-model="ruleForm.approveContent" type="textarea" :rows="3" autocomplete="off" />
            </el-form-item>

            <el-form-item class="form-footer">
                <div class="action-footer">
                     <el-button  type="primary"  @click="readTaskDaily()">查看工作进度</el-button>
                     <el-button  type="primary"  @click="readTaskDaily()">查看工作汇报记录</el-button>
                    <el-button @click="resetForm(ruleFormRef)">取消</el-button>
                    <el-button type="primary" @click="submitForm(ruleFormRef)">提交</el-button>
                </div>
            </el-form-item>
        </el-form>

     
    </el-dialog>

       <dialogTimelIne ref="dialogTimelIneRef" 
        :detailData="detailData" 
         :necessaryData="necessaryData" 
          :linefilePath="linefilePath" />

        <!--工作汇报详情  多条数据版-->
       
         <TaskReportDialog ref="reportDialog"   v-model:visible="thisReportVisible"/>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import { getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'
import { Connection, Plus } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import dialogTimelIne from '/@/components/dialogTimelIne/TaskDaily.vue'
import TaskReportDialog  from '/@/components/dialogTimelIne/index.vue'
import {  getProjectDailyDetail,getProjectTasksAsync } from '/@/api/backend/taskManage/list'
// const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + '/api/Files/Upload'

// console.log(uploadUrl)
const dialogTimelIneRef = ref(null)
const props = defineProps({
    visible: Boolean,
    formData: {
        type: Object,
        default: () => ({}),
    },
})

const emit = defineEmits(['update:visible', 'submit'])



const ruleFormRef = ref(null)
const dialogVisible = computed(() => props.visible)

const reportDialog = ref()  
const thisReportVisible = ref(false)

const ruleForm = ref({
    approveStatus: -1,// ''
    approveContent:'',
    startTime: '',
    filePath: '',
    id: '',
    remark: '',
    parentId: '0',
    endTime: '',
    // color: '',
    createUser: '',
    taskContent: '',
    projectName: '',
    taskName: '',
    progress: 0,
    ownerList: '',
    sort: 0,
    taskLevel: 0,
    taskStatus: '',
    taskLabel: '',
    createTime: '',
    planEndTime: '',
    projectId: '',
    planStartTime: '',
    // ganttType: '',
    projectInfo: '',
})

const rules = {
    approveStatus: [{ required: true, message: '请选择审批状态', trigger: 'blur' }],
}

watch(
    () => props.formData,
    (newVal) => {
        ruleForm.value = { ...newVal }

        console.log(ruleForm.value.id,"任务ID？")
    },
    { deep: true }
)

const handleClose = () => {
    emit('update:visible', false)
}

// 接收父组件传递的唯一标识（用于隔离实例，可选)
// const dialogTimelIneRef = ref(null)/
// const currentPage = ref(1)
// const pageSize = ref(10)
const detailData = ref('')

const readTaskDaily = async () => {
   

thisReportVisible.value =  true
    console.log(ruleForm.value.id," This is the task ID")
    //   dialogTimelIneRef.value.showDialog()
    // const params = {
    //     page: currentPage.value,
    //     limit: pageSize.value,
    //     TaskId: ruleForm.value.id,
    // }

    // const tResult = await getTaskSubmitLo(params)
    // // console.log(tResult , "Test")
    // if(tResult.code === 200)  ElMessage.success("查看成功")
    // detailData.value = tResult.data

   initDataTest()
}

const initDataTest =  () => { // 查这个人所有的 不帅选时间

    const params = {
        ProjectId: ruleForm.value.projectId,
        TaskId: ruleForm.value.id,
        // departmentType : 1,
        // StartTime: date,
        // EndTime: date+" 23:59:59",
        page: 1,
        limit: 199,//pageSize.value,
        // key: searchQuery.value,
    }


     let returnData = []
    // console.log(params,"请求详细信息参数")
    // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理
     getProjectDailyDetail(params).then(res =>{

          viewReports(res.data)
     }).catch(err =>{

        console.log("获取数据失败" ,err)
     })
    
    return returnData
}

function viewReports(data) {

    reportDialog.value.openDialog(data)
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
