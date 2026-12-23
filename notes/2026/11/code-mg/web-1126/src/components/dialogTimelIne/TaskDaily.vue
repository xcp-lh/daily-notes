<script setup>
import { ref ,computed } from 'vue'
import { Check } from '@element-plus/icons-vue'

import viewAnyFile from '/@/components/viewAnyFile/index.vue'
import PopupForm from '/@/components/dialogTimelIne/V2WorkReport.vue'
import { ElMessage,  } from 'element-plus'
import { workReport,  } from '/@/api/backend/taskManage/taskMains'

import { getMesBaseLotNoList, loginToOA } from '/@/api/backend/taskManage/list'


const http = import.meta.env.VITE_AXIOS_BASE_URL

const dialogVisible = ref(false)

const baseUrl = import.meta.env.VITE_AXIOS_BASE_URL;
const fileUrl = ref('')
const viewAnyFileRef = ref(null)

// 1. 定义环境变量/基础配置（不同场景可换）
const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + 'api/Files/Upload'
const oaBaseUrl = import.meta.env.VITE_OAClient_BASE_URL
const tokenHeader = { 'Authorization': window.localStorage.getItem('token') }


// 2. 定义表单基础数据（不同场景传不同的taskFormData）
const showPopup = ref(false)
const taskFormData = ref({
    mesInfomationList: [],  //父页面的MES数据，初始为空
    taskName: '',
    sort: 0,
    ownerNames: '',
    productNos: '',
    projectId:'',
    createTime:'',

    taskId:'',
    isTaskList: 2,//表示传甘特图页面提交的数据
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
    // 其他字段...
})

// 3. 处理组件事件
const handleSubmit = async (formData,visible) => {
    console.log('提交的表单数据：', formData)
    // ElMessage.success("模拟提交成功")
    // 不同场景的提交逻辑（如调用不同的保存接口）

 // if (rowId.value) {     // 这里添加提交表单的逻辑
        let wHNumber =0; //这里竟然还有一个 
        if(formData.workingHoursOfToday !="" && formData.workingHoursOfToday != undefined){
                 wHNumber = Number(formData.workingHoursOfToday);
        }
        const data = {
            progress: formData.progress,
            taskId:  formData.taskId, //rowId.value?.id,
            createTime : formData.createTime,
            projectId: formData.projectId,
            // taskContent: formData.taskContent,
            workingHoursOfToday: wHNumber, //今日工时
            productFlowState: formData.productFlowState,//制品流动状态
            problemsAndPlansToBeMade: formData.problemsAndPlansToBeMade,//需解决问题和计划
            mesInfomationList: formData.mesInfomationList,//
            todaySummary: formData.todaySummary,//当日工作内容小结
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
            otherDeptReportFile: typeof formData.otherDeptReportFile === 'string' ? formData.otherDeptReportFile : JSON.stringify(formData.otherDeptReportFile),
            reDeptReportFile: typeof formData.reDeptReportFile === 'string' ? formData.reDeptReportFile : JSON.stringify(formData.reDeptReportFile),
            personReportFile: typeof formData.personReportFile === 'string' ? formData.personReportFile : JSON.stringify(formData.personReportFile),
        }
        // console.log(data,"!!!!")
        await addTask(data)

        //  formData.value ="" //添加成功后清除 添加的表单   这种方式 第二次 添加有bug （自定义表格）(不刷新列表的情况下)
    // }
    ElMessage.success('操作成功')
}

// const handleFormSubmit = async (formData: any, visible: boolean) => {
const handleOneFormSubmit = async (formData, visible) => {
   
}

const addTask = async (formData) => {

    const str = JSON.stringify(formData.problemsAndPlansToBeMade)

    formData.problemsAndPlansToBeMade = str; //需要解决的问题和计划
    formData.mesInfomationList = JSON.stringify(formData.mesInfomationList)
    formData.createTime  = formData.createTime
    //  formData.mesInfomationList 
    //   formVisible.value = false
    formData.isTaskList = 2
    console.log(formData,"这里？")
    // const t = await workReport(formData)

             showPopup.value = false
             dialogVisible.value = false // 把第二层弹窗也关了
}

const handleError = (msg, err) => {
    console.error('组件内部错误：', msg, err)
}


const handleMesListUpdate = (list) => {
    console.log('MES数据更新：', list)
    taskFormData.value.mesInfomationList = list
}

const props = defineProps({
    detailData: {
        type: Array,
        default: () => {
            return []
        },
    },
    necessaryData: {
     type: Object,
     default: null
    } ,
    // 如果这个子任务什么都什么提交的情况下 仍然需要projectId 以及 productNos
    linefilePath: {
        type: Array,
        default: () => {
            return []
        },
    },
})

// 解析 problemsAndPlansToBeMade 字段
const parsePlans = (jsonStr) => {
  if (!jsonStr) return [];

//   console.log(jsonStr ," JSON 解析")
  try {
    return JSON.parse(jsonStr);
  } catch (error) {
    console.error('JSON 解析错误:', error);
    return [];
  }
};

const newAdd = (() =>{
    console.log(props,"projectId and productNos")
    ElMessage.success("暂未实现")
})

const openPopupForm = async() =>{
    try{
            // let mesInfomationList = []
            let params = props.necessaryData
            // {
            //     projectId : props.necessaryData.projectId,
            //     productNos : props.productNos //.split(',') ,
            // }

            // console.log(params,"1177")
            const mesRes = await getMesBaseLotNoList(params)

            taskFormData.value.mesInfomationList = mesRes.data || [];
            taskFormData.value.taskName = props.necessaryData.taskName
            taskFormData.value.ownerNames = props.necessaryData.ownerNames
            taskFormData.value.sort = props.necessaryData.sort
            taskFormData.value.projectId = props.necessaryData.projectId
            taskFormData.value.taskId = props.necessaryData.taskId
            // taskFormData.value.isTaskList = 2
            //步骤2 ：数据就绪后，再打开弹窗
            showPopup.value = true  
    }catch (err){
        console.error("获取MES数据失败:",err)
        ElMessage.error("加载数据失败，无法打开弹窗")
    }
}

// 预览文件
const previewFile = (file) => {
    console.log(file ,"aaaaaaa")

    fileUrl.value = file.response.result[0].filePath
    viewAnyFileRef.value.open()
};


// 拼接文件 URL
const getFileUrl = (filePath) => {
  return baseUrl + filePath.replace(/\\/g, '/');
};

const showDialog = () => {
    dialogVisible.value = true
}

const formatUrl = (url) => {
    if (!url) return ''
    fileUrl.value = url.filePath || url.url
    console.log(  fileUrl.value,"old")
    viewAnyFileRef.value.open()
}

const downloadFile = (url) => {
    if (!url) return
    downloadFileFromUrl(`${http}${url.filePath || url.url}`, url.fileName || url.name)
}

async function downloadFileFromUrl(url, filename) {
    try {
        const response = await fetch(url)
        const blob = await response.blob()
        const blobUrl = window.URL.createObjectURL(blob)

        const a = document.createElement('a')
        a.href = blobUrl
        a.download = filename || 'downloaded-file'
        document.body.appendChild(a)
        a.click()

        // 清理
        window.URL.revokeObjectURL(blobUrl)
        document.body.removeChild(a)
    } catch (error) {
        console.error('下载失败:', error)
    }
}

defineExpose({
    showDialog,
})
</script>
<template>
      <el-dialog v-model="dialogVisible" title="任务详情" width="41%">
        <div>
            <div style="margin-bottom: 8px">
                <div v-if="props.linefilePath.length" class="displa-fl">
                    任务附件：
                    <div v-for="tt in props.linefilePath" :key="tt.filePath || tt.url">
                        <el-tag @click="formatUrl(tt)"> {{ tt.fileName || tt.name }}</el-tag>
                        <el-button v-if="tt.filePath || tt.url" type="primary" size="small" style="margin-left: 10px" @click="downloadFile(tt)"
                            >下载</el-button
                        >
                    </div>
                </div>
            </div>
            <el-timeline style="max-width: 690px; max-height: 500px; overflow-y: auto">
                <template v-for="item in props.detailData" :key="item.id">
                    <el-timeline-item
                        :timestamp="item.createTime"
                        placement="top"
                        :icon="item.progress === 100 ? Check : 'el-icon-time'"
                        :color="item.progress === 100 ? '#67c23a' : '#409eff'"
                    >
                        <el-card class="task-card">
                            <h4>负责人：{{ item.createUser }}</h4>
                            <div class="displa-fl">
                                <span>任务进度：</span>
                                <el-progress style="width: 450px" :percentage="item.progress" />
                            </div>
                             <p>今日工时：{{ item.workingHoursOfToday }}</p>
                            <p>当日工作内容小结：{{ item.todaySummary }}</p>
                            <!-- <p>汇报内容：{{ item.jobContent }}</p>   --> <!--去掉这个字段0908-->
                            <p>制品流动状态：{{ item.productFlowState }}</p>
                     
 <!-- 需解决问题和计划 -->
      <div class="mt-3">
        <p class="font-bold mb-2">需解决问题和计划：</p>

        <template v-if="parsePlans(item.problemsAndPlansToBeMade).length">
          <div
            v-for="(plan, index) in parsePlans(item.problemsAndPlansToBeMade)"
            :key="index"
            class="p-2 mb-3 border rounded"
          >
            <!-- 问题内容 改成 备注 -->
            <p class="mb-2">
                <span class="font-medium">&nbsp;&nbsp;部门：</span>{{ plan.deptName }} 、
                <span class="font-medium">&nbsp;&nbsp;用户：</span>{{ plan.userName }}

            </p>
             <p class="mb-2">

              <span class="font-medium">&nbsp;&nbsp;工作内容：</span>{{ plan.workContent }}
            </p>
                     <p class="mb-2">

              <span class="font-medium">&nbsp;&nbsp;工作时长：</span>{{ plan.workHours }}
            </p>
             <p class="mb-2">

              <span class="font-medium">&nbsp;&nbsp;备注：</span>{{ plan.content }}
            </p>

            <!-- 附件 -->
            <div v-if="plan.fileList && plan.fileList.length">
              <p class="font-medium mb-1">&nbsp;&nbsp;附件：</p>
              <div class="flex flex-wrap gap-2">
                <template v-for="(file, fileIndex) in plan.fileList" :key="fileIndex">
                  <el-tag
                    @click="previewFile(file)"
                    style="cursor: pointer"
                  >
                    {{ file.response.result[0].fileName }}
                  </el-tag>
                  <el-button
                    type="primary"
                    size="small"
                    @click="downloadFile(file.response.result[0])"
                  >
                    下载
                  </el-button>
                </template>
              </div>
            </div>
            <div v-else class="text-gray-500"></div>
          </div>
        </template>

        <div v-else class="text-gray-400"></div>
      </div>



                            <div v-if="item.filePath">
                                附件：
                                <template v-for="tt in JSON.parse(item.filePath)" :key="tt.filePath">
                                    <el-tag @click="formatUrl(tt)"> {{ tt.fileName }}</el-tag>
                                    <el-button type="primary" size="small" style="margin-right: 10px" @click="downloadFile(tt)">下载</el-button>
                                </template>
                            </div>
                        </el-card>
                    </el-timeline-item>
                </template>
            </el-timeline>
            <el-empty v-if="!props.detailData.length"></el-empty>
        </div>
        <template #footer>
            <div class="dialog-footer">
                <!-- <el-button type="primary" @click="openPopupForm"> 工作汇报 </el-button> -->
                <el-button type="primary" @click="dialogVisible = false"> 关闭 </el-button>
          
            </div>
        </template>

        <viewAnyFile :fileUrl="fileUrl" ref="viewAnyFileRef" />

               <!-- 通用弹窗组件 -->
        <PopupForm
            v-model:visible="showPopup"
            :form-data="taskFormData"
            :upload-url="uploadUrl"
            :token-header="tokenHeader"
            :oa-base-url="oaBaseUrl"
            :get-mes-base-lot-no-list="getMesBaseLotNoList"
            :login-to-oa="loginToOA"
            :dialog-title="可选标题"
            @submit="handleSubmit"
            @error="handleError"
            @update:mesInfomationList="handleMesListUpdate"
        />
    </el-dialog>
</template>
<style scoped>
.displa-fl {
    display: flex;
    align-items: center;
}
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
