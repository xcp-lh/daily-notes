<template>
    <div class="default-main">
        <!-- ==========工作台模块========== -->
        <!-- <div class="workbench-card-wrap growth-chart">
            <el-card shadow="hover" header="工作台">
                <el-tabs v-model="activeTaskTab">
                    <el-tab-pane label="待办事项" name="todo">
                        <el-table
                            :data="todoTableData"
                            border
                            stripe
                            style="width:100%"
                            v-loading="todoLoading"
                        >
                            <el-table-column label="ID" prop="id" width="80" />
                            <el-table-column label="负责人" prop="owner" />
                            <el-table-column label="项目名称" prop="projectName" />
                            <el-table-column label="任务名称" prop="taskName" />
                            <el-table-column label="开始日期" prop="startDate" width="120" />
                            <el-table-column label="计划结束日期" prop="planEndDate" width="120" />
                            <el-table-column label="当日汇报" width="110" align="center">
                                <template #default="{ row }">
                                    <el-icon
                                        :class="[row.hasReport ? 'report-ok' : 'report-no']"
                                        size="18"
                                    >
                                        <Check v-if="row.hasReport" />
                                        <Close v-else />
                                    </el-icon>
                                </template>
                            </el-table-column>
                            <el-table-column label="操作" width="120">
                                <template #default="{ row }">
                                    <el-button
                                        type="primary"
                                        size="small"
                                        @click="handleTask(row)"
                                    >处理</el-button>
                                </template>
                            </el-table-column>
                        </el-table>
                        <el-pagination
                            v-model:current-page="todoPage"
                            v-model:page-size="todoPageSize"
                            :total="todoTotal"
                            layout="total, sizes, prev, pager, next, jumper"
                            @size-change="fetchTodoList"
                            @current-change="fetchTodoList"
                            class="mt-16"
                        />
                    </el-tab-pane>
                    <el-tab-pane label="已办事项" name="done">
                        <el-table
                            :data="doneTableData"
                            border
                            stripe
                            style="width:100%"
                            v-loading="doneLoading"
                        >
                            <el-table-column label="ID" prop="id" width="80" />
                            <el-table-column label="负责人" prop="owner" />
                            <el-table-column label="项目名称" prop="projectName" />
                            <el-table-column label="任务名称" prop="taskName" />
                            <el-table-column label="开始日期" prop="startDate" width="120" />
                            <el-table-column label="计划结束日期" prop="planEndDate" width="120" />
                     
                            <el-table-column label="当日汇报" width="110" align="center">
                                <template #default>
                                    <el-icon class="report-ok" size="18">
                                        <Check />
                                    </el-icon>
                                </template>
                            </el-table-column>
                        </el-table>
                        <el-pagination
                            v-model:current-page="donePage"
                            v-model:page-size="donePageSize"
                            :total="doneTotal"
                            layout="total, sizes, prev, pager, next, jumper"
                            @size-change="fetchDoneList"
                            @current-change="fetchDoneList"
                            class="mt-16"
                        />
                    </el-tab-pane>
                </el-tabs>
            </el-card>
        </div> -->

        <!-- =========我的项目卡片，增加汇报次数badge角标========= -2026-0823-Sunday -->
        <div class="growth-chart">
            <el-row :gutter="9">
                <el-col :xs="24" :sm="24" :md="24" :lg="24">
                   

                <el-card class="new-user-card" shadow="hover">
                    <template #header>
                            <div class="card-header-wrap">
                                    <span class="header-title">我的负责项目</span>
                            <el-tooltip content="刷新项目列表" placement="top">
                            <el-button size="large" type="text" :loading="myProjectLoading" @click="fetchMyProject">
                            <el-icon :size="22"><Refresh /></el-icon>
                            </el-button>
                            </el-tooltip>
                        
                            </div>
                    </template>
                        <div class="new-user-growth" v-loading="myProjectLoading">
                            <el-scrollbar>
                                <el-empty v-if="!myProjectLoading && myProjectList.length === 0"  description="暂无我的负责项目数据"></el-empty>
                                <div v-for="item in myProjectList" :key="item.id" class="new-user-item">
                                    <img class="new-user-avatar" src="~assets/login-header.png" alt="" />
                                    <div class="new-user-base">
                                        <div class="new-user-name">{{ item.projectName }}</div>
                                        <div class="new-user-time">{{ item.desc }}</div>
                                    </div>
                                    <!-- badge：仅isToday=true显示次数；hidden控制隐藏角标 -->
                                    <el-tooltip
                                        :content="item.isToday
                                            ? `今日已提交汇报，共${item.reportCount}次`
                                            : '今日尚未提交汇报，请及时填写'"
                                        placement="top"
                                    >
                                        <el-badge
                                            :value="item.reportCount"
                                            :hidden="!item.isToday"
                                            type="success"
                                            :offset="[8, -6]"
                                            :max="99"
                                            class="badge-wrap"
                                        >
                                        <!--         @click="openReportDialog(item)"  暂时把这里去掉，因为没需求-->
                                            <el-icon
                                                class="project-status-icon"
                                                :class="[item.isToday ? 'report-ok' : 'report-no']"
                                                size="20"
                                        
                                            >
                                                <Check v-if="item.isToday" />
                                                <Close v-else />
                                            </el-icon>
                                        </el-badge>
                                    </el-tooltip>
                                    <Icon class="new-user-arrow" color="#8595F4" name="fa fa-angle-right" />
                                </div>
                            </el-scrollbar>
                        </div>
                    </el-card>
                </el-col>
            </el-row>
        </div>

        <!-- ========== 填写工作汇报弹窗 ========== -->
        <el-dialog v-model="reportDialogVisible" title="填写今日工作汇报" width="520px">
            <el-form label-width="80px">
                <el-form-item label="项目">
                    <el-input v-model="reportForm.projectName" disabled></el-input>
                </el-form-item>
                <el-form-item label="汇报内容">
                    <el-input
                        v-model="reportForm.content"
                        type="textarea"
                        :rows="6"
                        placeholder="请输入今日工作汇报内容..."
                    ></el-input>
                </el-form-item>
            </el-form>
            <template #footer>
                <el-button @click="reportDialogVisible = false">取消</el-button>
                <el-button type="primary" :loading="reportSubmitLoading" @click="submitReport">保存提交</el-button>
            </template>
        </el-dialog>
    </div>
</template>

<script setup lang="ts">
import { useEventListener } from '@vueuse/core'
import { onActivated, onMounted, onUnmounted, reactive, toRefs, watch, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useAdminInfo } from '/@/stores/adminInfo'
import { WORKING_TIME } from '/@/stores/constant/cacheKey'
import { useNavTabs } from '/@/stores/navTabs'
import { Local } from '/@/utils/storage'

// 导入element图标、组件
import { Check, Close, Refresh } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getIndexProjectList } from '/@/api/backend/taskManage/list'

// ---------请在这里导入你的api请求函数---------
// import { getTodoTaskApi, getDoneTaskApi, handleTaskApi, getMyProjectApi, submitReportApi } from '/@/api/task'

let workTimer: number
defineOptions({
    name: 'dashboard',
})
const d = new Date()
const { t } = useI18n()
const navTabs = useNavTabs()
const adminInfo = useAdminInfo()

const state: {
    remark: string
    workingTimeFormat: string
    pauseWork: boolean
} = reactive({
    remark: 'dashboard.Loading',
    workingTimeFormat: '',
    pauseWork: false,
})

/** ====================== 工作台任务相关状态 ====================== */
const activeTaskTab = ref<string>('todo')

//待办事项
const todoLoading = ref(false)
const todoPage = ref(1)
const todoPageSize = ref(10)
const todoTotal = ref(0)
const todoTableData = ref<any[]>([])

//已办事项
const doneLoading = ref(false)
const donePage = ref(1)
const donePageSize = ref(10)
const doneTotal = ref(0)
const doneTableData = ref<any[]>([])

/**
 * 获取待办列表 模拟8条数据
 */
const fetchTodoList = async () => {
    todoLoading.value = true
    try {
        todoTableData.value = [
            { id: 1, owner: '张三', projectName: '碳化硅器件项目', taskName: '器件测试验证', startDate: '2026-08-01', planEndDate: '2026-08-30', hasReport: true },
            { id: 2, owner: '李四', projectName: '芯片封装项目', taskName: '封装工艺调试', startDate: '2026-08-05', planEndDate: '2026-09-05', hasReport: false },
            { id: 3, owner: '王五', projectName: '驱动板硬件开发', taskName: 'PCB画板输出', startDate: '2026-08-02', planEndDate: '2026-08-15', hasReport: true },
            { id: 4, owner: '赵六', projectName: '电源模块开发', taskName: '效率性能测试', startDate: '2026-08-03', planEndDate: '2026-08-22', hasReport: false },
            { id: 5, owner: '孙七', projectName: '可靠性试验项目', taskName: '高低温循环测试', startDate: '2026-07-28', planEndDate: '2026-08-28', hasReport: true },
            { id: 6, owner: '周八', projectName: '软件上位机开发', taskName: '通讯协议对接', startDate: '2026-08-06', planEndDate: '2026-09-02', hasReport: false },
            { id: 7, owner: '吴九', projectName: '样机试制项目', taskName: '物料齐套核对', startDate: '2026-08-04', planEndDate: '2026-08-18', hasReport: true },
            { id: 8, owner: '郑十', projectName: '方案文档编写', taskName: 'BOM清单整理', startDate: '2026-08-07', planEndDate: '2026-08-25', hasReport: false },
        ]
        todoTotal.value = 8
    } catch (e) {
        console.error('获取待办失败', e)
    } finally {
        todoLoading.value = false
    }
}

/**
 * 获取已办列表 模拟6条数据
 */
const fetchDoneList = async () => {
    doneLoading.value = true
    try {
        doneTableData.value = [
            { id: 101, owner: '王五', projectName: '驱动板开发', taskName: '原理图评审', startDate: '2026-07-10', planEndDate: '2026-07-20' },
            { id: 102, owner: '张三', projectName: '碳化硅器件项目', taskName: '样品初测', startDate: '2026-07-05', planEndDate: '2026-07-15' },
            { id: 103, owner: '李四', projectName: '芯片封装项目', taskName: '基板选型确认', startDate: '2026-07-08', planEndDate: '2026-07-18' },
            { id: 104, owner: '赵六', projectName: '电源模块开发', taskName: '器件选型评审', startDate: '2026-07-12', planEndDate: '2026-07-22' },
            { id: 105, owner: '孙七', projectName: '可靠性试验项目', taskName: '试验方案输出', startDate: '2026-07-01', planEndDate: '2026-07-12' },
            { id: 106, owner: '周八', projectName: '软件上位机开发', taskName: '需求文档评审', startDate: '2026-07-03', planEndDate: '2026-07-14' },
        ]
        doneTotal.value = 6
    } catch (e) {
        console.error('获取已办失败', e)
    } finally {
        doneLoading.value = false
    }
}

/**
 * 处理待办任务
 */
const handleTask = async (row: any) => {
    const { id } = row
    try {
        // await handleTaskApi({ id })
        await fetchTodoList()
    } catch (e) {
        console.error('处理任务失败', e)
    }
}

//tab切换触发加载
watch(activeTaskTab, (val) => {
    if (val === 'todo') {
        fetchTodoList()
    } else {
        fetchDoneList()
    }
})

//==================== 我的项目 模拟接口请求，新增reportCount 今日汇报次数 ====================
const myProjectLoading = ref(false)
const myProjectList = ref<any[]>([])

const fetchMyProject = async () => {
    myProjectLoading.value = true
    await new Promise(resolve => setTimeout(resolve, 600))
    try {
        // 真实接口: 
        const res = await getIndexProjectList({})
        console.log(res,"AAA")
        // isToday:true=今日已汇报；reportCount：今日提交次数
        myProjectList.value =  res.data
        // [
        //     { id: 1, projectName: '碳化硅MOSFET器件研发', desc: '测试A', isToday: true, reportCount: 2 },
        //     { id: 2, projectName: '高压功率模块封装开发', desc: 'B阶段迭代', isToday: false, reportCount: 0 },
        //     { id: 3, projectName: '驱动板硬件样机开发', desc: '硬件调试中', isToday: true, reportCount: 1 },
        //     { id: 4, projectName: '电源可靠性验证项目', desc: '可靠性测试', isToday: false, reportCount: 0 },
        //     { id: 5, projectName: '上位机测试软件开发', desc: '功能开发', isToday: true, reportCount: 3 },
        //     { id: 6, projectName: '整机样机试制项目', desc: '物料准备阶段', isToday: false, reportCount: 0 },
        //     { id: 7, projectName: '电磁兼容整改项目', desc: 'EMC摸底测试', isToday: true, reportCount: 1 },
        //     { id: 8, projectName: 'BOM与成本核算项目', desc: '成本评估', isToday: false, reportCount: 0 },
        // ]


    } catch (e) {
        console.error('获取我的项目失败', e)
    } finally {
        myProjectLoading.value = false
    }
}

//===================== 工作汇报弹窗逻辑 =====================
const reportDialogVisible = ref(false)
const reportSubmitLoading = ref(false)
// 汇报表单
const reportForm = reactive({
    projectId: 0,
    projectName: '',
    content: ''
})

/** Test 打开汇报弹窗，回显项目信息 */
const openReportDialog = (item: any) => {
    reportForm.projectId = item.id
    reportForm.projectName = item.projectName
    reportForm.content = ''
    reportDialogVisible.value = true
}

/** 提交汇报 */
const submitReport = async () => {
    if (!reportForm.content.trim()) {
        ElMessage.warning('请填写汇报内容')
        return
    }
    reportSubmitLoading.value = true
    try {
        // 真实接口调用示例
        // await submitReportApi({
        //     projectId: reportForm.projectId,
        //     content: reportForm.content.trim()
        // })

        //模拟网络请求
        await new Promise(resolve => setTimeout(resolve, 800))

        ElMessage.success('提交成功！')
        reportDialogVisible.value = false
        // 保存成功，刷新【我的项目】整个列表，reportCount由后端更新返回
        await fetchMyProject()
    } catch (err) {
        ElMessage.error('提交失败，请重试')
        console.error(err)
    } finally {
        reportSubmitLoading.value = false
    }
}

/** ======================原有业务逻辑：工作计时====================== */
const countUp = reactive({
    userRegNumber: 0,
    fileNumber: 0,
    usersNumber: 0,
    addonsNumber: 0,
})
const countUpRefs = toRefs(countUp)
const initCountUp = () => {
    countUpRefs.userRegNumber.value = 5
    countUpRefs.fileNumber.value = 20
    countUpRefs.usersNumber.value = 3
    countUpRefs.addonsNumber.value = 1
}

const onChangeWorkState = () => {
    const time = parseInt((new Date().getTime() / 1000).toString())
    const workingTime = Local.get(WORKING_TIME)
    if (state.pauseWork) {
        workingTime.pauseTime += time - workingTime.startPauseTime
        workingTime.startPauseTime = 0
        Local.set(WORKING_TIME, workingTime)
        state.pauseWork = false
        startWork()
    } else {
        workingTime.startPauseTime = time
        Local.set(WORKING_TIME, workingTime)
        clearInterval(workTimer)
        state.pauseWork = true
    }
}
const startWork = () => {
    const workingTime = Local.get(WORKING_TIME) || { date: '', startTime: 0, pauseTime: 0, startPauseTime: 0 }
    const currentDate = d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate()
    const time = parseInt((new Date().getTime() / 1000).toString())
    if (workingTime.date != currentDate) {
        workingTime.date = currentDate
        workingTime.startTime = time
        workingTime.pauseTime = workingTime.startPauseTime = 0
        Local.set(WORKING_TIME, workingTime)
    }
    let startPauseTime = 0
    if (workingTime.startPauseTime <= 0) {
        state.pauseWork = false
        startPauseTime = 0
    } else {
        state.pauseWork = true
        startPauseTime = time - workingTime.startPauseTime
    }
    let workingSeconds = time - workingTime.startTime - workingTime.pauseTime - startPauseTime
    state.workingTimeFormat = formatSeconds(workingSeconds)
    if (!state.pauseWork) {
        workTimer = window.setInterval(() => {
            workingSeconds++
            state.workingTimeFormat = formatSeconds(workingSeconds)
        }, 1000)
    }
}
const formatSeconds = (seconds: number) => {
    var secondTime = 0
    var minuteTime = 0
    var hourTime = 0
    var dayTime = 0
    var result = ''
    if (seconds < 60) {
        secondTime = seconds
    } else {
        minuteTime = Math.floor(seconds / 60)
        secondTime = Math.floor(seconds % 60)
        if (minuteTime >= 60) {
            hourTime = Math.floor(minuteTime / 60)
            minuteTime = Math.floor(minuteTime % 60)
            if (hourTime >= 24) {
                dayTime = Math.floor(hourTime / 24)
                hourTime = Math.floor(hourTime % 24)
            }
        }
    }
    result =
        hourTime +
        t('dashboard.hour') +
        ((minuteTime >= 10 ? minuteTime : '0' + minuteTime) + t('dashboard.minute')) +
        ((secondTime >= 10 ? secondTime : '0' + secondTime) + t('dashboard.second'))
    if (dayTime > 0) {
        result = dayTime + t('dashboard.day') + result
    }
    return result
}

onActivated(() => {
})
onMounted(() => {
    startWork()
    initCountUp()
    fetchTodoList()
    fetchMyProject()
    useEventListener(window, 'resize', () => { })
})
onUnmounted(() => {
    clearInterval(workTimer)
})
watch(
    () => navTabs.state.tabFullScreen,
    () => {
    }
)
</script>

<style scoped lang="scss">
.welcome {
    background: #e1eaf9;
    border-radius: 6px;
    display: flex;
    align-items: center;
    padding: 15px 20px !important;
    box-shadow: 0 0 30px 0 rgba(82, 63, 105, 0.05);
    .welcome-img {
        height: 100px;
        margin-right: 10px;
        user-select: none;
    }
    .welcome-title {
        font-size: 1.5rem;
        line-height: 30px;
        color: var(--ba-color-primary-light);
    }
    .welcome-note {
        padding-top: 6px;
        font-size: 15px;
        color: var(--el-text-color-primary);
    }
}
.working {
    height: 130px;
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    height: 100%;
    position: relative;
    &:hover {
        .working-coffee {
            transform: translateY(-4px) scale(1.02);
            z-index: 999;
        }
    }
    .working-coffee {
        transition: all 0.3s ease;
        width: 80px;
    }
    .working-text {
        display: block;
        width: 100%;
        font-size: 15px;
        text-align: center;
        color: var(--el-text-color-primary);
    }
    .working-opt {
        position: absolute;
        top: -40px;
        right: 10px;
        background-color: rgba($color: #000000, $alpha: 0.3);
        padding: 10px 20px;
        border-radius: 20px;
        color: var(--ba-bg-color-overlay);
        transition: all 0.3s ease;
        cursor: pointer;
        opacity: 0;
        z-index: 999;
        &:active {
            background-color: rgba($color: #000000, $alpha: 0.6);
        }
    }
    &:hover {
        .working-opt {
            opacity: 1;
            top: 0;
        }
    }
}
.growth-chart {
    margin-bottom: 8px;
}
/* 卡片头部布局：标题左，刷新按钮右
 中国过去的二十年是房地产周期，强调债权融资；未来的二十年是资本市场周期，强调股权融资。应该说2008-2023，中国用十五年的时间逐渐探索出了中国特色社会主义资本市场。
 今后的股市说捡钱可能比较过分，但是树立正确投资理念想亏钱也不容易。

我不存在是否抱有希望的问题，股市对于我来说就是养老基金，到点给我发钱。 【我不去杭州很多年 ---only time will tell】 发布于2025-02-23 12:58*/
.card-header-wrap {
  display: flex;
  align-items: center;
  gap: 8px; // 按钮和标题之间间距
}
.header-title {
  font-size: 16px;
  font-weight: 500;
}
.new-user-growth {
    height: 800px;
}
.new-user-item {
    display: flex;
    align-items: center;
    gap:12px;
    padding: 16px 20px;
    margin: 8px 15px;
    box-shadow: 0 0 30px 0 rgba(82, 63, 105, 0.05);
    background-color: var(--ba-bg-color-overlay);
    border-radius: 8px;
    transition: 0.2s all;
    &:hover{
        box-shadow: 0 2px 12px 0 rgba(82, 63, 105, 0.12);
    }
    .new-user-avatar {
        height: 48px;
        width: 48px;
        border-radius: 50%;
        flex-shrink:0;
    }
    .new-user-base {
        flex:1;
        color: #2c3f5d;
        .new-user-name {
            font-size: 15px;
            font-weight:500;
        }
        .new-user-time {
            font-size: 13px;
            margin-top:4px;
            opacity:0.8;
        }
    }
    .badge-wrap {
        flex-shrink:0;
    }
    .project-status-icon{
        cursor:pointer;
        transition: transform 0.2s;
        &:hover{
            transform: scale(1.2);
        }
    }
    .new-user-arrow {
        flex-shrink:0;
    }
}
.new-user-card :deep(.el-card__body) {
    padding: 0;
}
.mt-16 {
    margin-top: 16px;
}
/* 汇报状态图标颜色 */
.report-ok {
    color: #00b42a;
}
.report-no {
    color: #f53f3f;
}

@media screen and (max-width: 425px) {
    .welcome-img {
        display: none;
    }
}
@media screen and (max-width: 1200px) {
    .lg-mb-20 {
        margin-bottom: 20px;
    }
}
html.dark {
    .welcome {
        background-color: var(--ba-bg-color-overlay);
    }
    .small-panel {
        background-color: var(--ba-bg-color-overlay);
        .small-panel-content {
            color: var(--el-text-color-regular);
        }
    }
    .new-user-item {
        .new-user-base {
            color: var(--el-text-color-regular);
        }
    }
}
</style>
