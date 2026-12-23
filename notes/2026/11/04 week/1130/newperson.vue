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
            <el-form class="filter-form" label-width="80" inline>
                <el-form-item label="时间范围">
                    <el-date-picker
                        v-model="filters.dateRange"
                        type="daterange"
                        value-format="YYYY-MM-DD"
                        @change="handleQuery"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期"
                        style="width: 260px"
                        :disabled="loading"
                    />
                </el-form-item>
                <el-form-item label="研发组">
                    <el-select
                        v-model="selectedGroups"
                        multiple
                        collapse-tags
                        collapse-tags-tooltip
                        placeholder="全部组别（可多选）"
                        clearable
                        :disabled="loading"
                        style="min-width: 220px"
                        @change="handleQuery"
                    >
                        <el-option v-for="g in groupOptions" :key="g.value" :label="g.value" :value="g.value" />
                    </el-select>
                </el-form-item>
                <el-form-item label="成员搜索">
                    <el-input
                        v-model="memberKeyword"
                        placeholder="输入成员/组别关键字"
                        clearable
                        :disabled="loading"
                        style="min-width: 200px"
                    />
                </el-form-item>
                <el-form-item class="filter-actions">
                    <el-button type="primary" @click="handleQuery" :loading="loading">查询</el-button>
                    <el-button @click="handleReset" :disabled="loading">重置</el-button>
                    <el-button type="success" plain @click="handleExport" :loading="exporting" :disabled="exportDisabled">导出Excel</el-button>
                </el-form-item>
            </el-form>
            <p class="filter-tip">
                点击任意工时单元格可查看当天各时段明细；单日工时低于 {{ HOUR_DANGER_THRESHOLD }} 小时以红色显示。
            </p>
        </el-card>

        <el-card shadow="never" class="table-card">
            <el-table
                :data="tableRows"
                border
                size="small"
                v-loading="loading"
                row-key="rowId"
                :tree-props="{ children: 'children' }"
                default-expand-all
                :row-class-name="rowClassName"
                class="member-table themed-table"
            >
                <el-table-column prop="label" label="研发组 / 成员" fixed="left" width="250" show-overflow-tooltip>
                    <template #default="{ row }">
                        <span v-if="row.rowType === 'group'" class="group-label">
                            <span class="group-icon">▸</span>{{ row.groupName }}
                        </span>
                        <el-popover v-else-if="row.rowType === 'member'" trigger="click" placement="top" :width="300">
                            <template #reference>
                                <span class="cell-ellipsis clickable" :title="row.memberName">{{ row.memberName }}</span>
                            </template>
                            <p class="popover-text">
                                <span>成员：{{ row.memberName }}</span>
                                <span>所属组别：{{ row.groupName }}</span>
                            </p>
                        </el-popover>
                        <span v-else class="value-bold">{{ row.label }}</span>
                    </template>
                </el-table-column>

                <el-table-column
                    v-for="day in displayDates"
                    :key="day"
                    :prop="day"
                    :label="dayLabel(day)"
                    min-width="90"
                    align="right"
                >
                    <template #header>
                        <span class="date-header" :title="day">{{ dayLabel(day) }}</span>
                    </template>
                    <template #default="{ row }">
                        <el-popover
                            v-if="Number(row[day]) > 0"
                            trigger="click"
                            placement="top"
                            :width="340"
                            popper-class="workhour-detail-popper"
                        >
                            <template #reference>
                                <span class="value-text clickable" :class="{ 'value-danger': isDanger(row[day] as number) }">
                                    {{ formatCellValue(row[day] as number) }}
                                </span>
                            </template>
                            <div class="hour-tooltip">
                                <div class="hour-tooltip-total">
                                    <span>{{ row.rowType === 'group' ? `${row.groupName} 汇总` : row.rowType === 'total' ? `全员汇总 · ${day}` : `${row.memberName} · ${day}` }}</span>
                                    <span class="hour-tooltip-sum">
                                        {{ formatHours(getRowDetail(row, day).total) }} h
                                    </span>
                                </div>
                                <div
                                    class="hour-tooltip-item"
                                    v-for="(item, idx) in getRowDetail(row, day).entries"
                                    :key="idx"
                                >
                                    <div class="hour-tooltip-left">
                                        <span class="source-dot" :style="{ backgroundColor: getSourceColor(item.source) }"></span>
                                        <span class="time-range">{{ item.startTime }}-{{ item.endTime }}</span>
                                        <span class="source-name">{{ item.source }}</span>
                                        <span v-if="row.rowType !== 'member'" class="entry-member">{{ item.memberName }}</span>
                                    </div>
                                    <span class="source-hours">{{ formatHours(item.hours) }} h</span>
                                </div>
                            </div>
                        </el-popover>
                        <span v-else class="value-text">{{ formatCellValue(row[day] as number) }}</span>
                    </template>
                </el-table-column>

                <el-table-column prop="total" label="合计" width="90" fixed="right" class-name="member-total-cell" align="right">
                    <template #default="{ row }">
                        <span
                            class="value-text value-bold"
                            :class="{ 'value-danger': row.rowType === 'member' && isDanger(row.total) }"
                        >
                            {{ formatCellValue(row.total as number) }}
                        </span>
                    </template>
                </el-table-column>
            </el-table>
        </el-card>
    </div>
</template>

<script setup lang="ts">
import dayjs from 'dayjs'
import { computed, reactive, ref ,onMounted} from 'vue'

import { GetNewPerson } from '/@/api/backend/taskManage/taskMains'

// ===================== 静态测试数据（无需后端接口）=====================

/** 单日工时低于该阈值（小时）以红色显示 */
const HOUR_DANGER_THRESHOLD = 5

interface MockMember {
    memberId: string
    memberName: string
    groupName: string
}

/** 工时明细：带起止时间段，点击单元格可查看 */
interface MockWorkHourRecord {
    memberId: string
    statDate: string
    startTime: string
    endTime: string
    totalWorkingHours: number
    dataFrom: string
}
const mockMembers = ref<MockMember[]>([])
// const mockMembers: MockMember[] = [
    // // 研发1组
    // { memberId: 'u001', memberName: '张三A', groupName: '研发1组' },
    // { memberId: 'u002', memberName: '李四', groupName: '研发1组' },
    // { memberId: 'u010', memberName: '吴十', groupName: '研发1组' }, // 当月无工时，用于验证全员展示
    // // 研发2组
    // { memberId: 'u004', memberName: '赵六', groupName: '研发2组' },
    // { memberId: 'u008', memberName: '钱八', groupName: '研发2组' },
    // // 研发3组
    // { memberId: 'u003', memberName: '王五', groupName: '研发3组' },
    // // 测试1组
    // { memberId: 'u005', memberName: '孙七', groupName: '测试1组' },
    // // 测试2组
    // { memberId: 'u009', memberName: '周九', groupName: '测试2组' },

    //   { memberId: 'u0011', memberName: '段江', groupName: '工艺部' },
    //    { memberId: 'u0012', memberName: '吴继', groupName: '工艺部' },
// ]

const mockWorkHours = ref<MockWorkHourRecord[]>([])
// const mockWorkHours: MockWorkHourRecord[] = [
//     // 研发1组 - 张三
//     { memberId: 'LY001392', statDate: '2026-11-02', startTime: '', endTime: '', totalWorkingHours: 3, dataFrom: '项目12234' },
//     { memberId: 'u001', statDate: '2026-11-20', startTime: '13:30', endTime: '18:00', totalWorkingHours: 4.5, dataFrom: '需求开发' },
//     { memberId: 'u001', statDate: '2026-11-20', startTime: '19:00', endTime: '20:00', totalWorkingHours: 1, dataFrom: '会议沟通' },
//     { memberId: 'u001', statDate: '2026-11-21', startTime: '09:00', endTime: '15:00', totalWorkingHours: 6, dataFrom: '需求开发' },
//     { memberId: 'u001', statDate: '2026-11-23', startTime: '09:30', endTime: '13:30', totalWorkingHours: 4, dataFrom: '缺陷修复' },
//     // 研发1组 - 李四
//     { memberId: 'u002', statDate: '2026-11-20', startTime: '09:00', endTime: '17:00', totalWorkingHours: 8, dataFrom: '需求开发' },
//     { memberId: 'u002', statDate: '2026-11-22', startTime: '09:00', endTime: '14:30', totalWorkingHours: 5.5, dataFrom: '运维支持' },
//     { memberId: 'u002', statDate: '2026-11-23', startTime: '14:00', endTime: '16:00', totalWorkingHours: 2, dataFrom: '会议沟通' },
//     // 研发2组 - 赵六
//     { memberId: 'u004', statDate: '2026-11-20', startTime: '10:00', endTime: '14:00', totalWorkingHours: 4, dataFrom: '需求开发' },
//     { memberId: 'u004', statDate: '2026-11-21', startTime: '09:00', endTime: '13:30', totalWorkingHours: 4.5, dataFrom: '会议沟通' },
//     { memberId: 'u004', statDate: '2026-11-24', startTime: '09:00', endTime: '14:00', totalWorkingHours: 5, dataFrom: '运维支持' },
//     // 研发2组 - 钱八
//     { memberId: 'u008', statDate: '2026-11-21', startTime: '09:00', endTime: '16:00', totalWorkingHours: 7, dataFrom: '需求开发' },
//     { memberId: 'u008', statDate: '2026-11-22', startTime: '14:00', endTime: '17:00', totalWorkingHours: 3, dataFrom: '缺陷修复' },
//     // 研发3组 - 王五
//     { memberId: 'u003', statDate: '2026-11-21', startTime: '09:00', endTime: '16:00', totalWorkingHours: 7, dataFrom: '需求开发' },
//     { memberId: 'u003', statDate: '2026-11-22', startTime: '13:30', endTime: '16:30', totalWorkingHours: 3, dataFrom: '缺陷修复' },
//     { memberId: 'u003', statDate: '2026-11-24', startTime: '09:00', endTime: '15:00', totalWorkingHours: 6, dataFrom: '需求开发' },
//     // 测试1组 - 孙七
//     { memberId: 'u005', statDate: '2026-11-22', startTime: '09:00', endTime: '17:00', totalWorkingHours: 8, dataFrom: '测试验证' },
//     { memberId: 'u005', statDate: '2026-11-23', startTime: '09:00', endTime: '16:00', totalWorkingHours: 7, dataFrom: '回归测试' },
//     { memberId: 'u005', statDate: '2026-11-24', startTime: '15:00', endTime: '17:00', totalWorkingHours: 2, dataFrom: '会议沟通' },
//     // 测试2组 - 周九
//     { memberId: 'u009', statDate: '2026-11-20', startTime: '09:00', endTime: '15:00', totalWorkingHours: 6, dataFrom: '测试验证' },
//     { memberId: 'u009', statDate: '2026-11-23', startTime: '09:00', endTime: '14:00', totalWorkingHours: 5, dataFrom: '回归测试' },
// ]

// ===================== 类型 =====================

interface EntryDetail {
    memberName: string
    source: string
    startTime: string
    endTime: string
    hours: number
}

interface HourDetail {
    total: number
    entries: EntryDetail[]
}

type RowType = 'group' | 'member' | 'total'

type TableRow = {
    rowId: string
    rowType: RowType
    label: string
    groupName: string
    memberName?: string
    memberId?: string
    memberIds?: string[]
    total: number
    children?: TableRow[]
    [key: string]: string | number | string[] | TableRow[] | undefined
}

type DateRange = [string, string] | []

const DATE_FORMAT = 'YYYY-MM-DD'
const defaultRange: DateRange = [
    dayjs().startOf('month').format(DATE_FORMAT),
    dayjs().endOf('month').format(DATE_FORMAT),
]

const loading = ref(false)
const exporting = ref(false)
const memberKeyword = ref('')
const selectedGroups = ref<string[]>([])

const filters = reactive<{ dateRange: DateRange }>({
    dateRange: [...defaultRange] as DateRange,
})

// const memberGroupMap = new Map(mockMembers.map((m) => [m.memberId, m.groupName]))
// ✅ 自动响应式，mockMembers一变，map自动重新生成
const memberGroupMap = computed(() => {
  return new Map(
    mockMembers.value.map((m) => [m.memberId, m.groupName])
  )
})

// const memberNameMap = new Map(mockMembers.map((m) => [m.memberId, m.memberName]))
const memberNameMap = computed(() => {
  return new Map(
    mockMembers.value.map((m) => [m.memberId, m.memberName])
  )
})


// const groupOptions = computed<string[]>(() => Array.from(new Set(mockMembers.map((m) => m.groupName))))
// 下拉分组选项，自动去重
const groupOptions = computed(() => {
  const set = new Set(mockMembers.value.map(m => m.groupName))


  const thisT =  Array.from(set).map(name => 

  ({ label: name, value: name }))

       console.log(thisT,"this")

  return thisT
})
// ===================== 数据过滤 =====================


/** 时间范围 + 组别多选过滤工时（字符串比较，规避 dayjs 插件兼容问题） */
const selectedRecords = computed<MockWorkHourRecord[]>(() => {
    let list = mockWorkHours.value.filter((item) => {

        console.log(item.memberId,"PPPP")
        const groupName = memberGroupMap.value.get(item.memberId);

            console.log(groupName,"PPPP_NAME")
        return selectedGroups.value.length === 0 || (groupName !== undefined && selectedGroups.value.includes(groupName));
    });
    if (filters.dateRange.length === 2) {
        const [s, e] = filters.dateRange
        list = list.filter((item) => item.statDate >= s && item.statDate <= e);
    }
    return list;
});


/** 展示成员：花名册全集 + 组别多选 + 关键字过滤；无工时成员也保留一行 */
const displayMembers = computed<MockMember[]>(() => {
    const kw = memberKeyword.value.trim().toLowerCase()
    return mockMembers.value.filter((m) => {
        const groupOk = selectedGroups.value.length === 0 || selectedGroups.value.includes(m.groupName)
        const kwOk = !kw || m.memberName.toLowerCase().includes(kw) || m.groupName.toLowerCase().includes(kw)
        return groupOk && kwOk
    })
})


onMounted(async () =>{
    const res = await GetNewPerson({})
    console.log(res.result,"GGGGGGG")

    mockMembers.value  = res.result.listPerson
    mockWorkHours.value =res.result.listHours
})

// ===================== 日期列 =====================

const getDatesFromRange = (dateRange: DateRange): string[] => {
    if (dateRange.length !== 2) return []
    const [start, end] = dateRange
    const startDate = dayjs(start)
    const endDate = dayjs(end)
    if (!startDate.isValid() || !endDate.isValid() || startDate.isAfter(endDate)) return []
    const result: string[] = []
    let cursor = startDate
    while (cursor.isBefore(endDate) || cursor.isSame(endDate, 'day')) {
        result.push(cursor.format(DATE_FORMAT))
        cursor = cursor.add(1, 'day')
    }
    return result
}

/** 始终展开时间范围内每一天，不依赖是否有工时 */
const displayDates = computed<string[]>(() => {
    const datesInRange = getDatesFromRange(filters.dateRange)
    if (datesInRange.length > 0) return datesInRange
    const set = new Set<string>()
    selectedRecords.value.forEach((item) => item.statDate && set.add(item.statDate))
    return Array.from(set).sort((a, b) => dayjs(a).valueOf() - dayjs(b).valueOf())
})

// ===================== 工时明细（按成员 key 聚合）=====================

const hourDetailMap = computed(() => {
    const map = new Map<string, HourDetail>()

    selectedRecords.value.forEach((item) => {
        const key = `${item.memberId}::${item.statDate}`
        if (!map.has(key)) map.set(key, { total: 0, entries: [] })
        const target = map.get(key)!
        const entry: EntryDetail = {
            memberName: memberNameMap.value.get(item.memberId) ?? item.memberId,
            source: item.dataFrom || '未标记来源',
            // startTime: item.startTime,
            // endTime: item.endTime,
            hours: Number(item.totalWorkingHours) || 0,
        }
        target.total += entry.hours
        target.entries.push(entry)
    })

    map.forEach((value) => {

    //   console.log(value,"这是晒")
            // value.entries.sort((a, b) => a.startTime.localeCompare(b.startTime))
       
        
    })
    // map.forEach((value) => {
    //     // 安全排序
    //     value.entries.sort((a, b) => {
    //         const sa = a.startTime ?? ''
    //         const sb = b.startTime ?? ''
    //         return sa.localeCompare(sb)
    //     })
    // })

    return map
})

const EMPTY_HOUR_DETAIL: HourDetail = { total: 0, entries: [] }
const getHourDetail = (memberId: string, date: string) =>
    hourDetailMap.value.get(`${memberId}::${date}`) ?? EMPTY_HOUR_DETAIL

/** 组别单元格明细：汇总组内可见成员当天的所有时段（按开始时间排序） */
const getGroupDetail = (memberIds: string[] | undefined, date: string): HourDetail => {
    const ids = memberIds ?? []
    const entries: EntryDetail[] = []
    let total = 0
    ids.forEach((id) => {
        const detail = getHourDetail(id, date)
        total += detail.total
        entries.push(...detail.entries)
    })
    // entries.sort((a, b) => a.startTime.localeCompare(b.startTime))
    return { total, entries }
}

const getRowDetail = (row: TableRow, date: string): HourDetail =>
    row.rowType === 'member' ? getHourDetail(row.memberId as string, date) : getGroupDetail(row.memberIds, date)

// ===================== 行构建（树形：组 → 成员 + 底部合计）=====================

const buildTreeRows = (members: MockMember[], dates: string[]): TableRow[] => {
    const dateKeys = dates.length ? dates : ['汇总']
    const groupMap = new Map<string, MockMember[]>()
    members.forEach((m) => {
        if (!groupMap.has(m.groupName)) groupMap.set(m.groupName, [])
        groupMap.get(m.groupName)!.push(m)
    })

    const groupRows: TableRow[] = []
    groupMap.forEach((groupMembers, groupName) => {
        const childRows = groupMembers.map<TableRow>((m) => {
            const child: TableRow = {
                rowId: `member-${m.memberId}`,
                rowType: 'member',
                label: m.memberName,
                groupName: m.groupName,
                memberName: m.memberName,
                memberId: m.memberId,
                total: 0,
            }
            dateKeys.forEach((date) => {
                const val = getHourDetail(m.memberId, date).total
                child[date] = val
                child.total += val
            })
            return child
        })

        // 组小计 = 组内当前可见成员之和，保证搜索/筛选后父子数据一致
        const groupRow: TableRow = {
            rowId: `group-${groupName}`,
            rowType: 'group',
            label: groupName,
            groupName,
            memberIds: groupMembers.map((m) => m.memberId),
            total: 0,
            children: childRows,
        }
        dateKeys.forEach((date) => {
            const val = childRows.reduce((sum, child) => sum + (Number(child[date]) || 0), 0)
            groupRow[date] = val
            groupRow.total += val
        })
        groupRows.push(groupRow)
    })

    // 底部合计行（顶层，无子节点；memberIds 用于点击查看全员明细）
    const totalRow: TableRow = {
        rowId: 'total',
        rowType: 'total',
        label: '合计',
        groupName: '合计',
        memberIds: groupRows.flatMap((row) => row.memberIds ?? []),
        total: 0,
    }
    dateKeys.forEach((date) => {
        totalRow[date] = groupRows.reduce((sum, row) => sum + (Number(row[date]) || 0), 0)
        totalRow.total += Number(totalRow[date])
    })

    return groupRows.length ? [...groupRows, totalRow] : [totalRow]
}

const tableRows = computed<TableRow[]>(() => buildTreeRows(displayMembers.value, displayDates.value))

// ===================== 统计卡片 =====================

const totalHours = computed(() => selectedRecords.value.reduce((sum, item) => sum + (Number(item.totalWorkingHours) || 0), 0))
const totalMembers = computed(() => displayMembers.value.length)
const axisDays = computed(() => displayDates.value.length)
const activeDays = computed(() => {
    const set = new Set<string>()
    selectedRecords.value.forEach((item) => {
        if (item.statDate && Number(item.totalWorkingHours) > 0) set.add(item.statDate)
    })
    return set.size
})
const dayAverage = computed(() => (activeDays.value ? totalHours.value / activeDays.value : 0))

const summaryCards = computed(() => {
    const dateLabel = filters.dateRange.length === 2 ? `${filters.dateRange[0]} ~ ${filters.dateRange[1]}` : '全部时间'
    return [
        { label: '总工时', value: `${formatHours(totalHours.value, 1)} h`, sub: dateLabel },
        { label: '成员数量', value: `${formatNumber(totalMembers.value)} 人`, sub: '按组别/关键字前端过滤' },
        { label: '活跃天数', value: `${formatNumber(activeDays.value)} 天`, sub: '仅统计有工时记录的日期' },
        { label: '日均工时', value: `${formatHours(dayAverage.value, 1)} h`, sub: `X轴时间点 ${formatNumber(axisDays.value)} 天` },
    ]
})

// ===================== 格式化工具 =====================

const dayLabel = (day: string) => {
    const parsed = dayjs(day)
    return parsed.isValid() ? parsed.format('MM-DD') : day
}

const formatCellValue = (value: number | undefined) => {
    const numeric = Number(value) || 0
    return numeric === 0 ? '' : formatHours(numeric)
}

/** 有工时且低于阈值才算异常（空值不标红） */
const isDanger = (value: number | string | undefined) => {
    const numeric = Number(value) || 0
    return numeric > 0 && numeric < HOUR_DANGER_THRESHOLD
}

const rowClassName = ({ row }: { row: TableRow }) => {
    if (row.rowType === 'total') return 'summary-row'
    if (row.rowType === 'group') return 'group-row'
    return ''
}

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

// ===================== 查询 / 重置 =====================

const fetchWorkingHours = async () => {
    loading.value = true
    await new Promise((resolve) => setTimeout(resolve, 300)) // 模拟加载延迟
    loading.value = false
}

const handleQuery = fetchWorkingHours

const handleReset = () => {
    filters.dateRange = [...defaultRange] as DateRange
    memberKeyword.value = ''
    selectedGroups.value = []
    fetchWorkingHours()
}

// ===================== 导出 Excel =====================

let excelModule: typeof import('exceljs') | null = null
const ensureExcelModule = async () => {
    if (!excelModule) excelModule = await import('exceljs')
    return excelModule
}

const exportDisabled = computed(() => tableRows.value.length === 0)

const handleExport = async () => {
    if (exportDisabled.value) return
    exporting.value = true
    try {
        const ExcelJS = await ensureExcelModule()
        const workbook = new ExcelJS.Workbook()
        workbook.created = new Date()
        workbook.creator = 'PLM'
        const sheet = workbook.addWorksheet('成员工时统计')
        const dateKeys = displayDates.value.length ? displayDates.value : ['汇总']
        sheet.addRow(['研发组', '成员', ...dateKeys, '合计'])

        tableRows.value.forEach((row) => {
            if (row.rowType === 'group') {
                sheet.addRow([row.groupName, '小计', ...dateKeys.map((date) => row[date] ?? 0), row.total])
                ;(row.children ?? []).forEach((child) => {
                    sheet.addRow(['', `　　${child.label}`, ...dateKeys.map((date) => child[date] ?? 0), child.total])
                })
            } else if (row.rowType === 'total') {
                sheet.addRow(['合计', '合计', ...dateKeys.map((date) => row[date] ?? 0), row.total])
            }
        })

        const buffer = await workbook.xlsx.writeBuffer()
        const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
        const url = URL.createObjectURL(blob)
        const anchor = document.createElement('a')
        anchor.href = url
        anchor.download = `成员工时统计-${dayjs().format('YYYYMMDDHHmmss')}.xlsx`
        anchor.click()
        URL.revokeObjectURL(url)
    } catch (error) {
        console.error('Failed to export member workhour summary', error)
    } finally {
        exporting.value = false
    }
}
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

.filter-tip {
    margin: 4px 0 0;
    font-size: 12px;
    color: #94a3b8;
    line-height: 1.6;
}

.themed-table {
    border-radius: 12px;
}

.group-label {
    font-weight: 700;
    color: #0f172a;
}

.group-icon {
    display: inline-block;
    margin-right: 6px;
    color: #c2410c;
}

.cell-ellipsis {
    display: inline-block;
    max-width: 150px;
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

.value-danger {
    color: #e11d48 !important;
    font-weight: 700;
}

.clickable {
    cursor: pointer;
    color: #0f172a;
}

.popover-text {
    display: flex;
    flex-direction: column;
    gap: 4px;
    font-size: 14px;
    color: #1e293b;
    word-break: break-all;
    margin: 0;
}

.hour-tooltip {
    min-width: 260px;
    max-width: 320px;
}

.hour-tooltip-total {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    font-size: 13px;
    color: #0f172a;
    font-weight: 700;
    margin-bottom: 8px;
    padding-bottom: 8px;
    border-bottom: 1px solid #e2e8f0;
}

.hour-tooltip-sum {
    color: #c2410c;
    white-space: nowrap;
}

.hour-tooltip-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    font-size: 13px;
    line-height: 1.9;
    color: #1e293b;
    padding: 4px 0;
    border-bottom: 1px dashed #eef2f7;
}

.hour-tooltip-item:last-child {
    border-bottom: none;
}

.hour-tooltip-left {
    display: flex;
    align-items: center;
    gap: 6px;
    min-width: 0;
}

.source-dot {
    width: 8px;
    height: 8px;
    border-radius: 999px;
    flex-shrink: 0;
}

.time-range {
    font-variant-numeric: tabular-nums;
    color: #0f172a;
    font-weight: 600;
    flex-shrink: 0;
}

.source-name {
    max-width: 100px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    color: #64748b;
    font-size: 12px;
}

.entry-member {
    font-size: 12px;
    color: #94a3b8;
    flex-shrink: 0;
}

.source-hours {
    font-weight: 700;
    color: #0f172a;
    white-space: nowrap;
}

:deep(.workhour-detail-popper.el-popper) {
    border: 1px solid #d6e0ef;
    background: linear-gradient(180deg, #ffffff 0%, #f8fbff 100%);
    box-shadow: 0 12px 30px rgba(15, 23, 42, 0.16);
    padding: 12px 14px;
    border-radius: 12px;
}

.date-header {
    display: inline-block;
    width: 100%;
    text-align: center;
}

.member-table :deep(.el-table__header th) {
    background: #fff4ec !important;
    color: #a61b00 !important;
    font-weight: 700;
    text-align: center !important;
}

.member-table :deep(.el-table__cell) {
    text-align: center !important;
}

.member-table :deep(.group-row td) {
    background: #f9fbff !important;
}

.member-table :deep(.summary-row td) {
    background: #ffeede !important;
    color: #c2410c;
    font-weight: 700;
    font-size: 14px;
}

.member-table :deep(.member-total-cell) {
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
