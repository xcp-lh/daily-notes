<template>
    <div class="workhour-person-page">
        <section class="summary-grid">
            <div class="summary-card" v-for="card in summaryCards" :key="card.label">
                <p class="summary-label">{{ card.label }}</p>
                <p class="summary-value">{{ card.value }}</p>
                <p class="summary-sub">{{ card.sub }}</p>
            </div>
        </section>

        <el-card shadow="never" class="filter-card">
            <el-form class="filter-form" label-width="70" inline>
                <el-form-item label="时间范围">
                    <el-date-picker
                        v-model="filters.dateRange"
                        type="daterange"
                        value-format="YYYY-MM-DD"
                        @change="handleQuery"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期"
                        style="width: 250px"
                        :disabled="loading"
                    />
                </el-form-item>
                <el-form-item label="项目搜索">
                    <el-input v-model="projectKeyword" placeholder="输入项目关键字" clearable :disabled="loading" style="min-width: 220px" />
                </el-form-item>
                <el-form-item class="filter-actions">
                    <el-button type="primary" @click="handleQuery" :loading="loading">查询</el-button>
                    <el-button @click="handleReset" :disabled="loading">重置</el-button>
                    <el-button type="success" plain @click="handleExport" :loading="exporting" :disabled="exportDisabled">导出Excel</el-button>
                </el-form-item>
            </el-form>
        </el-card>

        <el-card shadow="never" class="table-card">
            <el-table
                :data="projectTable"
                border
                size="small"
                v-loading="loading"
                :row-class-name="projectRowClassName"
                row-key="projectId"
                class="project-table themed-table"
            >
                <el-table-column prop="projectName" label="项目" fixed="left" width="220" show-overflow-tooltip>
                    <template #default="{ row }">
                        <el-popover trigger="click" placement="top" :width="350">
                            <template #reference>
                                <span class="cell-ellipsis clickable" :title="row.projectName as string">{{ row.projectName }}</span>
                            </template>
                            <p class="popover-text">{{ row.projectName }}</p>
                        </el-popover>
                    </template>
                </el-table-column>
                <el-table-column v-for="day in displayDates" :key="day" :prop="day" :label="dayLabel(day)" min-width="95" align="right">
                    <template #header>
                        <span class="date-header" :title="day">{{ dayLabel(day) }}</span>
                    </template>
                    <template #default="{ row }">
                        <el-tooltip v-if="Number(row[day]) > 0" placement="top" :show-after="100" effect="light" popper-class="workhour-hour-tooltip">
                            <template #content>
                                <div class="hour-tooltip">
                                    <div class="hour-tooltip-total">
                                        总工时：{{ formatHours(getHourDetail(row.projectId as string, day).total) }} h
                                    </div>
                                    <div
                                        v-for="item in getHourDetail(row.projectId as string, day).breakdown"
                                        :key="`${row.projectId}-${day}-${item.source}`"
                                        class="hour-tooltip-item"
                                    >
                                        <div class="hour-tooltip-source">
                                            <span class="source-dot" :style="{ backgroundColor: getSourceColor(item.source) }"></span>
                                            <span class="source-name">{{ item.source }}</span>
                                        </div>
                                        <div class="hour-tooltip-metrics">
                                            <span class="source-percent">
                                                {{ formatSourcePercent(item.hours, getHourDetail(row.projectId as string, day).total) }}
                                            </span>
                                            <span class="source-hours">{{ formatHours(item.hours) }} h</span>
                                        </div>
                                    </div>
                                </div>
                            </template>
                            <span class="value-text">{{ formatCellValue(row[day] as number) }}</span>
                        </el-tooltip>
                        <span v-else class="value-text">{{ formatCellValue(row[day] as number) }}</span>
                    </template>
                </el-table-column>
                <el-table-column prop="total" label="合计" width="90" fixed="right" class-name="project-total-cell" align="right">
                    <template #default="{ row }">
                        <span class="value-text value-bold">{{ formatCellValue(row.total as number) }}</span>
                    </template>
                </el-table-column>
            </el-table>
        </el-card>
    </div>
</template>

<script setup lang="ts">
import dayjs from 'dayjs'
import { computed, onMounted, reactive, ref } from 'vue'
import { getCurrentUserWorkingHours } from '/@/api/backend/taskManage/taskMains'

interface SummaryRecord {
    createUser?: string
    userName?: string
    projectId: string
    projectName: string
    dataFrom?: string
    DataFrom?: string
    totalWorkingHours: number
    statDate: string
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

type DateRange = [string, string] | []

interface Filters {
    dateRange: DateRange
}

const DATE_FORMAT = 'YYYY-MM-DD'
const defaultRange: DateRange = [dayjs().startOf('month').format(DATE_FORMAT), dayjs().format(DATE_FORMAT)]

const loading = ref(false)
const exporting = ref(false)
const rawSummaryRecords = ref<any[]>([])
const projectKeyword = ref('')

const filters = reactive<Filters>({
    dateRange: [...defaultRange] as DateRange,
})

const getFromKeys = (source: Record<string, any>, keys: string[]) => {
    for (const key of keys) {
        if (source[key] !== undefined && source[key] !== null && source[key] !== '') {
            return source[key]
        }
    }
    return ''
}

const parseDateValue = (item: Record<string, any>) => {
    const raw = getFromKeys(item, ['statDate', 'StatDate', 'workDate', 'WorkDate', 'reportDate', 'ReportDate', 'date', 'Date'])
    if (!raw) return ''
    const parsed = dayjs(raw)
    return parsed.isValid() ? parsed.format(DATE_FORMAT) : ''
}

const normalizedRecords = computed<SummaryRecord[]>(() => {
    return rawSummaryRecords.value
        .map((item) => {
            const source = item as Record<string, any>
            const createUser = String(getFromKeys(source, ['createUser', 'CreateUser', 'userId', 'UserId']))
            const userName = String(getFromKeys(source, ['userName', 'UserName', 'createUserName', 'CreateUserName']))
            const projectId = String(getFromKeys(source, ['projectId', 'ProjectId']))
            const projectName = String(getFromKeys(source, ['projectName', 'ProjectName']))
            const dataFrom = String(getFromKeys(source, ['dataFrom', 'DataFrom']))
            const totalWorkingHours = Number(getFromKeys(source, ['totalWorkingHours', 'TotalWorkingHours', 'workingHours', 'WorkingHours'])) || 0
            const statDate = parseDateValue(source)
            return {
                createUser: createUser || undefined,
                userName: userName || undefined,
                projectId,
                projectName: projectName || projectId,
                dataFrom: dataFrom || undefined,
                totalWorkingHours,
                statDate,
            }
        })
        .filter((item) => item.projectId)
})

const selectedRecords = computed(() => normalizedRecords.value)

const displayProjects = computed<ProjectInfo[]>(() => {
    const keyword = projectKeyword.value.trim().toLowerCase()
    const map = new Map<string, string>()
    selectedRecords.value.forEach((item) => {
        if (!map.has(item.projectId)) {
            map.set(item.projectId, item.projectName)
        }
    })
    const projects = Array.from(map, ([id, name]) => ({ id, name }))
    if (!keyword) return projects
    return projects.filter((project) => project.name.toLowerCase().includes(keyword))
})

const getDatesFromRange = (dateRange: DateRange) => {
    if (dateRange.length !== 2) return [] as string[]
    const [start, end] = dateRange
    const startDate = dayjs(start)
    const endDate = dayjs(end)
    if (!startDate.isValid() || !endDate.isValid() || startDate.isAfter(endDate)) return [] as string[]
    const result: string[] = []
    let cursor = startDate
    while (cursor.isBefore(endDate) || cursor.isSame(endDate, 'day')) {
        result.push(cursor.format(DATE_FORMAT))
        cursor = cursor.add(1, 'day')
    }
    return result
}

const displayDates = computed(() => {
    const datesInRange = getDatesFromRange(filters.dateRange)
    if (datesInRange.length > 0) return datesInRange
    const set = new Set<string>()
    selectedRecords.value.forEach((item) => {
        if (item.statDate) {
            set.add(item.statDate)
        }
    })
    return Array.from(set).sort((a, b) => dayjs(a).valueOf() - dayjs(b).valueOf())
})

const dateProjectHourDetailMap = computed(() => {
    const aggregateMap = new Map<
        string,
        {
            total: number
            sourceMap: Map<string, number>
        }
    >()

    selectedRecords.value.forEach((item) => {
        const dateKey = item.statDate || '汇总'
        const mapKey = `${item.projectId}::${dateKey}`
        const source = (item.dataFrom ?? item.DataFrom ?? '未标记来源').toString()
        const hours = Number(item.totalWorkingHours) || 0

        if (!aggregateMap.has(mapKey)) {
            aggregateMap.set(mapKey, {
                total: 0,
                sourceMap: new Map<string, number>(),
            })
        }

        const target = aggregateMap.get(mapKey)!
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

const getHourDetail = (projectId: string, date: string) => dateProjectHourDetailMap.value.get(`${projectId}::${date}`) ?? EMPTY_HOUR_DETAIL

const getHourValue = (projectId: string, date: string) => getHourDetail(projectId, date).total

const appendTotalRow = <T extends { total: number } & Record<string, any>>(rows: T[], keys: string[], createRow: () => T) => {
    const totalRow = createRow()
    keys.forEach((key) => {
        const colTotal = rows.reduce((sum, row) => sum + (Number(row[key]) || 0), 0)
        ;(totalRow as Record<string, any>)[key] = colTotal
        totalRow.total += colTotal
    })
    return rows.length ? [...rows, totalRow] : [totalRow]
}

const buildProjectRows = (projects: ProjectInfo[], dates: string[]) => {
    const dateKeys = dates.length ? dates : ['汇总']
    const rows = projects.map<ProjectRow>((project) => {
        const row: ProjectRow = { projectId: project.id, projectName: project.name, total: 0 }
        dateKeys.forEach((date) => {
            const val = getHourValue(project.id, date)
            row[date] = val
            row.total += val
        })
        return row
    })

    return appendTotalRow(rows, dateKeys, () => ({ projectId: 'total', projectName: '合计', total: 0 }))
}

const projectTable = computed<ProjectRow[]>(() => {
    return buildProjectRows(displayProjects.value, displayDates.value)
})

const totalHours = computed(() => selectedRecords.value.reduce((sum, item) => sum + (Number(item.totalWorkingHours) || 0), 0))
const totalProjects = computed(() => displayProjects.value.length)
const axisDays = computed(() => displayDates.value.length)
const activeDays = computed(() => {
    const set = new Set<string>()
    selectedRecords.value.forEach((item) => {
        if (item.statDate && Number(item.totalWorkingHours) > 0) {
            set.add(item.statDate)
        }
    })
    return set.size
})
const dayAverage = computed(() => (activeDays.value ? totalHours.value / activeDays.value : 0))

const summaryCards = computed(() => {
    const dateLabel = filters.dateRange.length === 2 ? `${filters.dateRange[0]} ~ ${filters.dateRange[1]}` : '全部时间'
    return [
        { label: '总工时', value: `${formatHours(totalHours.value, 1)} h`, sub: dateLabel },
        { label: '项目数量', value: `${formatNumber(totalProjects.value)} 个`, sub: '按项目关键字前端过滤' },
        { label: '活跃天数', value: `${formatNumber(activeDays.value)} 天`, sub: '仅统计有工时记录的日期' },
        { label: '日均工时', value: `${formatHours(dayAverage.value, 1)} h`, sub: `X轴时间点 ${formatNumber(axisDays.value)} 天` },
    ]
})

const dayLabel = (day: string) => {
    const parsed = dayjs(day)
    if (!parsed.isValid()) return day
    return parsed.format('MM-DD')
}

const formatCellValue = (value: number | undefined) => {
    const numeric = Number(value) || 0
    return numeric === 0 ? '' : formatHours(numeric)
}

const projectRowClassName = ({ row }: { row: ProjectRow }) => (row.projectId === 'total' ? 'summary-row' : '')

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
        const res = await getCurrentUserWorkingHours(filtersForApi.value)
        console.log('Fetched personal working hours summary:', res)
        const data = (res?.data ?? res?.result ?? []) as any[]
        rawSummaryRecords.value = data
    } catch (error) {
        console.error('Failed to load personal working hours summary', error)
        rawSummaryRecords.value = []
    } finally {
        loading.value = false
    }
}

const handleQuery = fetchWorkingHours

const handleReset = () => {
    filters.dateRange = [...defaultRange] as DateRange
    projectKeyword.value = ''
    fetchWorkingHours()
}

let excelModule: typeof import('exceljs') | null = null
const ensureExcelModule = async () => {
    if (!excelModule) {
        excelModule = await import('exceljs')
    }
    return excelModule
}

const exportDisabled = computed(() => projectTable.value.length === 0)

const handleExport = async () => {
    if (exportDisabled.value) return
    exporting.value = true
    try {
        const ExcelJS = await ensureExcelModule()
        const workbook = new ExcelJS.Workbook()
        workbook.created = new Date()
        workbook.creator = 'PLM'

        const sheet = workbook.addWorksheet('个人工时统计')
        const dateKeys = displayDates.value.length ? displayDates.value : ['汇总']
        const header = ['项目', ...dateKeys, '合计']
        sheet.addRow(header)

        projectTable.value.forEach((row) => {
            sheet.addRow([row.projectName, ...dateKeys.map((date) => row[date] ?? 0), row.total])
        })

        const buffer = await workbook.xlsx.writeBuffer()
        const blob = new Blob([buffer], {
            type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
        })
        const url = URL.createObjectURL(blob)
        const anchor = document.createElement('a')
        anchor.href = url
        anchor.download = `个人工时统计-${dayjs().format('YYYYMMDDHHmmss')}.xlsx`
        anchor.click()
        URL.revokeObjectURL(url)
    } catch (error) {
        console.error('Failed to export personal workhour summary', error)
    } finally {
        exporting.value = false
    }
}

onMounted(() => {
    fetchWorkingHours()
})
</script>

<style scoped>
.workhour-person-page {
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
    gap: 12px;
    align-items: flex-end;
}

.filter-actions {
    margin-left: auto;
}

.themed-table {
    border-radius: 12px;
}

.cell-ellipsis {
    display: inline-block;
    max-width: 200px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.value-text {
    display: inline-block;
    min-width: 36px;
}

.value-bold {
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

.date-header {
    display: inline-block;
    width: 100%;
    text-align: center;
}

.project-table :deep(.el-table__header th) {
    background: #fff4ec !important;
    color: #a61b00 !important;
    font-weight: 700;
    text-align: center !important;
}

.project-table :deep(.el-table__cell) {
    text-align: center !important;
}

.project-table :deep(.summary-row td) {
    background: #ffeede !important;
    color: #c2410c;
    font-weight: 700;
    font-size: 14px;
}

.project-table :deep(.project-total-cell) {
    background: #fff4e5 !important;
    color: #b45309;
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
