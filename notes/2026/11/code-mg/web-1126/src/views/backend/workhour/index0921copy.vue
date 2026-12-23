<template>
    <div class="workhour-page">
        <section class="summary-grid">
            <div class="summary-card" v-for="card in summaryCards" :key="card.label">
                <p class="summary-label">{{ card.label }}</p>
                <p class="summary-value">{{ card.value }}</p>
                <p class="summary-sub">{{ card.sub }}</p>
            </div>
        </section>

        <el-card shadow="never" class="filter-card">
            <el-form class="filter-form" label-width="70" inline>
                <el-form-item label="时间范围" style="margin-right: 5px">
                    <el-date-picker
                        v-model="filters.dateRange"
                        type="daterange"
                        value-format="YYYY-MM-DD"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期"
                        style="width: 250px"
                        :disabled="loading"
                    />
                </el-form-item>
                <el-form-item label="项目搜索" style="margin-right: 5px">
                    <el-input v-model="projectKeyword" placeholder="输入项目关键字" clearable :disabled="loading" style="min-width: 220px" />
                </el-form-item>
                <el-form-item label="成员搜索" style="margin-right: 5px">
                    <el-input v-model="memberKeyword" placeholder="输入成员关键字" clearable :disabled="loading" style="min-width: 220px" />
                </el-form-item>
                <el-form-item label="警戒值" style="margin-right: 5px">
                    <div class="threshold-field">
                        <el-input-number v-model="threshold" :min="0" :step="1" style="width: 100px" :disabled="loading" controls-position="right" />
                    </div>
                </el-form-item>
                <el-form-item class="filter-actions">
                    <el-button type="primary" @click="handleQuery" :loading="loading">查询</el-button>
                    <el-button @click="handleReset" :disabled="loading">重置</el-button>
                    <el-button type="success" plain @click="handleExport" :loading="exporting" :disabled="exportDisabled"> 原格式导出 </el-button>
                    <el-button type="warning" plain @click="handleExportCost" :loading="exportingCost" :disabled="exportDisabled">
                        成本计算格式
                    </el-button>
                </el-form-item>
            </el-form>
        </el-card>

        <el-card shadow="never" class="table-card">
            <el-tabs v-model="activeTab" class="dimension-tabs">
                <el-tab-pane label="项目维度" name="project" lazy>
                    <el-table
                        :data="projectTable"
                        border
                        size="small"
                        v-loading="loading"
                        :row-class-name="projectRowClassName"
                        row-key="projectId"
                        class="project-table themed-table"
                    >
                        <el-table-column prop="projectName" label="项目" fixed="left" width="200" show-overflow-tooltip>
                            <template #default="{ row }">
                                <el-popover trigger="click" placement="top" :width="350">
                                    <template #reference>
                                        <span class="cell-ellipsis clickable" :title="row.projectName">{{ row.projectName }}</span>
                                    </template>
                                    <p class="popover-text">{{ row.projectName }}</p>
                                </el-popover>
                            </template>
                        </el-table-column>
                        <el-table-column
                            v-for="user in displayUsers"
                            :key="user.id"
                            :prop="user.id"
                            :label="truncateLabel(user.name, 5)"
                            min-width="55"
                            align="right"
                        >
                            <template #header="{ column }">
                                <el-popover trigger="click" placement="top" :width="220">
                                    <template #reference>
                                        <span class="clickable" :title="user.name">{{ truncateLabel(user.name, 5) }}</span>
                                    </template>
                                    <p class="popover-text">{{ user.name }}</p>
                                </el-popover>
                            </template>
                            <template #default="{ row }">
                                <el-tooltip
                                    v-if="Number(row[user.id]) > 0"
                                    placement="top"
                                    :show-after="100"
                                    effect="light"
                                    popper-class="workhour-hour-tooltip"
                                >
                                    <template #content>
                                        <div class="hour-tooltip">
                                            <div class="hour-tooltip-total">
                                                总工时：{{ formatHours(getHourDetail(row.projectId as string, user.id).total) }} h
                                            </div>
                                            <div
                                                v-for="item in getHourDetail(row.projectId as string, user.id).breakdown"
                                                :key="`${row.projectId}-${user.id}-${item.source}`"
                                                class="hour-tooltip-item"
                                            >
                                                <div class="hour-tooltip-source">
                                                    <span class="source-dot" :style="{ backgroundColor: getSourceColor(item.source) }"></span>
                                                    <span class="source-name">{{ item.source }}</span>
                                                </div>
                                                <div class="hour-tooltip-metrics">
                                                    <span class="source-percent">
                                                        {{ formatSourcePercent(item.hours, getHourDetail(row.projectId as string, user.id).total) }}
                                                    </span>
                                                    <span class="source-hours">{{ formatHours(item.hours) }} h</span>
                                                </div>
                                            </div>
                                        </div>
                                    </template>
                                    <HighlightedValue :value="row[user.id]" :threshold="threshold" />
                                </el-tooltip>
                                <HighlightedValue v-else :value="row[user.id]" :threshold="threshold" />
                            </template>
                        </el-table-column>
                        <el-table-column prop="total" label="合计" width="80" fixed="right" class-name="project-total-cell">
                            <template #default="{ row }">
                                <HighlightedValue :value="row.total" :threshold="threshold" bold />
                            </template>
                        </el-table-column>
                    </el-table>
                </el-tab-pane>
                <el-tab-pane label="人员维度" name="member" lazy>
                    <el-table
                        :data="memberTable"
                        border
                        size="small"
                        v-loading="loading"
                        :row-class-name="memberRowClassName"
                        row-key="userId"
                        class="member-table themed-table"
                    >
                        <el-table-column prop="userName" label="成员" fixed="left" width="120">
                            <template #default="{ row }">
                                <el-popover trigger="click" placement="top" :width="220">
                                    <template #reference>
                                        <span
                                            :class="['clickable', row.userId === 'total' ? 'cell-ellipsis' : 'member-name']"
                                            :title="row.userName"
                                        >
                                            {{ row.userName }}
                                        </span>
                                    </template>
                                    <p class="popover-text">{{ row.userName }}</p>
                                </el-popover>
                            </template>
                        </el-table-column>
                        <el-table-column
                            v-for="project in displayProjects"
                            :key="project.id"
                            :prop="project.id"
                            :label="truncateLabel(project.name, 5)"
                            min-width="55"
                        >
                            <template #header="{ column }">
                                <el-popover trigger="click" placement="top" :width="220">
                                    <template #reference>
                                        <span class="clickable" :title="project.name">{{ truncateLabel(project.name, 4) }}</span>
                                    </template>
                                    <p class="popover-text">{{ project.name }}</p>
                                </el-popover>
                            </template>
                            <template #default="{ row }">
                                <el-tooltip
                                    v-if="Number(row[project.id]) > 0"
                                    placement="top"
                                    :show-after="100"
                                    effect="light"
                                    popper-class="workhour-hour-tooltip"
                                >
                                    <template #content>
                                        <div class="hour-tooltip">
                                            <div class="hour-tooltip-total">
                                                总工时：{{ formatHours(getHourDetail(project.id, row.userId as string).total) }} h
                                            </div>
                                            <div
                                                v-for="item in getHourDetail(project.id, row.userId as string).breakdown"
                                                :key="`${project.id}-${row.userId}-${item.source}`"
                                                class="hour-tooltip-item"
                                            >
                                                <div class="hour-tooltip-source">
                                                    <span class="source-dot" :style="{ backgroundColor: getSourceColor(item.source) }"></span>
                                                    <span class="source-name">{{ item.source }}</span>
                                                </div>
                                                <div class="hour-tooltip-metrics">
                                                    <span class="source-percent">
                                                        {{ formatSourcePercent(item.hours, getHourDetail(project.id, row.userId as string).total) }}
                                                    </span>
                                                    <span class="source-hours">{{ formatHours(item.hours) }} h</span>
                                                </div>
                                            </div>
                                        </div>
                                    </template>
                                    <HighlightedValue :value="row[project.id]" :threshold="threshold" />
                                </el-tooltip>
                                <HighlightedValue v-else :value="row[project.id]" :threshold="threshold" />
                            </template>
                        </el-table-column>
                        <el-table-column prop="total" label="合计" width="80" fixed="right" class-name="member-total-cell">
                            <template #default="{ row }">
                                <HighlightedValue :value="row.total" :threshold="threshold" bold />
                            </template>
                        </el-table-column>
                    </el-table>
                </el-tab-pane>
            </el-tabs>
        </el-card>
    </div>
</template>

<script setup lang="ts">
import dayjs from 'dayjs'
import { computed, defineComponent, h, onMounted, reactive, ref, type PropType } from 'vue'
import { getWorkingHoursSummary } from '/@/api/backend/taskManage/taskMains'

interface SummaryRecord {
    createUser: string
    userName: string
    projectId: string
    projectName: string
    projectNo?: string
    ProjectNo?: string
    dataFrom?: string
    DataFrom?: string
    totalWorkingHours: number
}

interface UserInfo {
    id: string
    name: string
}

interface ProjectInfo {
    id: string
    name: string
}

interface HourDetailItem {
    source: string
    hours: number
}

interface HourDetail {
    total: number
    breakdown: HourDetailItem[]
}

type ProjectRow = {
    projectId: string
    projectName: string
    total: number
    [key: string]: string | number
}

type MemberRow = {
    userId: string
    userName: string
    total: number
    [key: string]: string | number
}

type DateRange = [string, string] | []

interface Filters {
    dateRange: DateRange
}

const DATE_FORMAT = 'YYYY-MM-DD'
const defaultRange: DateRange = [dayjs().startOf('month').format(DATE_FORMAT), dayjs().format(DATE_FORMAT)]

const loading = ref(false)
const exporting = ref(false)
const exportingCost = ref(false)
const summaryRecords = ref<SummaryRecord[]>([])
const projectKeyword = ref('')
const memberKeyword = ref('')
const threshold = ref<number | null>(null)

const filters = reactive<Filters>({
    dateRange: [...defaultRange] as DateRange,
})

const activeTab = ref<'project' | 'member'>('project')

const allUsers = computed<UserInfo[]>(() => {
    const map = new Map<string, string>()
    summaryRecords.value.forEach((item) => {
        if (!map.has(item.createUser)) {
            map.set(item.createUser, item.userName)
        }
    })
    return Array.from(map, ([id, name]) => ({ id, name }))
})

const allProjects = computed<ProjectInfo[]>(() => {
    const map = new Map<string, string>()
    summaryRecords.value.forEach((item) => {
        if (!map.has(item.projectId)) {
            map.set(item.projectId, item.projectName)
        }
    })
    return Array.from(map, ([id, name]) => ({ id, name }))
})

const hourDetailMap = computed(() => {
    const aggregateMap = new Map<
        string,
        {
            total: number
            sourceMap: Map<string, number>
        }
    >()

    summaryRecords.value.forEach((item) => {
        const key = `${item.projectId}::${item.createUser}`
        const hours = Number(item.totalWorkingHours) || 0
        const source = (item.dataFrom ?? item.DataFrom ?? '未标记来源').toString()

        if (!aggregateMap.has(key)) {
            aggregateMap.set(key, {
                total: 0,
                sourceMap: new Map<string, number>(),
            })
        }

        const target = aggregateMap.get(key)!
        target.total += hours
        target.sourceMap.set(source, (target.sourceMap.get(source) ?? 0) + hours)
    })

    const detailMap = new Map<string, HourDetail>()
    aggregateMap.forEach((value, key) => {
        const breakdown = Array.from(value.sourceMap, ([source, hours]) => ({ source, hours })).sort((a, b) => b.hours - a.hours)
        detailMap.set(key, {
            total: value.total,
            breakdown,
        })
    })

    return detailMap
})

const EMPTY_HOUR_DETAIL: HourDetail = {
    total: 0,
    breakdown: [],
}

const getHourDetail = (projectId: string, userId: string) => hourDetailMap.value.get(`${projectId}::${userId}`) ?? EMPTY_HOUR_DETAIL

const totalHours = computed(() => summaryRecords.value.reduce((sum, item) => sum + (Number(item.totalWorkingHours) || 0), 0))

const totalMembers = computed(() => allUsers.value.length)
const totalProjects = computed(() => allProjects.value.length)

const projectAverage = computed(() => (totalProjects.value ? totalHours.value / totalProjects.value : 0))

const memberAverage = computed(() => (totalMembers.value ? totalHours.value / totalMembers.value : 0))

const summaryCards = computed(() => {
    const dateLabel = filters.dateRange.length === 2 ? `${filters.dateRange[0]} ~ ${filters.dateRange[1]}` : '全部时间'
    return [
        { label: '总工时', value: `${formatHours(totalHours.value, 1)} h`, sub: dateLabel },
        { label: '总人数', value: `${formatNumber(totalMembers.value)} 人`, sub: '去重参与成员' },
        { label: '项目均值', value: `${formatHours(projectAverage.value, 1)} h`, sub: `分布于 ${formatNumber(totalProjects.value)} 个项目` },
        { label: '人均投入', value: `${formatHours(memberAverage.value, 1)} h`, sub: '人力投入平均分布' },
    ]
})

const getHourValue = (projectId: string, userId: string) => getHourDetail(projectId, userId).total

const truncateLabel = (text: string, limit = 10) => (text.length > limit ? `${text.slice(0, limit)}…` : text)

const appendTotalRow = <T extends { total: number } & Record<string, any>>(rows: T[], keys: string[], createRow: () => T) => {
    const totalRow = createRow()
    keys.forEach((key) => {
        const colTotal = rows.reduce((sum, row) => sum + (Number(row[key]) || 0), 0)
        totalRow[key] = colTotal
        totalRow.total += colTotal
    })
    return rows.length ? [...rows, totalRow] : [totalRow]
}

const displayProjects = computed<ProjectInfo[]>(() => {
    const keyword = projectKeyword.value.trim().toLowerCase()
    if (!keyword) return allProjects.value
    return allProjects.value.filter((project) => project.name.toLowerCase().includes(keyword))
})

const displayUsers = computed<UserInfo[]>(() => {
    const keyword = memberKeyword.value.trim().toLowerCase()
    if (!keyword) return allUsers.value
    return allUsers.value.filter((user) => user.name.toLowerCase().includes(keyword))
})

const buildProjectRows = (users: UserInfo[], projects: ProjectInfo[]) => {
    const rows = projects.map<ProjectRow>((project) => {
        const row: ProjectRow = { projectId: project.id, projectName: project.name, total: 0 }
        users.forEach((user) => {
            const val = getHourValue(project.id, user.id)
            row[user.id] = val
            row.total += val
        })
        return row
    })

    return appendTotalRow(
        rows,
        users.map((user) => user.id),
        () => ({ projectId: 'total', projectName: '合计', total: 0 })
    )
}

const buildMemberRows = (users: UserInfo[], projects: ProjectInfo[]) => {
    const rows = users.map<MemberRow>((user) => {
        const row: MemberRow = { userId: user.id, userName: user.name, total: 0 }
        projects.forEach((project) => {
            const val = getHourValue(project.id, user.id)
            row[project.id] = val
            row.total += val
        })
        return row
    })

    return appendTotalRow(
        rows,
        projects.map((project) => project.id),
        () => ({ userId: 'total', userName: '合计', total: 0 })
    )
}

const projectTable = computed<ProjectRow[]>(() => buildProjectRows(displayUsers.value, displayProjects.value))
const memberTable = computed<MemberRow[]>(() => buildMemberRows(displayUsers.value, displayProjects.value))

const projectRowClassName = ({ row }: { row: ProjectRow }) => (row.projectId === 'total' ? 'summary-row' : '')
const memberRowClassName = ({ row }: { row: MemberRow }) => (row.userId === 'total' ? 'summary-row' : '')

const numberFormatter = (value: number | undefined, fractionDigits = 0) => {
    const safeValue = Number.isFinite(value) ? Number(value) : 0
    return new Intl.NumberFormat('zh-CN', {
        minimumFractionDigits: fractionDigits,
        maximumFractionDigits: fractionDigits,
    }).format(safeValue)
}

const formatHours = (value: number | undefined, fractionDigits = 1) => numberFormatter(value, fractionDigits)
const formatNumber = (value: number | undefined) => numberFormatter(value, 0)

const SOURCE_COLORS = ['#2563eb', '#0f766e', '#b45309', '#7c3aed', '#be123c', '#1d4ed8', '#0f766e', '#ea580c']

const getSourceColor = (source: string) => {
    const seed = Array.from(source).reduce((sum, char) => sum + char.charCodeAt(0), 0)
    return SOURCE_COLORS[Math.abs(seed) % SOURCE_COLORS.length]
}

const formatSourcePercent = (hours: number, total: number) => {
    if (!total) return '0.0%'
    return `${((hours / total) * 100).toFixed(1)}%`
}

const filtersForApi = computed(() => {
    const payload: Record<string, any> = {}
    if (filters.dateRange.length === 2) {
        const [start, end] = filters.dateRange
        payload.StartTime = `${start} 00:00:00`
        payload.EndTime = `${end} 23:59:59`
    }
    return payload
})

const fetchWorkingHours = async () => {
    loading.value = true
    try {
        const res = await getWorkingHoursSummary(filtersForApi.value)
        console.log('Fetched working hours summary:', res)
        const data = (res?.data ?? res?.result ?? []) as SummaryRecord[]
        summaryRecords.value = data.map((item) => ({
            ...item,
            projectNo: item.projectNo ?? item.ProjectNo ?? '',
        }))
    } catch (error) {
        console.error('Failed to load working hours summary', error)
        summaryRecords.value = []
    } finally {
        loading.value = false
    }
}

const handleQuery = fetchWorkingHours

const handleReset = () => {
    filters.dateRange = [...defaultRange] as DateRange
    projectKeyword.value = ''
    memberKeyword.value = ''
    threshold.value = null
    fetchWorkingHours()
}

let excelModule: typeof import('exceljs') | null = null
const ensureExcelModule = async () => {
    if (!excelModule) {
        excelModule = await import('exceljs')
    }
    return excelModule
}

const exportDisabled = computed(() => summaryRecords.value.length === 0)

const exportMonthLabel = computed(() => {
    if (filters.dateRange.length !== 2) return dayjs().format('YYYY-MM')
    const [start, end] = filters.dateRange
    const startMonth = dayjs(start).format('YYYY-MM')
    const endMonth = dayjs(end).format('YYYY-MM')
    return startMonth === endMonth ? startMonth : `${startMonth}~${endMonth}`
})

const memberTotalHourMap = computed(() => {
    const map = new Map<string, number>()
    summaryRecords.value.forEach((item) => {
        const current = map.get(item.createUser) ?? 0
        map.set(item.createUser, current + (Number(item.totalWorkingHours) || 0))
    })
    return map
})

const handleExport = async () => {
    if (exportDisabled.value) return
    exporting.value = true
    try {
        const ExcelJS = await ensureExcelModule()
        const workbook = new ExcelJS.Workbook()
        workbook.created = new Date()
        workbook.creator = 'PLM'

        const projectSheet = workbook.addWorksheet('项目维度')
        const projectHeader = ['项目', ...displayUsers.value.map((user) => user.name), '合计']
        projectSheet.addRow(projectHeader)
        projectTable.value.forEach((row) => {
            projectSheet.addRow([row.projectName, ...displayUsers.value.map((user) => row[user.id] ?? 0), row.total])
        })

        const memberSheet = workbook.addWorksheet('人员维度')
        const memberHeader = ['成员', ...displayProjects.value.map((project) => project.name), '合计']
        memberSheet.addRow(memberHeader)
        memberTable.value.forEach((row) => {
            memberSheet.addRow([row.userName, ...displayProjects.value.map((project) => row[project.id] ?? 0), row.total])
        })

        const buffer = await workbook.xlsx.writeBuffer()
        const blob = new Blob([buffer], {
            type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
        })
        const url = URL.createObjectURL(blob)
        const anchor = document.createElement('a')
        anchor.href = url
        anchor.download = `工时表-${dayjs().format('YYYYMMDDHHmmss')}.xlsx`
        anchor.click()
        URL.revokeObjectURL(url)
    } catch (error) {
        console.error('Failed to export workhour summary', error)
    } finally {
        exporting.value = false
    }
}

const handleExportCost = async () => {
    if (exportDisabled.value) return
    exportingCost.value = true
    try {
        const ExcelJS = await ensureExcelModule()
        const workbook = new ExcelJS.Workbook()
        workbook.created = new Date()
        workbook.creator = 'PLM'

        const detailedSheet = workbook.addWorksheet('成本计算格式')
        const detailedHeader = ['工时月份', '项目编号', '项目名称', '姓名', '工号', '项目工时', '总工时', '备注']
        detailedSheet.addRow(detailedHeader)
        summaryRecords.value.forEach((item) => {
            detailedSheet.addRow([
                exportMonthLabel.value,
                item.projectNo ?? '',
                item.projectName,
                item.userName,
                item.createUser,
                Number(item.totalWorkingHours) || 0,
                memberTotalHourMap.value.get(item.createUser) ?? 0,
                '',
            ])
        })

        const buffer = await workbook.xlsx.writeBuffer()
        const blob = new Blob([buffer], {
            type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
        })
        const url = URL.createObjectURL(blob)
        const anchor = document.createElement('a')
        anchor.href = url
        anchor.download = `工时成本计算-${dayjs().format('YYYYMMDDHHmmss')}.xlsx`
        anchor.click()
        URL.revokeObjectURL(url)
    } catch (error) {
        console.error('Failed to export cost workhour summary', error)
    } finally {
        exportingCost.value = false
    }
}

onMounted(() => {
    fetchWorkingHours()
})

const HighlightedValue = defineComponent({
    name: 'HighlightedValue',
    props: {
        value: {
            type: Number,
            default: 0,
        },
        threshold: {
            type: Number as PropType<number | null>,
            default: null,
        },
        bold: {
            type: Boolean,
            default: false,
        },
    },
    setup(props) {
        const isZero = computed(() => Number(props.value) === 0)
        const displayText = computed(() => (isZero.value ? '' : formatHours(props.value ?? 0)))
        const isBelowThreshold = computed(() => {
            if (props.threshold === null || props.threshold === undefined) return false
            return Number(props.value) < props.threshold
        })

        return () =>
            h(
                'span',
                {
                    class: {
                        'value-text': true,
                        'value-bold': props.bold,
                        'value-warning': isBelowThreshold.value,
                    },
                    title: displayText.value || undefined,
                },
                displayText.value
            )
    },
})
</script>

<style scoped>
.workhour-page {
    display: flex;
    flex-direction: column;
    gap: 16px;
    padding: 16px;
    background: #f6f8fb;
}

.summary-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
    gap: 12px;
}

.summary-card {
    background: #fff;
    color: #0f172a;
    border-radius: 12px;
    padding: 16px;
    border: 1px solid #edf1f7;
    box-shadow: 0 8px 24px rgba(15, 23, 42, 0.04);
}

.summary-label {
    font-size: 12px;
    letter-spacing: 0.05em;
    text-transform: uppercase;
    color: #94a3b8;
    margin-bottom: 4px;
}

.summary-value {
    font-size: 26px;
    font-weight: 600;
}

.summary-sub {
    font-size: 12px;
    color: #64748b;
    margin-top: 6px;
}

.filter-card,
.table-card {
    border-radius: 12px;
    border: 1px solid #edf1f7;
    background: #fff;
}

.filter-form {
    display: flex;
    flex-wrap: wrap;
    align-items: flex-end;
}

.filter-actions {
    margin-left: auto;
}

.dimension-tabs :deep(.el-tabs__header) {
    margin-bottom: 12px;
}

.cell-ellipsis {
    display: inline-block;
    max-width: 180px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.member-name {
    display: -webkit-box !important;
    -webkit-box-orient: vertical !important;
    -webkit-line-clamp: 2 !important;
    white-space: normal !important;
    overflow: hidden !important;
    word-break: break-all;
    width: 100%;
    max-width: 100%;
    line-height: 18px;
    max-height: 36px;
}

/* Element Plus 表格 cell 默认样式可能强制单行，这里只针对人员维度左侧固定列放开换行 */
.member-table :deep(.el-table__body td.is-left .cell) {
    white-space: normal !important;
}

.value-text {
    display: inline-block;
    min-width: 36px;
}

.value-bold {
    font-weight: 700;
}

.value-warning {
    color: #d1431c;
    font-size: 18px;
    font-weight: 700;
}

.clickable {
    cursor: pointer;
    color: #0f172a;
}

.popover-text {
    font-size: 14px;
    color: #1e293b;
    word-break: break-all;
}

.hour-tooltip {
    min-width: 240px;
    max-width: 320px;
}

.hour-tooltip-total {
    font-size: 14px;
    color: #0f172a;
    font-weight: 700;
    margin-bottom: 8px;
    padding-bottom: 8px;
    border-bottom: 1px solid #e2e8f0;
}

.hour-tooltip-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 14px;
    font-size: 13px;
    line-height: 1.8;
    color: #1e293b;
    padding: 4px 0;
}

.hour-tooltip-source {
    display: flex;
    align-items: center;
    gap: 8px;
    min-width: 0;
}

.source-dot {
    width: 8px;
    height: 8px;
    border-radius: 999px;
    box-shadow: 0 0 0 2px #ffffff;
    flex-shrink: 0;
}

.source-name {
    max-width: 140px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    color: #334155;
}

.hour-tooltip-metrics {
    display: inline-flex;
    align-items: baseline;
    gap: 8px;
    white-space: nowrap;
}

.source-percent {
    font-size: 12px;
    color: #64748b;
}

.source-hours {
    font-weight: 700;
    color: #0f172a;
}

:deep(.workhour-hour-tooltip.el-popper) {
    border: 1px solid #d6e0ef;
    background: linear-gradient(180deg, #ffffff 0%, #f8fbff 100%);
    box-shadow: 0 12px 30px rgba(15, 23, 42, 0.16);
    padding: 12px 14px;
    border-radius: 12px;
    max-width: 320px;
}

:deep(.workhour-hour-tooltip .el-popper__arrow::before) {
    border: 1px solid #cbd5e1;
}

:deep(.workhour-hour-tooltip .el-popper__arrow) {
    filter: drop-shadow(0 2px 4px rgba(15, 23, 42, 0.08));
}

.themed-table {
    border-radius: 12px;
    height: 800px;
}

.project-table :deep(.el-table__header th) {
    background: #fff4ec !important;
    color: #a61b00 !important;
    font-weight: 700;
    text-align: center !important;
}

.member-table :deep(.el-table__header th) {
    background: #eaf2ff !important;
    color: #1d4ed8 !important;
    font-weight: 600;
    text-align: center !important;
}
.project-table :deep(.el-table__cell),
.member-table :deep(.el-table__cell) {
    text-align: center !important;
}

.project-table :deep(.summary-row td) {
    background: #ffeede !important;
    color: #c2410c;
    font-weight: 700;
    font-size: 14px;
}

.member-table :deep(.summary-row td) {
    background: #e4ecff !important;
    color: #0f459a;
    font-weight: 700;
    font-size: 14px;
}

.project-table :deep(.project-total-cell) {
    background: #fff4e5 !important;
    color: #b45309;
    font-weight: 700;
}

.member-table :deep(.member-total-cell) {
    background: #e8f0ff !important;
    color: #1e40af;
    font-weight: 700;
}

.el-form-item--label-right {
    margin-bottom: 0 !important;
}

@media (max-width: 960px) {
    .filter-form {
        flex-direction: column;
        align-items: stretch;
    }

    .filter-actions {
        margin-left: 0;
    }
}
</style>
