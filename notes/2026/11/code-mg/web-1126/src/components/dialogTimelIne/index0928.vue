<script setup>
import { ref, computed } from 'vue'
import { Check, CircleCheck, CircleClose, Clock } from '@element-plus/icons-vue'

// import viewAnyFile from '/@/components/viewAnyFile/index.vue'
import PopupForm from '/@/components/dialogTimelIne/V2WorkReport.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { workReport, getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'
import AttachmentList from '/@/components/AttachmentList/index.vue'
import { getMesBaseLotNoList, loginToOA} from '/@/api/backend/taskManage/list'
// const http = import.meta.env.VITE_AXIOS_BASE_URL

const dialogVisible = ref(false)

const baseUrl = import.meta.env.VITE_BASE_API;
// const fileUrl = ref('')
// const viewAnyFileRef = ref(null)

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
    projectId: '',
    taskId: '',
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
            content: "", files: [], fileList: []
        }
    ],
    mesInfomationList: [],
    todaySummary: '',//当日工作内容小结
    // 其他字段...
})

// 模拟审批历史数据（实际需从接口获取）
const approvalHistory = ref([
    // {
    //     id: 1,
    //     operator: '张三（审批人）',
    //     action: '同意', // 同意/拒绝/完成
    //     time: '2024-09-28 10:20:30',
    //     remark: '内容符合要求，同意审批',
    // },
    // {
    //     id: 2,
    //     operator: '李四（提交人）',
    //     action: '提交',
    //     time: '2024-09-28 09:15:22',
    //     remark: '提交9月28日工作汇报',
    // },
    // {
    //     id: 3,
    //     operator: '王五（审批人）',
    //     action: '拒绝',
    //     time: '2024-09-27 16:40:18',
    //     remark: '工时填写不完整，需补充',
    // },
])

// 3. 处理组件事件
const handleSubmit = async (formData, visible) => {
    console.log('提交的表单数据：', formData)
    let wHNumber = 0;
    if (formData.workingHoursOfToday != "" && formData.workingHoursOfToday != undefined) {
        wHNumber = Number(formData.workingHoursOfToday);
    }
    const data = {
        progress: formData.progress,
        taskId: formData.taskId,
        createTime: formData.createTime,
        projectId: formData.projectId,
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
    await addTask(data)
    ElMessage.success('操作成功')
}

const addTask = async (formData) => {
    const str = JSON.stringify(formData.problemsAndPlansToBeMade)
    formData.problemsAndPlansToBeMade = str; //需要解决的问题和计划
    formData.mesInfomationList = JSON.stringify(formData.mesInfomationList)
    formData.isTaskList = 2
    const t = await workReport(formData)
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

const activeTab = ref('taskDetail')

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
    },
    linefilePath: {
        type: Array,
        default: () => {
            return []
        },
    },
    // 新增：审批历史数据（实际项目中从父组件传入）
    approvalHistory: {
        type: Array,
        default: () => []
    }
})

// 解析 problemsAndPlansToBeMade 字段
const parsePlans = (jsonStr) => {

    console.log(jsonStr," Test Content")
    if (!jsonStr) return [];
    try {
        return JSON.parse(jsonStr);
    } catch (error) {
        console.error('JSON 解析错误:', error);
        return [];
    }
};

const newAdd = (() => {
    console.log(props, "projectId and productNos")
    ElMessage.success("暂未实现")
})

const openPopupForm = async () => {
    try {
        let params = props.necessaryData
        const mesRes = await getMesBaseLotNoList(params)
        taskFormData.value.mesInfomationList = mesRes.data || [];
        taskFormData.value.taskName = props.necessaryData.taskName
        taskFormData.value.ownerNames = props.necessaryData.ownerNames
        taskFormData.value.sort = props.necessaryData.sort
        taskFormData.value.projectId = props.necessaryData.projectId
        taskFormData.value.taskId = props.necessaryData.taskId
        showPopup.value = true
    } catch (err) {
        console.error("获取MES数据失败:", err)
        ElMessage.error("加载数据失败，无法打开弹窗")
    }
}

// 预览文件
// const previewFile = (file) => {
//     fileUrl.value = file.response.result[0].filePath
//     viewAnyFileRef.value.open()
// };

// 拼接文件 URL
// const getFileUrl = (filePath) => {
//     return baseUrl + filePath.replace(/\\/g, '/');
// };

const showDialog = () => {
    dialogVisible.value = true
}

// const formatUrl = (url) => {
//     if (!url) return ''
//     fileUrl.value = url.filePath || url.url
//     viewAnyFileRef.value.open()
// }

// const downloadFile = (url) => {
//     if (!url) return
//     downloadFileFromUrl(`${http}${url.filePath || url.url}`, url.fileName || url.name)
// }

// async function downloadFileFromUrl(url, filename) {
//     try {
//         const response = await fetch(url)
//         const blob = await response.blob()
//         const blobUrl = window.URL.createObjectURL(blob)
//         const a = document.createElement('a')
//         a.href = blobUrl
//         a.download = filename || 'downloaded-file'
//         document.body.appendChild(a)
//         a.click()
//         window.URL.revokeObjectURL(blobUrl)
//         document.body.removeChild(a)
//     } catch (error) {
//         console.error('下载失败:', error)
//     }
// }

// 审批状态图标映射
const getApprovalIcon = (action) => {
    switch (action) {
        case '同意': return CircleCheck;
        case '拒绝': return CircleClose;
        case '完成': return Check;
        default: return Clock;
    }
}

// 审批状态颜色映射
const getApprovalColor = (action) => {
    switch (action) {
        case '同意': return '#67c23a';
        case '拒绝': return '#f56c6c';
        case '完成': return '#409eff';
        default: return '#909399';
    }
}

const getPathSrc = (arr) => {

    if (arr) {
        const tt = JSON.parse(arr)
            console.log(tt,baseUrl,"AAA")
        return tt
    } else {
        return '-'
    }
}

defineExpose({
    showDialog,
})
</script>

<template>
    <!-- 优化弹窗宽度：响应式适配，默认80%（最大1200px），移动端自适应 -->
    <el-dialog 
        v-model="dialogVisible" 
        title="任务详情与审批记录" 
        width="80%" 
        max-width="1200px"
        class="task-detail-dialog"
    >
        <div class="task-detail-container">
            <!-- 标签页切换：任务详情 / 审批历史 -->
            <el-tabs v-model="activeTab" type="card" class="mb-4">
                <el-tab-pane label="任务详情" name="taskDetail">
                    <!-- 任务附件 -->
                    <div class="task-attachment mb-4">
                        <!-- <div class="attachment-title">任务附件：</div>
                        <div v-if="props.linefilePath.length" class="attachment-list">
                            <el-tag 
                                v-for="tt in props.linefilePath" 
                                :key="tt.filePath || tt.url"
                                @click="formatUrl(tt)"
                                class="attachment-tag"
                            >
                                {{ tt.fileName || tt.name }}
                            </el-tag>
                            <el-button 
                                v-for="tt in props.linefilePath" 
                                :key="`download-${tt.filePath || tt.url}`"
                                type="primary" 
                                size="small" 
                                class="download-btn"
                                @click="downloadFile(tt)"
                            >
                                下载
                            </el-button>
                        </div>
                        <div v-else class="empty-tip">暂无附件</div> -->
                    </div>

                    <!-- 任务时间轴 -->
                    <el-timeline 
                        class="task-timeline"
                        :reverse="true"
                    >
                        <template v-for="item in props.detailData" :key="item.id">
                            <el-timeline-item
                                :timestamp="item.createTime"
                                placement="top"
                                :icon="item.progress === 100 ? Check : 'el-icon-time'"
                                :color="item.progress === 100 ? '#67c23a' : '#409eff'"
                            >
                                <el-card class="task-card">
                                    <h4 class="card-header">
                                        <span class="icon">👤</span>
                                        负责人：{{ item.createUser }}
                                    </h4>
                                    <div class="card-item">
                                        <span class="label">任务进度：</span>
                                        <el-progress 
                                            :percentage="item.progress" 
                                            class="progress-bar"
                                        />
                                    </div>
                                    <div class="card-item">
                                        <span class="label">今日工时：</span>
                                        <span class="value">{{ item.workingHoursOfToday }}</span>
                                    </div>
                                    <div class="card-item">
                                        <span class="label">当日工作内容小结：</span>
                                        <span class="value">{{ item.todaySummary }}</span>
                                    </div>
                                    <div class="card-item">
                                        <span class="label">制品流动状态：</span>
                                        <span class="value">{{ item.productFlowState }}</span>
                                    </div>

                                    <!-- 需解决问题和计划 -->
                                    <div class="card-item plan-section">
                                        <span class="label">需解决问题和计划：</span>
                                        <div v-if="parsePlans(item.problemsAndPlansToBeMade).length" class="plan-list">
                                            <div
                                                v-for="(plan, index) in parsePlans(item.problemsAndPlansToBeMade)"
                                                :key="index"
                                                class="plan-item"
                                            >
                                                <p class="plan-row" v-if="plan.deptName">
                                                    <span class="plan-label">部门：</span>{{ plan.deptName }}
                                                </p>
                                                <p class="plan-row"  v-if="plan.userName">
                                                    <span class="plan-label">用户：</span>{{ plan.userName }}
                                                </p>
                                                <p class="plan-row" v-if="plan.workContent">
                                                    <span class="plan-label">工作内容：</span>{{ plan.workContent }}
                                                </p>
                                                <p class="plan-row"   v-if="plan.workHours">
                                                    <span class="plan-label">工作时长：</span>{{ plan.workHours }}
                                                </p>
                                                <p class="plan-row"  v-if="plan.content">
                                                    <span class="plan-label">备注：</span>{{ plan.content }}
                                                </p>

                                                <!-- 计划附件 -->
                                                <div v-if="plan.fileList && plan.fileList.length" class="plan-attachment">
                                                    <span class="plan-label">附件：</span>
     
                                                        <template v-if="item.fileList">
                                                            <template v-for="item in getPathSrc(item.filePath)" :key="item.filePath">
                                                                    
                                                                                <!-- 用以下组件替换之前的EL-LINK -->
                                                                                <AttachmentList   
                                                                                    :file-names="item.fileName"
                                                                                    :file-paths="item.filePath"
                                                                                    :base-url="baseURL"
                                                                                    :enable-builtin-preview="true" />
                                                                        </template>
                                                        </template>
                                                        <template v-else>-</template>
                                                </div>
                                            </div>
                                        </div>
                                        <div v-else class="empty-tip">暂无需解决问题和计划</div>
                                    </div>

                                    <!-- 任务附件（旧） -->
                                    <div v-if="item.filePath" class="card-item">
                                        <span class="label">工作内容附件：</span>
                                 
                                        <template v-if="item.filePath">
                                            <template v-for="item in getPathSrc(item.filePath)" :key="item.filePath">
                                                    
                                                
                                                                <AttachmentList   
                                                                    :file-names="item.fileName"
                                                                    :file-paths="item.filePath"
                                                                    :base-url="baseUrl"
                                                                    :enable-builtin-preview="true" />
                                                        </template>
                                        </template>
                                        <template v-else>-</template>
                                    </div>

                                    <div v-if="item.otherDeptReportFile" class="card-item">
                                        <span class="label">其他部门报告：</span>
                                 
                                        <template v-if="item.otherDeptReportFile">
                                            <template v-for="item in getPathSrc(item.otherDeptReportFile)" :key="item.otherDeptReportFile">
                                                    
                                                
                                                                <AttachmentList   
                                                                    :file-names="item.fileName"
                                                                    :file-paths="item.filePath"
                                                                    :base-url="baseUrl"
                                                                    :enable-builtin-preview="true" />
                                                        </template>
                                        </template>
                                        <template v-else>-</template>
                                    </div>


                                    <div v-if="item.reDeptReportFile" class="card-item">
                                        <span class="label">研发部门报告：</span>
                                 
                                        <template v-if="item.reDeptReportFile">
                                            <template v-for="item in getPathSrc(item.reDeptReportFile)" :key="item.reDeptReportFile">
                                                    
                                                
                                                                <AttachmentList   
                                                                    :file-names="item.fileName"
                                                                    :file-paths="item.filePath"
                                                                    :base-url="baseUrl"
                                                                    :enable-builtin-preview="true" />
                                                        </template>
                                        </template>
                                        <template v-else>-</template>
                                    </div>

                                  <div v-if="item.personReportFile" class="card-item">
                                        <span class="label">个人撰写报告：</span>
                                 
                                        <template v-if="item.personReportFile">
                                            <template v-for="item in getPathSrc(item.personReportFile)" :key="item.personReportFile">
                                                    
                                                
                                                                <AttachmentList   
                                                                    :file-names="item.fileName"
                                                                    :file-paths="item.filePath"
                                                                    :base-url="baseUrl"
                                                                    :enable-builtin-preview="true" />
                                                        </template>
                                        </template>
                                        <template v-else>-</template>
                                    </div>
                                </el-card>
                            </el-timeline-item>
                        </template>
                    </el-timeline>
                    <el-empty v-if="!props.detailData.length" class="empty-container"></el-empty>
                </el-tab-pane>

                <!-- 审批历史标签页 -->
                <el-tab-pane label="审批历史" name="approvalHistory">
                    <div class="approval-history-container">
                        <el-timeline class="approval-timeline">
                            <template 
                                v-for="(item, index) in props.approvalHistory.length > 0 ? props.approvalHistory : approvalHistory" 
                                :key="item.id || index"
                            >
                                <el-timeline-item
                                    :timestamp="item.time"
                                    placement="top"
                                    :icon="getApprovalIcon(item.action)"
                                    :color="getApprovalColor(item.action)"
                                >
                                    <el-card class="approval-card">
                                        <div class="approval-row">
                                            <span class="approval-label">操作人：</span>
                                            <span class="approval-value">{{ item.operator }}</span>
                                        </div>
                                        <div class="approval-row">
                                            <span class="approval-label">操作类型：</span>
                                            <el-tag 
                                                :type="item.action === '同意' ? 'success' : item.action === '拒绝' ? 'danger' : 'info'"
                                                class="approval-tag"
                                            >
                                                {{ item.action }}
                                            </el-tag>
                                        </div>
                                        <div class="approval-row">
                                            <span class="approval-label">审批内容：</span>
                                            <span class="approval-value">{{ item.remark || '无' }}</span>
                                        </div>
                                    </el-card>
                                </el-timeline-item>
                            </template>
                        </el-timeline>
                        <el-empty v-if="(props.approvalHistory.length === 0 && approvalHistory.length === 0)" class="empty-container"></el-empty>
                    </div>
                </el-tab-pane>
            </el-tabs>
        </div>

        <!-- 弹窗底部按钮 -->
        <template #footer>
            <div class="dialog-footer">
                <el-button type="primary" @click="openPopupForm" class="mr-2"> 工作汇报 </el-button>
                <el-button @click="dialogVisible = false"> 取消 </el-button>
                <el-button type="primary" @click="dialogVisible = false"> 确定 </el-button>
            </div>
        </template>

        <!-- 文件预览组件 -->
        <!-- <viewAnyFile :fileUrl="fileUrl" ref="viewAnyFileRef" /> -->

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
/* 根容器样式 */
.task-detail-dialog {
    --primary-color: #409eff;
    --success-color: #67c23a;
    --danger-color: #f56c6c;
    --text-primary: #303133;
    --text-secondary: #909399;
    --border-color: #ebeef5;
    --bg-color: #f8f9fa;
}

.task-detail-container {
    padding: 0 8px;
    max-height: 70vh;
    overflow-y: auto;
}

/* 标签页样式 */
.el-tabs {
    --el-tabs-card-border-color: var(--border-color);
    --el-tabs-active-color: var(--primary-color);
}

/* 附件区域 */
.task-attachment {
    padding: 12px;
    background: var(--bg-color);
    border-radius: 8px;
}

.attachment-title {
    font-size: 14px;
    font-weight: 600;
    margin-bottom: 8px;
    color: var(--text-primary);
}

.attachment-list {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    align-items: center;
}

.attachment-tag {
    cursor: pointer;
    transition: all 0.2s;
}

.attachment-tag:hover {
    background: var(--primary-color);
    color: #fff;
}

.download-btn {
    margin-bottom: 4px;
}

.empty-tip {
    color: var(--text-secondary);
    font-size: 13px;
    padding: 8px 0;
}

/* 任务时间轴 */
.task-timeline {
    --el-timeline-node-color: var(--primary-color);
}

/* 任务卡片样式 */
.task-card {
    margin-bottom: 16px;
    border-radius: 12px;
    border: 1px solid var(--border-color);
    background: #fff;
    transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}

.task-card:hover {
    box-shadow: 0 6px 16px -4px rgba(0, 0, 0, 0.08);
    transform: translateY(-2px);
}

.task-card :deep(.el-card__body) {
    padding: 20px;
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.card-header {
    margin: 0;
    font-size: 14px;
    color: var(--text-secondary);
    display: flex;
    align-items: center;
    gap: 8px;
}

.card-header .icon {
    font-size: 12px;
}

.card-item {
    display: flex;
    flex-direction: column;
    gap: 4px;
}

.card-item .label {
    font-size: 13px;
    color: var(--text-secondary);
    font-weight: 500;
}

.card-item .value {
    font-size: 14px;
    color: var(--text-primary);
    line-height: 1.6;
    word-break: break-all;
}

.progress-bar {
    width: 100%;
    margin-top: 4px;
}

/* 计划区域样式 */
.plan-section {
    border-top: 1px dashed var(--border-color);
    padding-top: 12px;
    margin-top: 8px;
}

.plan-list {
    margin-top: 8px;
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.plan-item {
    padding: 12px;
    background: var(--bg-color);
    border-radius: 8px;
}

.plan-row {
    display: flex;
    flex-wrap: wrap;
    gap: 4px;
    margin: 4px 0;
}

.plan-label {
    color: var(--text-secondary);
    font-weight: 500;
    min-width: 60px;
}

.plan-attachment {
    margin-top: 8px;
    padding-top: 8px;
    border-top: 1px solid var(--border-color);
}

.plan-attachment-list {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    margin-top: 4px;
}

.plan-attachment-tag {
    cursor: pointer;
}

/* 文件列表样式 */
.file-list {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    margin-top: 4px;
}

.file-tag {
    cursor: pointer;
}

/* 审批历史样式 */
.approval-history-container {
    padding: 8px 0;
}

.approval-timeline {
    --el-timeline-node-color: var(--primary-color);
}

.approval-card {
    border-radius: 8px;
    border: 1px solid var(--border-color);
}

.approval-card :deep(.el-card__body) {
    padding: 16px;
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.approval-row {
    display: flex;
    align-items: center;
    gap: 8px;
}

.approval-label {
    color: var(--text-secondary);
    font-weight: 500;
    min-width: 70px;
    font-size: 13px;
}

.approval-value {
    font-size: 14px;
    color: var(--text-primary);
}

.approval-tag {
    font-size: 12px;
}

/* 空状态样式 */
.empty-container {
    padding: 40px 0;
    text-align: center;
}

/* 弹窗底部按钮 */
.dialog-footer {
    display: flex;
    justify-content: flex-end;
    gap: 8px;
}

/* 响应式适配 */
@media (max-width: 768px) {
    .task-detail-container {
        max-height: 60vh;
    }

    .task-card :deep(.el-card__body) {
        padding: 16px;
    }

    .plan-item {
        padding: 8px;
    }

    .approval-card :deep(.el-card__body) {
        padding: 12px;
    }

    .dialog-footer {
        flex-wrap: wrap;
        justify-content: center;
    }
}

@media (max-width: 480px) {
    .task-detail-dialog :deep(.el-dialog) {
        width: 95% !important;
        margin: 0 auto;
    }

    .card-item .label {
        width: 100%;
    }

    .approval-label {
        width: 100%;
    }
}
</style>