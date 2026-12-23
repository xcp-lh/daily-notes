<template>
    <el-dialog 
        :title="dialogTitle" 
        :width="dialogWidth" 
        v-model="dialogVisible" 
        @close="handleClose"
        :close-on-click-modal="false"
    >   
        <!-- 原有表单结构不变，仅把硬编码的文案/配置换成Props变量 -->
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="auto">
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>{{ taskInfoTitle }}</span>
            </div>
            <!-- 原有表单内容完全复用 -->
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
                <!--      :disabled-date="disabledDateHandler"  漏了这里，这就是没共用组件的坏处-->
                <!-- <el-form-item label="创建时间" prop="createTime">
                    <el-date-picker 
                     v-model="ruleForm.createTime"
                      type="date"
                       placeholder="选择时间" 
                       value-format="YYYY-MM-DD"
                  
                       @change="handleCreateDateChange"
                       :size="size" />
                </el-form-item> -->
            </div>
            
              <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务汇报</span>
            </div>
            <el-form-item label="当前任务进度" prop="progress">
                    <el-input
                    style="width: 230px"
                    v-model="ruleForm.progress"
                    type="number"
                    :max="99"
                    :min="0"
                    :rows="3"
                    autocomplete="off"
                    @input="handleInput"
                >
                    <template #append>%</template>
                </el-input>
                <el-button type="primary" @click="handleComplete(   ruleForm.progress = 99)">已完成</el-button>

            <el-form-item label="今日工时" prop="workingHoursOfToday">
                 <el-input-number
                    v-model="ruleForm.workingHoursOfToday"
                    :min="0"
                    style="width: 230px"
                    />

            </el-form-item>
                     <!--  8  减去  今天已经填报的工时。 -->
            <el-form-item label="今日剩余填报工时"  style="font-weight: bolder;">
                 <el-input v-model="restOfToday"
                    :min="0"
                    :disabled="true"
                    />

            </el-form-item>
            </el-form-item>

            <el-form-item label="当日工作内容小结" prop="todaySummary">
                <el-input v-model="ruleForm.todaySummary" type="textarea"   @change="getRestWorkHours"  />
            </el-form-item>
            <el-form-item label="工作内容附件" prop="filePath">
                <el-upload
                    class="upload-demo"
                    :headers="tokenHeader"
                    :on-change="(file,fileList) => handleChange(file, fileList,'0')"
                    :action="uploadUrl"
                    :before-upload="beforeUpload"
                    multiple
                    name="files"
                    :limit="9"
                    :on-exceed="handleExceed"
                >
                    <!-- 重构上传区域布局：上传按钮 + 功能按钮组 -->
                    <div class="upload-btn-group">
                    <el-button size="small" type="primary"> 上传附件 </el-button>
                    
                    
                    </div>
                </el-upload>
            </el-form-item>

            <el-form-item label="其他部门报告" prop="otherDeptReportFile">
                <el-upload
                    class="upload-demo"
                    :headers="tokenHeader"
                    :on-change="(file,fileList) => handleChange(file, fileList,'1')"
                    :action="uploadUrl"
                  :before-upload="beforeUpload"
                    multiple
                    name="files"
                    :limit="9"
                    :on-exceed="handleExceed"
                >
                    <div class="upload-btn-group">
                    <el-button size="small" type="primary"> 其他部门报告 </el-button>
                    
                    
                    </div>
                </el-upload>
            </el-form-item>

            
            <el-form-item label="研发部门报告" prop="reDeptReportFile">
                <el-upload
                    class="upload-demo"
                    :headers="tokenHeader"
                    :on-change="(file,fileList) => handleChange(file, fileList,'2')"
                    :action="uploadUrl"
                    :before-upload="beforeUpload"
                    multiple
                    name="files"
                    :limit="9"
                    :on-exceed="handleExceed"
                >
                    <div class="upload-btn-group">
                    <el-button size="small" type="primary"> 研发部门报告 </el-button>
                    
                    
                    </div>
                </el-upload>
            </el-form-item>

            <el-form-item label="个人撰写报告" prop="personReportFile">
                <el-upload
                    class="upload-demo"
                    :headers="tokenHeader"
                      :on-change="(file,fileList) => handleChange(file, fileList,'3')"
                    :action="uploadUrl"
                     :before-upload="beforeUpload"
                    multiple
                    name="files"
                    :limit="9"
                    :on-exceed="handleExceed"
                >
                    <div class="upload-btn-group">
                    <el-button size="small" type="primary"> 个人撰写报告 </el-button>
                    
                    
                    </div>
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

            <el-form-item label="Mes Infomation " prop="mesInfomationList">
                <MesBASELOTNO v-loading="loading"
                    v-model="ruleForm.mesInfomationList"

                />
                </el-form-item>

            <el-form-item class="form-footer">
                <div class="action-footer">
                    <el-button @click="resetForm()">取消</el-button>
                    <el-button type="primary" @click="submitForm()">提交</el-button>
                </div>
            </el-form-item>
        </el-form>
    </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { Connection } from '@element-plus/icons-vue'
import {  getProjectDailyDetail,getRemainingHours} from '/@/api/backend/taskManage/list'
import ProblemPlanTable from '/@/views/backend/auth/adminLog/components/ProblemPlanTable.vue'

import MesBASELOTNO from "/@/views/backend/auth/adminLog/components/MesBASELOTNO.vue";
import { ElMessage, ElMessageBox } from 'element-plus'
// import Cookies from 'js-cookie'
import type { FormInstance, FormRules } from 'element-plus'

// ===================== 核心改造1：明确Props（所有外部依赖配置化） =====================
interface FormData {
    mesInfomationList: any[]
    taskName: string
    productNos: string
    ownerNames: string
    chipMakingNames: string
    taskStatus: string
    sort: number
    progress: number
    planStartTime: string
    planEndTime: string
    createTime: string
    projectId: string
    id: string
    parentId: string
    taskLevel: number
}

interface Props {
    // 弹窗基础配置
    visible: boolean
    dialogTitle?: string // 弹窗标题（默认“工作汇报”）
    dialogWidth?: string // 弹窗宽度（默认80%）
    // 业务数据
    formData: FormData
    // 接口/地址配置（解耦硬编码依赖）
    uploadUrl: string // 上传地址（父组件传入，不再硬编码环境变量）
    tokenHeader: Record<string, string> // 请求头（父组件传入）
    oaBaseUrl: string // OA跳转基础地址（父组件传入）
    // 接口方法（解耦内部导入，父组件传入，适配不同场景）
    getMesBaseLotNoList: (params: any) => Promise<any>
    loginToOA: (params: any) => Promise<any>
    // 文案配置（可选，适配不同场景的文案）
    taskInfoTitle?: string // 任务信息标题（默认“任务信息”）
    reportTitle?: string // 任务汇报标题（默认“任务汇报”）
    // 校验规则扩展（可选，允许父组件覆盖部分校验）
    customRules?: Partial<FormRules>
}

// 定义Props并设置默认值
const props = withDefaults(defineProps<Props>(), {
    dialogTitle: '工作汇报',
    dialogWidth: '80%',
    taskInfoTitle: '任务信息',
    reportTitle: '任务汇报',
    customRules: () => ({})
})

const restOfToday = ref(8)
// ===================== 核心改造2：明确Emits（所有外部行为暴露） =====================
const emit = defineEmits<{
    'update:visible': [value: boolean]
    'submit': [formData: typeof ruleForm.value]
    'update:mesInfomationList': [list: any[]]
    'error': [msg: string, err: any] // 新增错误事件，方便父组件捕获
}>()

// ===================== 原有逻辑复用（仅解耦硬编码依赖） =====================
const ruleFormRef = ref<FormInstance>()
const loading = ref(false)
const uploadData = ref({
    isChunk: false,
    fileId: '',
    chunkIndex: 0,
    totalChunks: 0
})

// 弹窗显隐（computed响应Props）
const dialogVisible = computed(() => props.visible)

// 引入用户信息（如果不同场景用户信息来源不同，也可抽成Props）
import { useAdminInfo } from '/@/stores/adminInfo' 
import { before } from 'xe-utils';
import { fa } from 'element-plus/es/locale/index.mjs';
const userInfo = useAdminInfo()

// 表单初始化
const ruleForm = ref({
    ...props.formData,
    workingHoursOfToday: 0,
    productFlowState: '',
    filePath: '',
    otherDeptReportFile: '',
    personReportFile: '',
    reDeptReportFile: '',
    problemsAndPlansToBeMade: [{ content: "", files: [], fileList: [] }],
    mesInfomationList: [],
    todaySummary: '',
});

// 合并默认校验规则和自定义规则
const baseRules = {
    progress: [{ required: true, message: '请输入当前任务进度', trigger: 'blur' }],
    productFlowState: [{ required: true, message: '请输入制品流动状态', trigger: 'blur' }],
    todaySummary: [{ required: true, message: '请输入当日工作内容小结', trigger: 'blur' }],
    workingHoursOfToday: [{ required: true, message: '请输入今日工时', trigger: 'blur' }],
    filePath: [{ required: false, message: '请上传工作内容附件', trigger: 'blur' }],
    otherDeptReportFile: [{ required: false, message: '请上传', trigger: 'blur' }],
    reDeptReportFile: [{ required: false, message: '请上传', trigger: 'blur' }],
    personReportFile: [{ required: false, message: '请上传', trigger: 'blur' }],
    problemsAndPlansToBeMade: [{ required: false, message: '请输入需解决问题和计划', trigger: 'blur' }],
}
const rules = computed(() => ({ ...baseRules, ...props.customRules }))


const handleComplete = () =>{
    // ruleForm.progress = 99
    ElMessage.info("最高设置为99%,提交之后审批通过后自动设置100%")
}

// 监听弹窗显隐，重置表单
watch(
    () => props.visible,
    (isVisible) => {
        if (isVisible) {
            ruleForm.value = {
                ...props.formData,
                todaySummary: '',
                workingHoursOfToday: 0,
                filePath: '',
                otherDeptReportFile: '',
                reDeptReportFile: '',
                personReportFile: '',
                productFlowState: '',
                problemsAndPlansToBeMade: [{ content: "", files: [], fileList: [] }],
            }
        }
    },
    { immediate: true }
)

// 监听formData变化，同步基础字段
watch(
    () => props.formData,
    (newVal, oldVal) => {
        const fieldToSync = ['taskName', 'ownerNames', 'taskStatus', 'sort', 'planStartTime', 'planEndTime', 'progress',
            'id', 'parentId', 'projectId', 'taskLevel', 'productNos'];
        fieldToSync.forEach(field => {
            if (newVal.hasOwnProperty(field) && newVal[field] !== oldVal?.[field]) {
                ruleForm.value[field] = newVal[field]
            }
        });
    },
    { deep: true }
)

// 监听MES数据变化
watch(
    () => props.formData.mesInfomationList,
    (newTableData) => {
        ruleForm.value.mesInfomationList = Array.isArray(newTableData) ? [...newTableData] : [];
    },
    { deep: true }
)


const getRestWorkHours = async () =>{


    // const itemDa = getCurrentDate()
    // const params = {
    //     ProjectId:  '', 
    //     StartTime:  itemDa, //2025-0202
    //     EndTime:  itemDa+" 23:59:59",
    //     page: 1,
    //     limit: 30,
    //     JobNo :userInfo.id,//用户ID
    //     key: '',
    // }


//   const resData = await getProjectDailyDetail(params)
   
        const resData = await getRemainingHours({})  //通过这个接口拿到用户当天的工时数！！

        if(resData.code === 200){
  
                 restOfToday.value =  resData.data
                ElMessage.success("操作成功")
        }
        else{
            // ElMessage.success
            restOfToday.value =  8
        }
       
}

function sumHours(arr:any){
    return arr.reduce((total , item) =>{
        const hours = Number(item.workingHoursOfToday) || 0 ;
        return total + hours;
    },0)
}

function getCurrentDate(){
    const now = new Date()

    const year = now.getFullYear()

    const month = String(now.getMonth()+1).padStart(2,'0')

    const day = String(now.getDate()).padStart(2,'0')

    return `${year}-${month}-${day}`
}
// MES数据更新方法（接口改为Props传入）
const handleCreateDateChange = async (date) => {
    if (!date) return;
    loading.value = true;
    try {
        const params = {
            projectId: props.formData.projectId,
            IsDetailDate: date,
            productNos: props.formData.productNos
        }
        const strData = await props.getMesBaseLotNoList(params)
        ruleForm.value.mesInfomationList = strData.data || [];
        emit('update:mesInfomationList', ruleForm.value.mesInfomationList)
        ElMessage.success(date + "==MES数据更新成功")
    } catch (err) {
        emit('error', 'MES数据获取失败', err)
        ElMessage.error('MES数据获取失败：' + err.message)
    } finally {
        loading.value = false
    }
}

/**
 * 格式化日期为 YYYY-MM-DD 字符串（去除时分秒干扰）
 * @param {Date} date 待格式化的日期对象
 * @returns {string} 格式化后的日期字符串
 */
const formatDate = (date) => {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
};


/**
 * 获取当天的前一天日期（YYYY-MM-DD）
 * @returns {string} 前一天的日期字符串
 */
const getYesterday = () => {
  const yesterday = new Date();
  yesterday.setDate(yesterday.getDate() - 1);
  return formatDate(yesterday);
};


/**
 * el-date-picker 的禁用日期判断方法
 * @param {Date} date 待判断的日期对象
 * @returns {boolean} true=禁用，false=可选
 */
const disabledDateHandler = (date) => {
  // 1. 基础日期处理：获取当天、待判断日期、前一天的格式化字符串
  const today = new Date();
  const todayStr = formatDate(today); // 当天日期（YYYY-MM-DD）


  const yesterdayStr = getYesterday(); // 前一天日期（YYYY-MM-DD）
  const currentDateStr = formatDate(date); // 待判断的日期（YYYY-MM-DD）

  // 2. 获取当天是周几（0=周日，1=周一，2=周二，3=周三，4=周四，5=周五，6=周六）
  const todayWeek = today.getDay();

  /***模拟测试 */
//   let thisUnitTest = todayWeek
//   if(todayWeek === 5) {
//   console.log(todayWeek ,"今天周五")
//    thisUnitTest = today.getDay()  +1
//      console.log(todayWeek ,"默认加以 ，测试周六")
//   }

  // 3. 核心判断逻辑
  if ([0, 1, 6].includes(todayWeek)) {
    // 情况1：当天是周日(0)、周一(1)、周六(6) → 仅允许选前一天和当天
    console.log(yesterdayStr,"符合情况1 == 6,7 ，1，前一天日期")
    console.log(todayStr ,"当天日期")
    // if(todayStr === "2026-01-24")    return !['2026-01-23', todayStr].includes(currentDateStr)
    
    return ![yesterdayStr, todayStr].includes(currentDateStr)
  } else {
    // 情况2：当天是周二(2)到周五(5) → 仅允许选当天
    console.log("情况2：当天是周二(2)到周五(5) → 仅允许选当天")
    return currentDateStr !== todayStr;
  }
};

// 进度输入过滤
const handleInput = (val) => {
    let num = val.replace(/[^\d]/g, '')
    if (num !== '') {
        num = Math.min(99, Math.max(0, parseInt(num)))
    }
    ruleForm.value.progress = num === '' ? '' : num

    
    if(ruleForm.value.progress ==99){
           ElMessage.info("最高设置为99%,提交之后审批通过后自动设置100%")
    }
}

// 关闭弹窗
const handleClose = () => {
    emit('update:visible', false)
}

// 重置表单
const resetForm = () => {
    emit('update:visible', false)
}

const beforeUpload = (file) =>{
    const fileName = file.name;
    const extension = fileName.substring(fileName.lastIndexOf(',')+1).toLowerCase();
    // console.log(fileName,"有心如吗")
    const forbiddenTypes = ['.doc','.ppt','.xls'];
        // console.log(extension,"232有心如吗")
//  return false 

    if(forbiddenTypes.some(ext => fileName.endsWith(ext))){
        //    console.log(fileName,"22222")
        ElMessage.error('不支持上传旧格式Word , Excel ,PPT格式文件 ！请上传.docx,pptx,xlsx 新格式文件')
        return false // 返回false会停止上传
    }
    return true
}

// 提交表单
const submitForm = async () => {
    if (!ruleFormRef.value) return;
    try {
        await ruleFormRef.value.validate()
        emit('submit', ruleForm.value)
    } catch (err) {
        emit('error', '表单校验失败', err)
        ElMessage.error('请完善必填项后提交')
    }
}

// 文件超出限制
const handleExceed = (files, fileList) => {
    ElMessage({
        message: `当前限制选择 9 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`,
        type: 'warning',
    })
}

// 文件上传处理
const handleChange = (file, fileList, type) => {
    try {
        if (fileList === undefined) return
        const getFileData = (list) => list
            .filter((u) => u.status === 'success')
            .map((u) => u.response?.result?.[0])
            .filter(Boolean)
            .map((u) => ({ fileName: u.fileName, filePath: u.filePath }))

        switch (type) {
            case '0': ruleForm.value.filePath = getFileData(fileList); break;
            case '1': ruleForm.value.otherDeptReportFile = getFileData(fileList); break;
            case '2': ruleForm.value.reDeptReportFile = getFileData(fileList); break;
            case '3': ruleForm.value.personReportFile = getFileData(fileList); break;
        }
    } catch (err) {
        emit('error', '文件上传处理失败', err)
        ElMessage.error('文件上传失败，请重试')
    }
}



onMounted(async () => {
    // console.log(props.formData.projectId, "工作汇报提交页面项目ID")
    await getRestWorkHours()
})
</script>

<style scoped lang="scss">
// 原有样式完全复用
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
.upload-btn-group {
    display: flex;
    align-items: center;
    gap: 10px;
    flex-wrap: wrap;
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