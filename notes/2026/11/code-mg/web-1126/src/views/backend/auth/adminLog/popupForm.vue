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
                <!-- 说只有管理员能填写  v-if="targetArray.includes(userInfo.id)"-->
                 <!-- 2026年1月23日14:07:59 优先需求：放开限制到周两天以及周 均可填写前一天的工作汇报-->
                  <!-- 2026年3月2日11:18:39 暂时放开  :disabled-date="disabledDateHandler"-->
                <!-- <el-form-item label="创建时间"   prop="createTime">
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
                <el-input v-model="ruleForm.todaySummary" type="textarea"     @change="getRestWorkHours"  />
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
                    :limit="30"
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
                    :limit="30"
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
                    :limit="30"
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
                    :limit="30"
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
                    <el-button @click="resetForm(ruleFormRef)">取消</el-button>
                    <el-button type="primary" @click="submitForm(ruleFormRef)">提交</el-button>
                </div>
            </el-form-item>
        </el-form>
    </el-dialog>
</template>

<script setup>
import { ref, computed, watch,onMounted } from 'vue'

import { Connection, Plus } from '@element-plus/icons-vue'

import ProblemPlanTable from "./components/ProblemPlanTable.vue";
import MesBASELOTNO from "./components/MesBASELOTNO.vue";
import { ElMessage, ElMessageBox } from 'element-plus'
// import { isVisible } from 'element-plus/es/utils/index.mjs';
import {  getMesBaseLotNoList,loginToOA ,getProjectDailyDetail,getRemainingHours} from '/@/api/backend/taskManage/list'
import Cookies from 'js-cookie'
const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + 'api/Files/Upload'
// const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + 'api/Files/UploadBigTest' //大文件1G 测试、 调试
import { useAdminInfo } from '/@/stores/adminInfo' 


const userInfo = useAdminInfo()
const tokenHeader = { 'Authorization': window.localStorage.getItem('token') } //0813 修改

// 暂时写死OA的 角色 【管理员】
const targetArray = ref (['LY000006','LY000892','LY000004','BJ000001','LY000275','LY000965'])

const props = defineProps({
    visible: Boolean,
    formData: { // 这里直接把列表的数据通过props传入过来了
        type: Object,
        default: () => ({
            mesInfomationList: [] ,// MES表格数据
            taskName:'', //任务名称
            productNos:'', //产品编号 （子节点继承根节点）
            ownerNames:'', //项目负责人 
            chipMakingNames:'', //流片负责人 
            taskStatus:'',  //项目状态
            sort:0,  // 排序
            progress:0, // 当前任务进度
            planStartTime:'', // 计划开始时间
            planEndTime:'', // 计划结束时间
            createTime:'',  
            projectId:'',
            id:'',
            parentId:'',
            taskLevel:0,
        }),
    },
})

// 分块参数（响应式）
const uploadData = ref({
  isChunk: false,
  fileId: '',
  chunkIndex: 0,
  totalChunks: 0
})


const handleComplete = () =>{
    // ruleForm.progress = 99
    ElMessage.info("最高设置为99%,提交之后审批通过后自动设置100%")
}

const restOfToday = ref(8)

// 上传前：生成文件唯一标识（基于文件名+文件大小）
// const beforeUpload = (file) => {
//   // 小文件（如<30MB）仍走普通上传，大文件走分块
//   const isLargeFile = file.size > 30 * 1024 * 1024
//   uploadData.value.isChunk = isLargeFile

//   if (isLargeFile) {
//     // 生成fileId（文件名+文件大小+时间戳，确保唯一）
//     uploadData.value.fileId = `${file.name}_${file.size}_${Date.now()}`
//   }

//   return true
// }
// 分块上传时，自动携带chunkIndex和totalChunks（element-plus会自动注入）
// 注意：element-plus的分块上传会自动在data中添加chunk和chunks参数，可映射为chunkIndex和totalChunks
// 若后端接收参数名不一致，可在这里映射：
// uploadData.value.chunkIndex = uploadData.value.chunk
// uploadData.value.totalChunks = uploadData.value.chunks


// 上传进度（可选）
const handleProgress = (event, file, fileList) => {
  const percent = Math.round((event.loaded / event.total) * 100)
  console.log(`上传进度：${percent}%`)
}
// 响应式数据
const loading = ref(false)

const emit = defineEmits(['update:visible', 'submit','update:mesInfomationList'])

const ruleFormRef = ref(null)


const dialogVisible = computed(() => props.visible)

// 弹窗本地状态:初始化拷贝 formData + 初始化用户独立字段
const ruleForm = ref({
    ...props.formData ,
    //用户填写的独立字段 (必须显示初始化，避免被覆盖)
    workingHoursOfToday: 0, //今日工时
    productFlowState: '',//制品流动状态
    filePath: '',
    otherDeptReportFile: '',
    personReportFile: '',
    reDeptReportFile: '',
    problemsAndPlansToBeMade: [ //需解决问题和计划
    { 
        content: "", files: [],  fileList: [] }
    ],
    mesInfomationList :[],
    todaySummary: '',//当日工作内容小结
});

const handleCreateDateChange = async (date) =>{
    // 1.空值校验：未选择日期不请求
    if(!date){

        return ;
    }

    loading.value = true;
    let params ={
        projectId : props.formData.projectId,
        IsDetailDate :date,
        productNos : props.formData.productNos 
     }

    const strData= await getMesBaseLotNoList(params)

    ruleForm.value.mesInfomationList =  strData.data || []; // 这里现在是同一个子组件页面！！！
    ElMessage.success(date+"==MES数据更新成功")
    loading.value = false
}

const getRestWorkHours = async () =>{


    const itemDa = getCurrentDate()
    const params = {
        ProjectId:  '', 
        StartTime:  itemDa, //2025-0202
        EndTime:  itemDa+" 23:59:59",
        page: 1,
        limit: 30,
        JobNo :userInfo.id,//用户ID
        key: '',
    }

    // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理
    //  getProjectDailyDetail(params)
       const resData = await getRemainingHours({})  //通过这个接口拿到用户当天的工时数！！

        if(resData.code === 200){

                 restOfToday.value =  resData.data
                ElMessage.success("今日剩余填报工时更新成功")//
        }
        else{
            // ElMessage.success
            restOfToday.value =  8
        }
       
}

// function sumHours(arr){
//     return arr.reduce((total , item) =>{
//         const hours = Number(item.workingHoursOfToday) || 0 ;
//         return total + hours;
//     },0)
// }

function getCurrentDate(){
    const now = new Date()

    const year = now.getFullYear()

    const month = String(now.getMonth()+1).padStart(2,'0')

    const day = String(now.getDate()).padStart(2,'0')

    return `${year}-${month}-${day}`
}


const rules = {
    progress: [{ required: true, message: '请输入当前任务进度', trigger: 'blur' }],
    productFlowState: [{ required: true, message: '请输入制品流动状态', trigger: 'blur' }],
        todaySummary: [{ required: true, message: '请输入当日工作内容小结', trigger: 'blur' }],
 workingHoursOfToday: [{ required: true, message: '请输入今日工时', trigger: 'blur' }],
 filePath: [{ required: false, message: '请上传工作内容附件', trigger: 'blur' }],
otherDeptReportFile: [{ required: false, message: '请上传', trigger: 'blur' }],
reDeptReportFile: [{ required: false, message: '请上传', trigger: 'blur' }],
personReportFile: [{ required: false, message: '请上传', trigger: 'blur' }],

  problemsAndPlansToBeMade: [{ required: false, message: '请输入需解决问题和计划', trigger: 'blur' }],
//   mesInfomationList: [{ required: false, message: '', trigger: 'blur' }],
    // ... 其他验证规则
}


// 【关键改造：监听弹窗+ visible变化 ，打开时重置独立字段】
watch(
    () => props.visible ,
    (isVisible) =>{
        if(isVisible){
            // 弹窗打开时：重新初始化独立字段为空，同步最新的formData其他字段
            ruleForm.value ={
                ...props.formData ,//同步父组件最新的formData （如表格数据、根节点编号等）
                todaySummary:'' ,
                workingHoursOfToday:0,
                filePath:'',
                otherDeptReportFile:'',
                reDeptReportFile:'',
                personReportFile:'',
                productFlowState:'',
                problemsAndPlansToBeMade: [ 
                { 
                    content: "", files: [],  fileList: [] }
                ],
            }
        }
    },
    {immediate:true}  //初始化立即执行一次（首次打开弹窗生效
)

// 【watch 1 ：保留原有监听整个formData的逻辑 单差异化更新】

watch(
    () => props.formData,
    (newVal , oldVal) => { 
      
        // if(!rowFirstFlag){
            // ruleForm.value = { ...newVal }
            // if(newVal.mesInfomationList && newVal.mesInfomationList.length > 0){
            //     rowFirstFlag.value =true
            //     console.log(newVal.mesInfomationList ,"就是触发这里造成的 ")
            // }
        // }else{

        // }


        // 只同步 需要的字段 比如 taskName等父组件可能更新的字段
        // 跳过[表格字段 mesInfomationList] 和 用户填写的独立字段
        const fieldToSync = ['taskName','ownerNames','taskStatus','sort','planStartTime','planEndTime','progress',
        'id','parentId','projectId','taskLevel','productNos']; //需要同步的字段列表
        // console.log("进入开始")
        fieldToSync.forEach(field =>{
            // console.log("进入1")
            //只有当字段存在且变化时， 才同步（避免覆盖用户填写的独立字段)
            if(newVal.hasOwnProperty(field) && newVal[field] != oldVal?.[field])
            {
                //    console.log("进入2同步页面数据")
                ruleForm.value[field] = newVal[field]
            }
        });

    },
    { deep: true } // 保留deep ,确保父组件修改其他字段时能同步
)

//【watch 2:单独监听表格数据，精准更新】
watch(
    () => props.formData.mesInfomationList, // 监听目标：仅表格数据
    (newTableData) => { 
      
      ruleForm.value.mesInfomationList = Array.isArray(newTableData)
       ? [...newTableData] //浅拷贝，避免引用问题
       : [];
       

        // console.log("mes 改动")
    },
    { deep: true } // 深度监听：表格单元格（如batchUse)修改时触发
)


onMounted( async ()=>{

    console.log(props.formData.projectId,"工作汇报提交页面项目ID")
    await getRestWorkHours()
})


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

  /***模拟测试周五，周六 没问题 2026年1月23日14:56:17  */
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

const handleInput = (val) => {
    // 过滤非数字字符
    let num = val.replace(/[^\d]/g, '')

    // 限制范围
    if (num !== '') {
        num = Math.min(99, Math.max(0, parseInt(num)))
    }

    ruleForm.value.progress = num === '' ? '' : num

    if(ruleForm.value.progress ==99){
           ElMessage.info("最高设置为99%,提交之后审批通过后自动设置100%")
    }
}

const handleClose = () => {
    emit('update:visible', false)
}

const resetForm = () => {
    emit('update:visible', false)
}

const submitForm = async () => {
   
    console.log(props.formData.projectId,"项目ID")
    await ruleFormRef.value.validate()

    // console.log(ruleForm.value.problemsAndPlansToBeMade[0].content)
    // if(ruleForm.value.problemsAndPlansToBeMade[0].content ===""){ 2025年10月15日11:29:33 取消必填控制
    //         ElMessage.error('请输入需解决问题和计划')
    //     return ;
    // }
;
    emit('submit', ruleForm.value)
}

const handleExceed = (files, fileList) => {  //处理超出
    ElMessage({
        message: `当前限制选择 3 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`,
        type: 'warning',
    })
}

const handleChange = (file, fileList,type) => {
    try {

        if(fileList === undefined) return 
        switch(type){
            case '0':
                   ruleForm.value.filePath = fileList
                    .filter((u) => u.status === 'success')
                    .map((u) => u.response.result[0])
                    .map((u) => {
                        return {
                            fileName: u.fileName,
                            filePath: u.filePath,
                        }
                    })
                break;
            case '1':
                   ruleForm.value.otherDeptReportFile = fileList
                    .filter((u) => u.status === 'success')
                    .map((u) => u.response.result[0])
                    .map((u) => {
                        return {
                            fileName: u.fileName,
                            filePath: u.filePath,
                        }
                    })
                break;
            case '2':
                   ruleForm.value.reDeptReportFile = fileList
                    .filter((u) => u.status === 'success')
                    .map((u) => u.response.result[0])
                    .map((u) => {
                        return {
                            fileName: u.fileName,
                            filePath: u.filePath,
                        }
                    })
                break;
            case '3':
                   ruleForm.value.personReportFile = fileList
                    .filter((u) => u.status === 'success')
                    .map((u) => u.response.result[0])
                    .map((u) => {
                        return {
                            fileName: u.fileName,
                            filePath: u.filePath,
                        }
                    })
                break;
        }
     
    } catch (err) {
        ElMessage.error('A上传失败异常')
    }
}

const categoryName = ref('其他部门报告')
// 自定义按钮点击事件
const handleOtherDeptReport =  async(projectId,type) => {

//   ElMessage.info('打开其他部门报告功能:'+projectId)

    if(type === 2){
        categoryName.value ="研发部门报告"
    }
    else if(type ===3){
        categoryName.value ="个人撰写报告"
    }

    const OAToken = Cookies.get('X-Token'); //获取指定KEY的cookie
  
    if(OAToken !="" && OAToken !=undefined ){
   

     // 这里不是跳转详情页面 而是流程审批的发起||上传 页面
      window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/formreports/index?projectId=${projectId}&categoryName=`+categoryName.value, "_blank");
    }
    else{
         // 那我这里从 PLM的API 直接调用OA的登录接口 从而拿到OA的X-token .
    
         const oaResult = await loginToOA({
            Account:userInfo.id,
            Password:userInfo.password,
            AppKey :'openauth'
        })
        console.log(oaResult,"用户今天还没有登录过OA")
        if(oaResult.code === 200) {
                     Cookies.set('X-Token' ,oaResult.result,{
                expires:9,
                path:'/',// 全站生效
                // secure:true 
            })
        }else{
               ElMessage.success('OA接口请求失败')
               return 
        }
      
        window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/formreports/index?projectId=${projectId}&categoryName=`+categoryName.value, "_blank");
    }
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
const handleRndDeptReport = () => {
  console.log('点击了研发部门报告')
  ElMessage.success('打开研发部门报告功能')
  // 你的业务逻辑
}

const handlePersonalReport = () => {
  console.log('点击了个人撰写报告')
  ElMessage.warning('打开个人撰写报告功能')
  // 你的业务逻辑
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
.upload-btn-group {
  display: flex;
  align-items: center;
  gap: 10px; /* 按钮之间的间距 */
  flex-wrap: wrap; /* 适配小屏幕自动换行 */
}

/* 可选：如果想要按钮更大，可调整尺寸或自定义样式 */
:deep(.el-button--default) {
  padding: 12px 20px; /* 增大按钮内边距 */
  font-size: 14px;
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
