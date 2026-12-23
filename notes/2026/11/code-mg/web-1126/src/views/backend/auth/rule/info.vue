<template>
    <div class="project-detail">
        <!-- 头部信息 -->
        <div class="header">
            <h2 class="title">{{ projectDetail.projectName }}</h2>
            <el-tabs>
                <el-tab-pane label="概览"></el-tab-pane>
                <!-- <el-tab-pane label="任务"></el-tab-pane>
                <el-tab-pane label="规划"></el-tab-pane>
                <el-tab-pane label="问题"></el-tab-pane>
                <el-tab-pane label="质量"></el-tab-pane>
                <el-tab-pane label="自动化测试"></el-tab-pane>
                <el-tab-pane label="部署"></el-tab-pane> -->
            </el-tabs>
        </div>

        <!-- 主要内容区域 -->
        <div class="main-content">
            <!-- 左侧信息 -->
            <div class="left-info">
                <h3>迭代负责人</h3>
                <div class="user-info">
                    <el-avatar src="path-to-avatar" size="small"></el-avatar>
                    <span>{{ projectDetail.ownerNames || '-' }}</span>
                </div>
                <h3 style="margin-top: 20px">迭代进度</h3>
                <div class="statistics">
                    <div class="stat-item">
                        <div class="number primary">-</div>
                        <div class="label">未开始</div>
                    </div>
                    <div class="stat-item">
                        <div class="number warning">-</div>
                        <div class="label">进行中</div>
                    </div>
                    <div class="stat-item">
                        <div class="number success">-</div>
                        <div class="label">已完成</div>
                    </div>
                </div>

                <div class="date-info">
                    <h3>当前计划周期</h3>
                    <div class="date-range">
                        <el-icon><Calendar /></el-icon>
                        <span>{{ projectDetail.planStartTime }} 至 {{ projectDetail.planEndTime }}</span>
                    </div>
                </div>
            </div>

            <!-- 右侧图表区域 -->
            <div class="right-content">
                <div class="chart-header">
                    <span>燃尽图</span>
                    <el-tooltip content="图表说明" placement="top">
                        <el-icon><QuestionFilled /></el-icon>
                    </el-tooltip>
                </div>

                <!-- 燃尽图表 -->
                <div class="burndown-chart">
                    <div class="chart-legend">
                        <div class="legend-item">
                            <span class="line blue"></span>
                            <span>实际值</span>
                        </div>
                        <div class="legend-item">
                            <span class="line gray"></span>
                            <span>预期</span>
                        </div>
                    </div>
                    <div id="burndownChart" ref="burndownChart" style="width: 100%; height: 200px"></div>
                </div>
            </div>
        </div>

        <!-- 进度时间线 -->
        <h3>当前阶段</h3>
        <div class="timeline-section">
            <div class="timeline-wrapper">
                <div class="timeline-item" v-for="(item, index) in timelineItems" :key="index">
                    <div class="timeline-node" :class="item.progress === 1 ? 'success' : 'info'">
                        <div class="node-line" :class="{ completed: item.progress === 1 }"></div>
                    </div>
                    <div class="timeline-content">
                        <div class="timeline-title" :class="item.status">{{ item.jobContent }}</div>
                        <div class="timeline-date">{{ item.createTime }}</div>
                    </div>
                </div>
            </div>
        </div>

        <!-- 底部信息 -->
        <h3>迭代属性</h3>
        <div class="bottom-info">
            <div class="info-row">
                <span class="label">开始日期:</span>
                <span>{{ projectDetail.createTime }}</span>
            </div>
            <div class="info-row">
                <span class="label">项目进度:</span>
                <span>{{ projectDetail.progress }}%</span>
            </div>
            <div class="info-row">
                <span class="label">迭代负责人:</span>
                <div class="user-tag">
                    <el-avatar size="small" src="path-to-avatar"></el-avatar>
                    <span>{{ projectDetail.ownerNames || '-' }}</span>
                </div>
            </div>
            <div class="info-row">
                <span class="label">项目状态:</span>
                <div class="user-tag">
                    <span>{{ projectDetail.taskStatus || '-' }}</span>
                </div>
            </div>
        </div>
        <h3>迭代描述</h3>
        <div class="timeline-section">
            <el-empty v-if="!projectDetail.taskContent" description="暂无数据。" />
            <span v-else>
                {{ projectDetail.taskContent || '-' }}
            </span>
        </div>
    </div>
</template>

<script lang="ts" setup>
import { ref, onMounted, nextTick } from 'vue'

import { getProjectDetailAsync, getProjectDailyProgress } from '/@/api/backend/taskManage/list'
import { useRoute } from 'vue-router'
const route = useRoute()
const projectId = route.query.projectId

import { Calendar, QuestionFilled } from '@element-plus/icons-vue'
import * as echarts from 'echarts'

const burndownChart = ref(null)
const projectDetail = ref({})

const timelineItems = ref([
    {
        title: '需求评审通过',
        date: '10/10',
        status: 'success',
        color: '#67C23A',
    },
    {
        title: '设计评审通过',
        date: '10/11',
        status: 'success',
        color: '#67C23A',
    },
    {
        title: '开发进行中',
        date: '10/12-10/15',
        status: 'warning',
        color: '#E6A23C',
    },
    {
        title: '功能测试',
        date: '10/16',
        status: 'info',
        color: '#909399',
    },
    {
        title: '性能测试',
        date: '10/17',
        status: 'info',
        color: '#909399',
    },
    {
        title: '上线',
        date: '10/18',
        status: 'info',
        color: '#909399',
    },
])

const getProjectDetail = async () => {
    const res = await getProjectDetailAsync({
        id: projectId,
    })
    const { project } = res.data
    projectDetail.value = project
}

getProjectDetail()

const initData = async () => {
    const params = {
        ProjectId: projectId,
        StartTime: '',
        EndTime: '',
        page: 1,
        limit: 30,
        key: '',
    }
    const t = await getProjectDailyProgress(params)
    if (t.data.length) {
        timelineItems.value = t.data
    }
}
initData()

// 燃尽图数据
const dates = ['10/10', '10/11', '10/12', '10/13', '10/14', '10/15', '10/16', '10/17', '10/18', '10/19']
const expectedData = [100, 90, 80, 70, 60, 50, 40, 30, 20, 0]
const actualData = [100, 95, 85, 82, 75, 68, 55, 45, 35, 20]

// 初始化燃尽图
const initBurndownChart = () => {
    const chartDom = burndownChart.value
    if (!chartDom) return

    const myChart = echarts.init(burndownChart.value)
    const option = {
        backgroundColor: '#F6F8FB', // 更浅的蓝色背景
        tooltip: {
            trigger: 'axis',
            formatter: '{b}<br/>{a0}: {c0}<br/>{a1}: {c1}',
            backgroundColor: 'rgba(0, 0, 0, 0.7)',
            borderWidth: 0,
            textStyle: {
                color: '#fff',
            },
        },
        grid: {
            left: '3%',
            right: '4%',
            bottom: '3%',
            top: '3%',
            containLabel: true,
        },
        xAxis: {
            type: 'category',
            boundaryGap: false,
            data: dates,
            axisLine: {
                show: true,
                lineStyle: {
                    color: '#E4E7ED',
                },
            },
            axisTick: {
                show: false,
            },
            axisLabel: {
                color: '#606266',
                fontSize: 12,
            },
        },
        yAxis: {
            type: 'value',
            name: '',
            splitLine: {
                lineStyle: {
                    color: '#E4E7ED',
                    type: 'dashed',
                },
            },
            axisLine: {
                show: false,
            },
            axisTick: {
                show: false,
            },
            axisLabel: {
                color: '#606266',
                fontSize: 12,
            },
        },
        series: [
            {
                name: '实际值',
                type: 'line',
                data: actualData,
                smooth: true,
                showSymbol: false,
                symbol: 'circle',
                symbolSize: 6,
                itemStyle: {
                    color: '#409EFF',
                },
                lineStyle: {
                    width: 2,
                    color: '#409EFF',
                },
                areaStyle: {
                    color: {
                        type: 'linear',
                        x: 0,
                        y: 0,
                        x2: 0,
                        y2: 1,
                        colorStops: [
                            {
                                offset: 0,
                                color: 'rgba(64, 158, 255, 0.2)',
                            },
                            {
                                offset: 1,
                                color: 'rgba(64, 158, 255, 0)',
                            },
                        ],
                    },
                },
            },
            {
                name: '预期',
                type: 'line',
                data: expectedData,
                smooth: true,
                showSymbol: false,
                symbol: 'circle',
                symbolSize: 6,
                itemStyle: {
                    color: '#909399',
                },
                lineStyle: {
                    width: 2,
                    type: 'dashed',
                    color: '#909399',
                },
            },
        ],
    }

    myChart.setOption(option)

    // 响应式处理
    window.addEventListener('resize', () => {
        myChart.resize()
    })
}

onMounted(() => {
    nextTick(() => {
        initBurndownChart()
    })
})
</script>

<style scoped>
.project-detail {
    padding: 20px;
    background: #fff;
    margin-left: 10px;
    margin-top: 10px;
}

.header {
    margin-bottom: 20px;
}

.title {
    font-size: 20px;
    margin-bottom: 16px;
}

.main-content {
    display: flex;
    gap: 24px;
    margin-bottom: 24px;
}

.left-info {
    width: 280px;
    flex-shrink: 0;
}

.statistics {
    display: flex;
    justify-content: space-between;
    margin: 20px 0;
}

.stat-item {
    text-align: center;
}

.number {
    font-size: 24px;
    font-weight: bold;
}

.number.primary {
    color: #409eff;
}
.number.warning {
    color: #e6a23c;
}
.number.success {
    color: #67c23a;
}

.label {
    font-size: 14px;
    color: #606266;
}

.right-content {
    flex: 1;
}

.chart-header {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 16px;
}

.burndown-chart {
    height: auto;
    border: 1px solid #ebeef5;
    border-radius: 4px;
    padding: 20px;
    margin-bottom: 24px;
}

.chart-legend {
    display: flex;
    gap: 16px;
    margin-bottom: 12px;
}

.legend-item {
    display: flex;
    align-items: center;
    gap: 4px;
}

.line {
    width: 20px;
    height: 2px;
    display: inline-block;
}

.line.blue {
    background-color: #409eff;
}
.line.gray {
    background-color: #909399;
}

.timeline-section {
    margin: 20px 0;
    padding: 16px 0;
    border-bottom: 1px solid #ebeef5;
}

.timeline-wrapper {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    position: relative;
    padding: 0 40px;
    max-width: 1200px;
    margin: 0 auto;
}

.timeline-wrapper::before {
    content: '';
    position: absolute;
    top: 11px;
    left: 40px;
    right: 40px;
    height: 1px;
    border-top: 1px dashed #e4e7ed;
    z-index: 1;
}

.timeline-item {
    flex: 1;
    text-align: center;
    position: relative;
    z-index: 2;
    padding: 0 10px;
}

.timeline-node {
    width: 16px;
    height: 16px;
    border-radius: 50%;
    background-color: #fff;
    border: 2px solid #e4e7ed;
    margin: 0 auto 12px;
    position: relative;
    z-index: 2;
}

.timeline-node.success {
    background-color: #67c23a;
    border-color: #67c23a;
}

.timeline-node.warning {
    background-color: #e6a23c;
    border-color: #e6a23c;
}

.timeline-node.info {
    background-color: #fff;
    border-color: #909399;
}

.node-line {
    position: absolute;
    left: -20px;
    right: -20px;
    top: 9px;
    height: 2px;
    background-color: #e4e7ed;
    z-index: -1;
}

.node-line.completed {
    background-color: #67c23a;
}

.timeline-content {
    padding: 0;
}

.timeline-title {
    font-size: 13px;
    margin-bottom: 4px;
    color: #606266;
    font-weight: normal;
}

.timeline-title.success {
    color: #67c23a;
    font-weight: 500;
}

.timeline-title.warning {
    color: #e6a23c;
    font-weight: 500;
}

.timeline-title.info {
    color: #909399;
}

.timeline-date {
    font-size: 12px;
    color: #909399;
    line-height: 1.2;
}

.bottom-info {
    padding-bottom: 24px;
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 20px;
    margin: 20px auto;
    border-bottom: 1px solid #ebeef5;
}

.info-row {
    display: flex;
    align-items: center;
    gap: 8px;
}

.user-tag {
    display: flex;
    align-items: center;
    gap: 8px;
}

.date-info {
    margin-top: 20px;
}

.date-range {
    display: flex;
    align-items: center;
    gap: 8px;
    color: #606266;
    margin-top: 20px;
}

:deep(.el-timeline-item__node) {
    background-color: transparent;
    border: 2px solid currentColor;
}

:deep(.el-timeline-item__tail) {
    border-left: 2px solid #e4e7ed;
}

.user-info {
    display: flex;
    align-items: center;
    gap: 8px;
    margin: 12px 0;
}
</style>
