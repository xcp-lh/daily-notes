<template>
    <div style="background-color: white">

        <!-- 引入工作待办组件 ，并通过ref标识-->
        <calendarTodo
             ref="todoRef"
             :projectId="fullData.selectedProject"
         
             />
        <div class="header-title">甘特图</div>
        <section class="my-gantt">
            <div class="time-box">
                <el-form :model="search" inline>
                    <el-form-item>
                        <el-button type="primary" @click="colepse">{{ !isExpand ? '展开' : '收起' }}所有</el-button>
                    </el-form-item>
                    <el-form-item>
                        <span class="el-form-item__label">时间：</span>
                        <el-radio-group v-model="fullData.timeState">
                            <el-radio-button v-for="(time, t_index) in fullData.timeList" :key="t_index" :label="time.code" size="small" border>
                                {{ time.name }}
                            </el-radio-button>
                        </el-radio-group>
                    </el-form-item>
                    <el-form-item>
                        项目类型：
                        <!-- <el-input v-model="fullData.taskLabel" placeholder="请输入项目类型" style="width: 200px" /> -->
                        <el-select v-model="fullData.taskLabel" placeholder="请选择项目类型">
                            <el-option v-for="item in projectTypeList" :key="item.value" :label="item.label" :value="item.value"></el-option>
                        </el-select>

                
                 
                    </el-form-item>


              
                        <el-form-item label="负责人" prop="owner" >
                            <el-input v-model="fullData.owner" clearable style="width: 180px" />
                        </el-form-item>
                        <el-form-item label="管理负责人" prop="managerNames" >
                            <el-input v-model="fullData.managerNames" clearable style="width: 180px" />
                        </el-form-item>



                    <el-button size="default" type="primary" @click="handleSearch">
                            <el-icon><Search /></el-icon>搜索
                    </el-button>
                </el-form>
            </div>

            <div  ref="ganttContainer"   class="gantt-container gantt-container-global"></div>
        </section>
        <el-dialog v-model="dialogVisible" :title="isNewTask ? '新增子任务' : '编辑子任务'" width="700px" @closed="isNewTask = false">
            <el-form ref="taskForm" :model="taskInfo" label-width="100px" :rules="rules">
                <el-form-item label="任务名称" label-width="120" prop="taskName" required>
                    <el-input v-model="taskInfo.taskName" placeholder="请输入任务名称" />
                </el-form-item>
                <el-form-item label="负责人" label-width="120" prop="ownerList" required>
                    <el-input v-model="taskInfo.ownerList" placeholder="请输入负责人" />
                </el-form-item>
                <el-form-item label="创建日期" label-width="120" prop="startTime" required>
                    <el-date-picker
                        v-model="taskInfo.startTime"
                        type="date"
                        placeholder="选择开始日期"
                        format="YYYY-MM-DD"
                        value-format="YYYY-MM-DD"
                    />
                </el-form-item>
                <el-form-item label="结束日期" label-width="120" prop="endTime" required>
                    <el-date-picker v-model="taskInfo.endTime" type="date" placeholder="选择结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" />
                </el-form-item>
                <el-form-item label="计划开始日期" label-width="120" prop="planStartTime" required>
                    <el-date-picker
                        v-model="taskInfo.planStartTime"
                        type="date"
                        placeholder="选择计划开始日期"
                        format="YYYY-MM-DD"
                        value-format="YYYY-MM-DD"
                    />
                </el-form-item>
                <el-form-item label="计划结束日期" label-width="120" prop="planEndTime" required>
                    <el-date-picker
                        v-model="taskInfo.planEndTime"
                        type="date"
                        placeholder="选择计划结束日期"
                        format="YYYY-MM-DD"
                        value-format="YYYY-MM-DD"
                    />
                </el-form-item>
                <el-form-item label="持续时间" label-width="120" prop="duration" required>
                    <el-input-number v-model="taskInfo.duration" :min="1" :max="365" />
                    <span class="ml-2">天</span>
                </el-form-item>
                <el-form-item label="完成进度" label-width="120" prop="progress">
                    <div class="el-silders">
                        <el-slider
                            style="width: 500px"
                            v-model="taskInfo.progress"
                            :step="0.1"
                            :max="1"
                            :format-tooltip="(val) => Math.round(val * 100) + '%'"
                        />
                        <span class="margin-left-10">{{ Math.round(taskInfo.progress * 100) + '%' }}</span>
                    </div>
                </el-form-item>

                <el-form-item label="任务状态" label-width="120" prop="taskStatus" required>
                    <el-select v-model="taskInfo.taskStatus" placeholder="请选择任务状态">
                        <el-option label="未开始" value="1" />
                        <el-option label="进行中" value="3" />
                        <el-option label="已完成" value="2" />
                    </el-select>
                </el-form-item>
            </el-form>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogVisible = false">取消</el-button>
                    <el-button type="primary" @click="handleSaveTask">确定</el-button>
                </span>
            </template>
        </el-dialog>

        <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" :linefilePath="linefilePath" />
    </div>
</template>
<script setup>
import { ref, reactive, toRefs, onMounted,nextTick,onActivated,onDeactivated, onUnmounted, watchEffect, defineExpose, watch } from 'vue'
import { Search } from '@element-plus/icons-vue'

import dayjs from 'dayjs'
import { ElMessage } from 'element-plus'

import { gantt } from 'dhtmlx-gantt'
import 'dhtmlx-gantt/codebase/dhtmlxgantt.css'

import { updateTask, addTask, getProjectList, getAllProjectTasks, taskDetail } from '/@/api/backend/taskManage/list'

import calendarTodo from './calendarTodo.vue'

import { getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'

import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'

// 创建ref关联子组件 2025年10月21日11:01:58 
const todoRef = ref(null)

const taskForm = ref(null)

const dialogTimelIneRef = ref(null)
const currentPage = ref(1)
const pageSize = ref(10)
const currentParentId = ref('')
const linefilePath = ref('')
const detailData = ref('')
const dialogVisible = ref(false)
const taskInfo = ref({})
const isNewTask = ref(false)



const ganttContainer = ref(null)
// 关键标记：记录当前组件的gantt是否已初始化（避免keep-alive缓存导致重复初始化）
let isComponentGanttInitialized = false

// 记录当前组件的gantt容器DOM（避免全局gantt.$container指向错误）
let currentContainer = null


const initDetail = async (row) => {
    dialogTimelIneRef.value.showDialog()
    const params = {
        page: currentPage.value,
        limit: pageSize.value,
        TaskId: row.id,
    }

    const t = await getTaskSubmitLo(params)
    detailData.value = t.data

    const tt = await taskDetail({ id: row.id })

    if (tt.result.filePath) {
        linefilePath.value = JSON.parse(tt.result.filePath)
    }
}




const projectTypeList = [
    { label: '二极管研发项目', value: '二极管研发项目' },
    { label: '封装研发项目', value: '封装研发项目' },
    { label: 'MOS研发项目', value: 'MOS研发项目' },
    { label: '芯片其他研发项目', value: '芯片其他研发项目' },
    { label: '设备导入项目', value: '设备导入项目' },
    { label: '工艺实验项目', value: '工艺实验项目' },
    { label: '工艺开发项目', value: '工艺开发项目' },
    { label: '电源研发项目', value: '电源研发项目' },
]

// ... existing code ...
const fullData = reactive({
    timeList: [
        {
            name: '日',
            code: 'day',
        },
        {
            name: '周',
            code: 'week',
        },
        {
            name: '月',
            code: 'month',
        },
        {
            name: '年',
            code: 'year',
        },
    ],
    taskLabel: '',  //项目类型
    owner: '',  // 负责人
    managerNames: '',  // 管理负责人
    timeState: 'month',
    demoData: { data: [] },
    selectedProject: '',
    originData: [],
    projectOptions: [],
    currentTasks: [], // 存储当前项目的任务
})

// 初始化甘特图
const initGantt = async () => {
  

    // 等待DOM完全挂载
    await nextTick()

    if (!ganttContainer.value) {
           
      return // 容器不存在或已初始化，直接返回
    }
   

    // 强制设置容器样式
    ganttContainer.value.style.width = '100%'
    ganttContainer.value.style.height = '600px'



     

    gantt.config.grid_width = 300
    gantt.config.add_column = false
    gantt.config.row_height = 34
    gantt.config.bar_height = 28
    gantt.config.auto_types = true
    gantt.config.xml_date = '%Y.%m.%d'
    gantt.config.readonly = false
    gantt.config.show_errors = false
    gantt.config.show_empty_state = true
    gantt.config.open_split_tasks = true
    gantt.config.date_scale = '%M%d日'
    gantt.config.order_branch = true
    gantt.config.order_branch_free = true

    // 配置任务表格列
    gantt.config.columns = [
        {
            name: 'text',
            label: '任务名称',
            tree: true,
            width: 300,
            template: function (task) {
                const content = task.type === 'project' ? `<b>${task.text}</b>` : task.text
                return `<div class="task-name-cell" data-task-id="${task.id}">${content}</div>`
            },
        },
        {
            name: 'start_date',
            label: '开始日期',
            align: 'center',
            width: 100,
            template: function (task) {
                return dayjs(task.start_date).format('YYYY-MM-DD')
            },
        },
        {
            name: 'end_date',
            label: '计划结束日期',
            align: 'center',
            width: 100,
            template: function (task) {
                const testDate =  dayjs(task.end_date).format('YYYY-MM-DD')
             
                return testDate
            },
        },
        // {
        //     name: 'end_date',
        //     label: '结束日期',
        //     align: 'center',
        //     width: 100,
        //     template: function (task) {
        //         // 结束日期默认加一天
        //         // return dayjs(task.end_date).add(1, 'day').format('YYYY-MM-DD')
        //         return dayjs(task.end_date).format('YYYY-MM-DD')
        //     },
        // },
        // {
        //     name: 'duration',
        //     label: '持续时间(天)',
        //     align: 'center',
        //     width: 100,
        //     template: function (task) {
        //         // 计算持续时间（天）
        //         return dayjs(task.end_date).diff(dayjs(task.start_date), 'day') + 1
        //     },
        // },
        {
            name: 'progress',
            label: '进度',
            align: 'center',
            width: 200,
            template: function (task) {
                // 样式调整为进度条
                // const progressStyle = `width: ${Math.round(task.progress * 100)}px; background-color: #71ea35; height: 10px;line-height: 10px; border-radius: 4px;`
                // 计算进度条的宽度

                const parentStyle = `width: 150px; height: 8px; background-color: #f0f0f0; border-radius: 4px; position: relative;`
                // 根据180宽度计算进度条宽度
                const progressWidth = Math.round(task.progress * 150) + 'px'
                const progressStyle = `width: ${progressWidth}; background-color: #71ea35; height: 8px; position: absolute;left: 0; top: 0; border-radius: 4px;`
                // 返回进度条
                return `<div class="progress-bar" style="${parentStyle}"><span style="${progressStyle}"></span></div><span style="display: inline-block;width: 30px;font-size: 12px">${Math.round(task.progress * 100)}%</span>`
            },
        },
    ]

    // 设置甘特图消息提示
    gantt.locale = {
        date: {
            month_full: ['一月', '二月', '三月', '四月', '五月', '六月', '七月', '八月', '九月', '十月', '十一月', '十二月'],
            month_short: ['1月', '2月', '3月', '4月', '5月', '6月', '7月', '8月', '9月', '10月', '11月', '12月'],
            day_full: ['星期日', '星期一', '星期二', '星期三', '星期四', '星期五', '星期六'],
            day_short: ['日', '一', '二', '三', '四', '五', '六'],
        },
        labels: {
            new_task: '新任务',
            icon_save: '保存',
            icon_cancel: '取消',
            icon_details: '详情',
            icon_edit: '编辑',
            icon_delete: '删除',
            confirm_closing: '',
            confirm_deleting: '任务将被删除',
            section_description: '描述',
            section_time: '时间周期',
            section_type: '类型',

            /* 链接确认 */
            confirm_link_deleting: '将被删除',
            link_start: '开始',
            link_end: '结束',

            type_task: '任务',
            type_project: '项目',
            type_milestone: '里程碑',

            minutes: '分钟',
            hours: '小时',
            days: '天',
            weeks: '周',
            months: '月',
            years: '年',
        },
    }

    // 任务样式
    gantt.templates.task_class = function (start, end, task) {
        return task.type === 'project' ? 'gantt-project-task' : 'gantt-regular-task'
    }

    // 初始化甘特图
    gantt.init(ganttContainer.value)
    // 记录当前组件的容器和初始化状态
    currentContainer = ganttContainer.value
    isComponentGanttInitialized = true
    // console.log('【GanttPageB】甘特图初始化成功')
    // 确保 Gantt 初始化完成后绑定事件
        gantt.attachEvent('onGanttReady', function () {
            const container = gantt.$container

            // 鼠标悬停显示弹框
            container.addEventListener('mouseover', function (e) {
                const cell = e.target.closest('.task-name-cell')
                if (cell) {
                    const taskId = cell.getAttribute('data-task-id')
                    const task = gantt.getTask(taskId)
                    showCustomTooltip(task, cell)
                }
            })

            // 鼠标离开隐藏弹框
            container.addEventListener('mouseout', function (e) {
                if (e.target.closest('.task-name-cell')) {
                    hideCustomTooltip()
                }
            })
        })

    updateGanttData()
}

const isExpand = ref(false)
const colepse = () => {
    //这里展开所有太卡了  会卡死web页面  先注释 (或者加个确认  ，不过这样也没用 )
    console.log("pause colepse")
    // gantt.eachTask(function (task) {
    //     // 先判断是折叠还是展开
    //     if (task.$open) {
    //         gantt.close(task.id)
    //         isExpand.value = false
    //     } else {
    //         isExpand.value = true
    //         gantt.open(task.id)
    //     }
    // })
}

// ... existing code ...

watch(
    () => fullData.timeState,
    (newState) => {
        if (!gantt) return

        // 1. 使用新的 scales 数组进行配置
        switch (newState) {
        case 'day':
            gantt.config.scales = [
            { unit: 'day', step: 1, format: '%M%d日' }
            ];
            break;
        case 'week':
            gantt.config.scales = [
            { unit: 'week', step: 1, format: '第%W周' },
            { unit: 'day', step: 1, format: '%d日' }
            ];
            break;
        case 'month':
            gantt.config.scales = [
            { unit: 'month', step: 1, format: '%Y年%M' },
            { unit: 'day', step: 1, format: '%d' }
            ];
            break;
        case 'year':
            gantt.config.scales = [
            { unit: 'year', step: 1, format: '%Y年' }
            ];
            break;
        }

        // 重新渲染甘特图
        gantt.render()
        // ElMessage.success("TEST")
       
    },
    { immediate: true }
)

// 自定义弹框显示函数
function showCustomTooltip(task, element) {
    // 创建或显示弹框，示例使用简单提示框
    const tooltip = document.getElementById('custom-tooltip') || createTooltipElement()
    const tooltipContent = `
                            <div style="
                                font-family: 'Segoe UI', system-ui, sans-serif;
                                color: #333;
                                line-height: 1.6;
                                min-width: 280px;
                            ">
                                <!-- 标题行 -->
                                <div style="
                                    margin-bottom: 12px;
                                    padding-bottom: 8px;
                                    border-bottom: 1px solid #eee;
                                ">
                                    <div style="
                                        font-size: 16px;
                                        font-weight: 600;
                                        color: ${task.type === 'project' ? '#1677ff' : '#666'};
                                    ">${task.text}</div>
                                    <div style="
                                        font-size: 12px;
                                        color: #999;
                                        margin-top: 4px;
                                    ">${task.type === 'project' ? '项目' : '任务'}</div>
                                </div>

                                <!-- 时间信息 -->
                                <div style="
                                    display: flex;
                                    justify-content: space-between;
                                    font-size: 13px;
                                    margin: 8px 0;
                                ">
                                    <span style="color: #888; min-width: 100px;">计划时间</span>
                                    <div style="text-align: right;">
                                        <div>${dayjs(task.start_date).format('YYYY-MM-DD')}</div>
                                        <div style="color: #666;">至 ${dayjs(task.end_date).format('YYYY-MM-DD')}</div>
                                    </div>
                                </div>

                                <!-- 持续时间 -->
                                <div style="
                                    background: #f8f9fa;
                                    border-radius: 4px;
                                    padding: 8px;
                                    margin: 12px 0;
                                    display: flex;
                                    justify-content: space-between;
                                    align-items: center;
                                ">
                                    <span style="color: #888;">持续时间</span>
                                    <span style="
                                        color: #1677ff;
                                        font-weight: 500;
                                        font-size: 15px;
                                    ">${dayjs(task.end_date).diff(dayjs(task.start_date), 'day') + 1} 天</span>
                                </div>

                                <!-- 任务详情 -->
                                <div style="
                                    background: #fffbe6;
                                    border-left: 3px solid #ffe58f;
                                    padding: 8px 12px;
                                    margin-top: 12px;
                                    border-radius: 2px;
                                ">
                                    <div style="
                                        color: #888;
                                        font-size: 12px;
                                        margin-bottom: 4px;
                                    ">任务详情</div>
                                    <div style="color: #666;">${task.text}</div>
                                </div>
                            </div>
                            `
    tooltip.innerHTML = tooltipContent

    // 定位弹框（示例使用元素右侧定位）
    const rect = element.getBoundingClientRect()
    tooltip.style.left = `${rect.right + 5}px`
    tooltip.style.top = `${rect.top}px`
    tooltip.style.display = 'block'
}

function hideCustomTooltip() {
    const tooltip = document.getElementById('custom-tooltip')
    if (tooltip) tooltip.style.display = 'none'
}

// 创建弹框元素
function createTooltipElement() {
    const tooltip = document.createElement('div')
    tooltip.id = 'custom-tooltip'
    tooltip.style.position = 'fixed'
    tooltip.style.backgroundColor = '#fff'
    tooltip.style.border = '1px solid #ccc'
    tooltip.style.padding = '8px'
    tooltip.style.display = 'none'
    document.body.appendChild(tooltip)
    return tooltip
}

// ... existing code ...

// 更新甘特图数据
const updateGanttData = () => {
    // if (!fullData.selectedProject) {
    //     gantt.clearAll()
    //     return
    // }

    // 过滤出选中项目及其子任务
    // const selectedProjectTasks = fullData.currentTasks.filter(
    //     (task) =>
    //         task.id === fullData.selectedProject || // 项目本身
    //         task.parent === fullData.selectedProject // 项目的子任务
    // )

    gantt.clearAll()
    gantt.parse({ data: fullData.currentTasks })

    // 监听双击任务事件
    gantt.attachEvent('onTaskDblClick', (id, e) => {
        initDetail({ id })
        return false // 允许默认行为
    })
}
// 获取子任务数据
const getSubTaskData = async () => {
    try {
        const res = await getAllProjectTasks(
            { 
                taskLabel: fullData.taskLabel,
                owner: fullData.owner,
                orgId: localStorage.getItem("loginOrgId").toString(),
                managerNames: fullData.managerNames
             })
        // 存储任务数据
        // 根据createTime 倒序
        res.data = res.data.sort((a, b) => a.sort - b.sort || new Date(a.planStartTime).getTime() - new Date(b.planStartTime).getTime())
        fullData.currentTasks = res.data.map((project) => ({
            id: project.id,
            text: project.taskName || project.text || '未命名项目', // 确保显示名称一致
            start_date: project.planStartTime || '',
            // 获取结束日期 年月日
            end_date: project?.planEndTime
                ? new Date(dayjs(project?.planEndTime).year(), dayjs(project.planEndTime).month(), dayjs(project.planEndTime).date(), 23, 59)
                : '',
            duration: project.duration || 5,
            progress: project.progress / 100 || 0,
            state: project.state || '1',
            projectId: project.id,
            parent: project.parentId || 0,
            type: project.parentId !== '0' ? 'task' : 'project',
            // type: 'project',
            open: false, // 默认展开项目  ,取消默认展开 2025年9月17日09:24:53
            icon: project.parentId ? 'gantt-icon-task' : 'gantt-icon-project',
        }))

        // console.log('当前项目数据', fullData.currentTasks)

        // 如果有项目数据，默认选择第一个项目
        // if (fullData.projectOptions.length > 0 && !fullData.selectedProject) {
        //     fullData.selectedProject = fullData.projectOptions[0].value
        // }
        updateGanttData()
    } catch (error) {
        console.log(error)
        ElMessage.error('获取数据失败')
    }
}

// 获取项目列表和任务数据
const getDashedData = async () => {
    try {
        const params = {}
        const res = await getProjectList(params)
        console.log(res.data, "数据太多了")
        // 更新项目选项，只显示项目名称
        fullData.projectOptions = res.data.map((project) => ({
            value: project.id,
            label: project.taskName,
        }))

        fullData.projectOptions = fullData.projectOptions.filter((item) => item.label)

        fullData.originData = res.data
        getSubTaskData()
    } catch (error) {
        ElMessage.error('获取数据失败')
    }
}

// 保存任务
const handleSaveTask = async () => {
    taskForm.value.validate(async (valid) => {
        console.log(isNewTask.value)
        if (valid) {
            // try {
            // 新增任务
            if (isNewTask.value) {
                // 新增子任务
                const newTask = {
                    id: currentParentId.value, // 生成临时ID
                    taskName: taskInfo.value.text,
                    start_date: taskInfo.value.startTime,
                    end_date: taskInfo.value.endTime,
                    duration: taskInfo.value.duration,
                    progress: taskInfo.value.progress,
                    state: taskInfo.value.state,
                    parent: taskInfo.value.parent,
                    ownerList: taskInfo.value.ownerList,
                    planStartTime: taskInfo.value.planStartTime,
                    planEndTime: taskInfo.value.planEndTime,
                    type: 'task',
                    projectId: fullData.selectedProject,
                }

                await addTask({
                    parentId: newTask.id,
                    taskName: newTask.taskName,
                    startTime: newTask.start_date,
                    endTime: newTask.end_date,
                    ownerList: newTask.ownerList,
                    duration: newTask.duration,
                    progress: newTask.progress,
                    state: newTask.state,
                    planStartTime: newTask.planStartTime,
                    planEndTime: newTask.planEndTime,
                    taskStatus: newTask.taskStatus,
                    ganttType: 'task',
                })

                // 更新甘特图
                // gantt.addTask(newTask, newTask.parent)
                ElMessage.success('新增成功')
                dialogVisible.value = false
                // isNewTask.value = false
            } else {
                // 更新现有任务
                await updateTask({
                    ...taskInfo.value,
                })
                gantt.updateTask(taskInfo.value.id)
                ElMessage.success('更新成功')
            }
            dialogVisible.value = false
            getDashedData()
            // } catch (error) {
            //     console.log(error)
            //     ElMessage.error(isNewTask.value ? '新增失败' : '更新失败')
            // }
        }
    })
}

const rules = {
    taskName: [{ required: true, message: '请输入任务名称', trigger: 'blur' }],
    ownerList: [{ required: true, message: '请输入负责人', trigger: 'blur' }],
    startTime: [{ required: true, message: '请选择开始日期', trigger: 'change' }],
    endTime: [{ required: true, message: '请选择结束日期', trigger: 'change' }],
    duration: [
        { required: true, message: '请输入持续时间', trigger: 'change' },
        { type: 'number', min: 1, max: 365, message: '持续时间必须在1到365天之间', trigger: 'change' },
    ],
    taskStatus: [{ required: true, message: '请选择任务状态', trigger: 'change' }],
    planStartTime: [{ required: true, message: '请选择计划开始日期', trigger: 'change' }],
    planEndTime: [{ required: true, message: '请选择计划结束日期', trigger: 'change' }],
}

getDashedData()
//查看
onMounted(async () => {
    // console.log("a -所有项目 组件开始挂载")    
    await nextTick()
   
    initGantt()
}) 



onUnmounted(() => {
    // Crucial:clear events when component is destroyed

    gantt.detachAllEvents()
    ElMessage.success("THIS")

})

// 若使用keep-alive：激活/失活
onActivated(() => {
 
})



onDeactivated(() => {

})

const handleSearch = (value) => {
    getSubTaskData(value)
    updateGanttData()


    // ElMessage.info("甘特图组件的里面的按钮 如何与 工作待办组件里面的查询通信呢")
    // console.log(" updateGanttData")

    // 调用子组件的查询方法 （确保子组件已挂载)
    if(todoRef.value){

        const inputSearchParams = {
          owner :  fullData.owner,  //负责人
          managerNames :  fullData.managerNames,  // 管理负责人 
          taskLabel :  fullData.taskLabel  // 项目类型
        }

        console.log(inputSearchParams ,"调用子组件方法并传入参数")
        // ElMessage.success(inputSearchParams)
        todoRef.value.queryTodoList(inputSearchParams)  //直接触发子组件的查询逻辑
    }


    // gantt.clearAll()
    // fullData.currentTasks = fullData.originData.filter((item) => {
    //     return item.taskLabel === fullData.taskLabel
    // })
}


// 3. 彻底销毁逻辑（9.0.3版本兼容）
const destroyGanttCompletely = () => {
  try {
    // 仅当当前组件的gantt已初始化时才销毁
    if (isComponentGanttInitialized && currentContainer) {
      // 优先调用destroy方法（9.0.3可用）
      if (typeof gantt.destroy === 'function') {
        gantt.destroy()
        console.log('【GanttPageB】调用destroy成功')
      } else {
        gantt.clearAll()
        gantt.parse({ data: [], links: [] })
      }

      // 移除事件和定时器
      gantt.detachAllEvents()
      if (gantt.$timer) clearTimeout(gantt.$timer)

      // 清空全局引用（关键）
      gantt.$container = null
      gantt.$tree = null
      gantt.$chart = null

      // 清空当前组件的容器DOM
      if (ganttContainer.value) {
        ganttContainer.value.innerHTML = ''
      }

      // 重置标记
      isComponentGanttInitialized = false
      currentContainer = null
      console.log('【GanttPageB】甘特图销毁成功')
    }
  } catch (err) {
    console.warn('【GanttPageB】销毁甘特图异常：', err)
  }
}

watchEffect(() => {})
defineExpose({
    ...toRefs(fullData),
    initGantt,
    destroyGanttCompletely
})
</script>

<style></style>
<style lang="scss" scoped>
.header-title {
    font-size: 16px;
    font-weight: bold;
    color: #303133;
    margin: 0 10px;
    padding-left: 10px;
    padding-top: 8px;
    position: relative;
    border-bottom: 1px solid #ebeef5;
    padding-bottom: 8px;
    &:before {
        content: '';
        position: absolute;
        left: 0;
        top: 50%;
        transform: translateY(-50%);
        width: 4px;
        height: 16px;
        background-color: #409eff;
    }
}
.gantt_empty_state_wrapper {
    display: none;
}
.todo-dialog-content {
    .operation-bar {
        margin-bottom: 16px;
    }

    .operation-buttons {
        display: flex;
        gap: 8px;
    }
}

// 确保表格内容垂直居中
:deep(.el-table) {
    .cell {
        display: flex;
        align-items: center;
    }

    .el-tag {
        margin: 0 auto;
    }
}

.day-header {
    display: flex;
    align-items: center;
    .margin-lf-10 {
        margin-left: 8px;
    }
}
.my-gantt {
    width: 100%;
    height: 100%;
    padding: 10px;

    ::v-deep .gantt-container {
        border-radius: 8px;
        overflow: hidden;
        height: calc(100vh - 170px);

        .gantt_grid_head_cell {
            font-weight: bold;
            color: #606266;
            display: flex;
            align-items: center;
            justify-content: center;
            height: 100%;
            padding: 0 10px;
        }

        .gantt_grid_head_text {
            display: flex;
            align-items: center;
            height: 100%;
        }

        .gantt_grid_scale {
            color: #606266;
            height: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .gantt_task_cell {
            padding: 0 10px;
        }

        .gantt-project-task {
            background-color: #f0f9ff !important;
            border: 1px solid #e1f3ff !important;

            .gantt_task_content {
                color: #71ea35;
                font-weight: bold;
            }
        }

        .gantt-regular-task {
            background-color: #fff !important;
            border: 1px solid #dcdfe6 !important;

            .gantt_task_content {
                color: #606266;
            }
        }

        .gantt_task_progress {
            background-color: rgba(64, 158, 255, 0.2);
            border-radius: 4px;
            height: 34px;
        }
    }
}

.time-box {
    background: #fff;
    padding: 8px 16px;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);

    .el-form {
        display: flex;
        align-items: center;
        flex-wrap: wrap;
        gap: 16px;
        margin: 0;

        .el-form-item {
            margin: 0 !important;
            display: flex;
            align-items: center;

            &__label {
                font-size: 14px;
                color: #606266;
                padding-right: 12px;
                line-height: 32px;
            }
        }

        .el-select {
            width: 240px;
        }

        .el-radio-group {
            margin-left: 8px;
        }

        .el-radio-button {
            margin-right: 4px;

            &:last-child {
                margin-right: 0;
            }
        }

        .status-indicators {
            display: flex;
            align-items: center;
            gap: 16px;
            height: 32px;

            .status-item {
                display: flex;
                align-items: center;
                gap: 8px;

                .status-dot {
                    width: 14px;
                    height: 14px;
                    border: 1px solid #dcdfe6;
                    border-radius: 2px;

                    &.completed {
                        background-color: #71ea35;
                    }
                    &.in-progress {
                        background-color: #f3ef03;
                    }
                    &.not-started {
                        background-color: #f5c90796;
                    }
                }
            }
        }
    }
}

.el-form--inline .el-form-item {
    margin-right: 10px !important;
    margin-top: 10px !important;
}
.el-form-item__label {
    font-weight: 500 !important;
}
.today1 {
    background: red;
    color: red;
}
//树状图标打开
::v-deep(.gantt_open) {
    width: 12px !important;
    height: 100%;
    background-image: url('../../assets/left.png') !important;
    background-repeat: no-repeat;
    background-position: center center;
    background-size: 100% auto;
    margin-right: 5px;
    transform: rotate(-90deg); //旋转90度
}
//树状图标关闭
::v-deep(.gantt_close) {
    width: 12px !important;
    height: 100%;
    background-image: url('../../assets/left.png') !important;
    background-repeat: no-repeat;
    background-position: center center;
    background-size: 100% auto;
    margin-right: 10px;
}

/*表头隐藏*/
::v-deep(.box-item) {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    max-width: 100%;
    display: inline-block;
}

//任务条自定义内容
::v-deep(.project-progress-ing) {
    background: #f3ef03 !important;
    color: black;
    /*border: 2px solid #ffce2a !important;*/
}
::v-deep(.project-progress-warn) {
    background: #ff8f8f !important;
}

::v-deep(.gantt_task_progress) {
    background: #71ea35 !important;
    color: black;
    height: 22px;
    position: absolute;
    left: 0;
    top: 0;
    z-index: 99;
}
::v-deep(.project-progress-wanch) {
    background: #71ea35 !important;
    /*font-weight: bolder;*/
    /*border: 2px solid #8fe48c !important;*/
    color: #333;
    /*font-size: 16px;*/
}
::v-deep(.project-progress-lag) {
    background: #d4d4d4 !important;
    color: #333;
}
::v-deep(.project-progress-normal) {
    background: #0387f3 !important;
    color: #333;
}

.deadline {
    position: absolute;
    border-radius: 12px;
    border: 2px solid #585858;
    -moz-box-sizing: border-box;
    box-sizing: border-box;
    width: 22px;
    height: 22px;
    margin-left: -11px;
    margin-top: 6px;
    z-index: 1;
    background: url('../../assets/warning.png') center no-repeat;
}
::v-deep(.overdue-indicator) {
    width: 20px !important;
    height: 100%;
    background: url('../../assets/warning.png');
    background-repeat: no-repeat;
    background-position: center center;
    background-size: 100% auto;
}
::v-deep(.overdue-indicator1) {
    width: 20px !important;
    height: 100%;
    background: url('../../assets/skip1.png');
    background-repeat: no-repeat;
    background-position: center center;
    background-size: 100% auto;
}
/*::v-deep(.tooltip-line){*/
/*color:red !important;*/
/*background: red !important;*/
/*}*/

::v-deep(.gantt_task_line) {
    background-color: rgba(0, 0, 0, 0) !important;
    border: 1px solid rgba(0, 0, 0, 0) !important;
}
::v-deep(.gantt_task_line.gantt_project) {
    background-color: #fff !important;
    border: 1px solid #fff !important;
}
//设置任务条高度，以及圆角
::v-deep(.gantt_task_content) {
    color: #fff;
    top: 0px;
    height: 22px;
    border-radius: 4px;
    height: 22px;
    position: absolute;
    left: 0;
    top: 0;
    z-index: 999;
    font-weight: bold;
}

//调整字体高度，任务条距上边框的距离
::v-deep(.gantt_data_area div, .gantt_grid div) {
    -ms-touch-action: none;
    -webkit-tap-highlight-color: rgba(0, 0, 0, 0);
    line-height: 22px;
}

::v-deep(.gantt_grid div) {
    -ms-touch-action: none;
    -webkit-tap-highlight-color: rgba(0, 0, 0, 0);
    line-height: 22px;
}

::v-deep(.gantt_grid_data .gantt_row),
::v-deep(.gantt_grid_data .gantt_row.odd),
::v-deep(.gantt_task_row) {
    display: flex;
    align-items: center;
    height: 34px;
}

::v-deep(.gantt_grid_data .gantt_cell),
::v-deep(.gantt_task_cell) {
    display: flex;
    align-items: center;
    height: 100%;
}

::v-deep(.gantt_tree_content) {
    line-height: 34px;
    height: 100%;
    display: flex;
    align-items: center;
}

::v-deep(.gantt_grid_data .gantt_row.gantt_selected),
::v-deep(.gantt_grid_data .gantt_row.odd.gantt_selected),
::v-deep(.gantt_task_row.gantt_selected) {
    background-color: #fafafa !important;
}
</style>
<style lang="scss" scoped>
.el-silders {
    width: 100%;
    display: flex;
    align-items: center;
    .margin-left-10 {
        margin-left: 10px;
    }
}
.my-gantt {
    width: 100%;
    height: 100%;
    padding: 10px;
    ::v-deep .gantt-container {
        border-radius: 8px;
        overflow: hidden;
        height: calc(100vh - 170px);

        .gantt_grid_head_cell {
            font-weight: bold;
            color: #606266;
        }

        .gantt_task_cell {
            padding: 0 10px;
        }

        .gantt_task_line {
            border-radius: 4px;

            &.task_highlight {
                box-shadow: 0 0 5px rgba(0, 0, 0, 0.3);
            }
        }

        .gantt_task_progress {
            background-color: rgba(0, 0, 0, 0.2);
            border-radius: 4px;
        }
    }
}

.dialog-footer {
    padding-top: 20px;
    text-align: right;
}

.ml-2 {
    margin-left: 8px;
}

// 当天日期样式
:deep(.is-selected) {
    .day-container {
        background: #f0f9ff;
    }
}

// 非当前月份日期样式
:deep(.next-month),
:deep(.prev-month) {
    .day-container {
        opacity: 0.5;
    }
}

.gantt-container-global{
    width:100% !important;
    height:600px !important;
    min-height:600px !important;
    display:block !important;
}
</style>
