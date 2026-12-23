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
             <el-input v-model="searchProject" placeholder="输入项目关键字" clearable :disabled="loading" style="min-width: 220px" />
                    
                    <!-- <el-input v-model="projectKeyword" placeholder="输入项目关键字" clearable :disabled="loading" style="min-width: 220px" /> -->
                </el-form-item>
                <el-form-item label="成员搜索" style="margin-right: 5px">
                    
                            <!-- <el-input v-model="memberKeyword" placeholder="输入成员关键字" clearable :disabled="loading" style="min-width: 220px" /> -->
                    <el-input v-model="searchUser" placeholder="输入成员关键字" clearable :disabled="loading" style="min-width: 220px" />
                </el-form-item>
                <el-form-item label="警戒值" style="margin-right: 5px">
                    <div class="threshold-field">
                        <el-input-number v-model="threshold" :min="0" :step="1" style="width: 100px" :disabled="loading" controls-position="right" />
                    </div>
                </el-form-item>
                <el-form-item class="filter-actions">
                    <el-button type="primary" @click="handleQuery" :loading="loading">查询</el-button>
                    <el-button @click="handleReset" :disabled="loading">重置</el-button>

                      <el-button type="success" plain @click="handleExport" :loading="exporting"  > 原格式导出 </el-button>
                    <!-- <el-button type="success" plain @click="handleExport" :loading="exporting" :disabled="exportDisabled"> 原格式导出 </el-button> -->
                    <el-button type="warning" plain @click="handleExportCost" :loading="exportingCost" :disabled="exportDisabled">
                        成本计算格式
                    </el-button>
                </el-form-item>
            </el-form>
        </el-card>

        <el-card shadow="never" class="table-card">
   
               <vxe-tabs padding>
                <vxe-tab-pane title="项目维度" name="1">
                    <vxe-grid
                    v-bind="gridOptions_Project"
                    @toolbar-button-click="handleToolbarClick"
                    ></vxe-grid>
                </vxe-tab-pane>
                <vxe-tab-pane title="人员维度" name="2">
                    <vxe-grid
                    ref="gridUserRef"
                    v-bind="gridOptions_User"
                    @toolbar-button-click="handleToolbarClick"
                    />
                </vxe-tab-pane>
                </vxe-tabs>
            </el-card>
    </div>
</template>

<script setup lang="ts">
import dayjs from 'dayjs'
import { computed, defineComponent, h, onMounted, reactive, ref, type PropType } from 'vue'
import { getWorkingHoursSummary } from '/@/api/backend/taskManage/taskMains'
import type { VxeGridProps } from 'vxe-table'
import { ElMessage } from 'element-plus'
interface ApiProjectItem {
  projectNo: string
  projectId: string
  projectName: string
  createUser: string
  userName: string
  dataFrom: string
  totalWorkingHours: number
}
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
    console.time("A111")
    const map = new Map<string, string>()
    summaryRecords.value.forEach((item) => {
        if (!map.has(item.createUser)) {
            map.set(item.createUser, item.userName)
        }
    })
    const a_result = Array.from(map, ([id, name]) => ({ id, name }))
 console.timeEnd("A111")
    return a_result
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
    
    const this_result = allUsers.value.filter((user) => user.name.toLowerCase().includes(keyword))
    console.log("展示用户",this_result)
    return this_result
})

const buildProjectRows = (users: UserInfo[], projects: ProjectInfo[]) => {
    
    console.time('buildProjectRows')
    const rows = projects.map<ProjectRow>((project) => {
        const row: ProjectRow = { projectId: project.id, projectName: project.name, total: 0 }
        users.forEach((user) => {
            const val = getHourValue(project.id, user.id)
            row[user.id] = val
            row.total += val
        })
        return row
    })

     const one =appendTotalRow(
        rows,
        users.map((user) => user.id),
        () => ({ projectId: 'total', projectName: '合计', total: 0 })
    )
    console.timeEnd('buildProjectRows')
    return one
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
          console.time('timer')
        const res = await getWorkingHoursSummary(filtersForApi.value)
        // console.log('Fetched working hours summary:', res.result)
        console.timeEnd('timer')

           console.time('Atimer')
        const data = (res?.data ?? res?.result ?? []) as SummaryRecord[]
        summaryRecords.value = data.map((item) => ({
            ...item,
            projectNo: item.projectNo ?? item.ProjectNo ?? '',
        }))

        // console.log("这是什么",   summaryRecords.value)
             console.timeEnd('Atimer')
    } catch (error) {
        console.error('Failed to load working hours summary', error)
        summaryRecords.value = []
    } finally {
        loading.value = false
    }
}

// const handleQuery = fetchWorkingHours

const handleReset = () => {
    filters.dateRange = [...defaultRange] as DateRange
    projectKeyword.value = ''
    memberKeyword.value = ''
    threshold.value = null
  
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
       console.time('B_timer')
    const map = new Map<string, number>()
    summaryRecords.value.forEach((item) => {
        const current = map.get(item.createUser) ?? 0
        map.set(item.createUser, current + (Number(item.totalWorkingHours) || 0))
    })

    // console.log(map,"memberTotalHourMap这又 是什么意思")
        console.timeEnd('B_timer')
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

// onMounted(() => {
//     fetchWorkingHours()
// })


// ========== 筛选状态 ==========
const dateRange = ref<[string, string] | null>(null)
const searchProject = ref('')
const searchUser = ref('')

// 统计卡片
const stat = reactive({
  totalHours: 0,
  totalUser: 0,
  avgProjectHours: 0,
  avgUserHours: 0
})

let rawApiList: ApiProjectItem[] = []

/** 前端过滤原始数据 */
function getFilterList(): ApiProjectItem[] {
  let list = [...rawApiList]
  if (searchProject.value.trim()) {
    const kw = searchProject.value.trim().toLowerCase()
    list = list.filter(item => item.projectName?.toLowerCase().includes(kw))
  }
  console.log(searchUser.value.trim(),"这里有值吗")
  if (searchUser.value.trim()) {
    const kw = searchUser.value.trim().toLowerCase()
    list = list.filter(item => item.userName?.toLowerCase().includes(kw))
  }
  return list
}

/** 计算顶部统计 */
function calcStat(filterList: ApiProjectItem[]) {
  const totalHours = filterList.reduce((sum, it) => sum + Number(it.totalWorkingHours || 0), 0)
  const userSet = new Set(filterList.map(i => i.userName?.trim() || '未知负责人'))
  const totalUser = userSet.size
  const projSet = new Set(filterList.map(i => i.projectName))
  const totalProject = projSet.size

  const avgProjectHours = totalProject > 0 ? Number((totalHours / totalProject).toFixed(2)) : 0
  const avgUserHours = totalUser > 0 ? Number((totalHours / totalUser).toFixed(2)) : 0

  stat.totalHours = totalHours
  stat.totalUser = totalUser
  stat.avgProjectHours = avgProjectHours
  stat.avgUserHours = avgUserHours
}

/** 项目维度透视 */
function transformApiToGrid(apiList: ApiProjectItem[]) {
  const rowMap = new Map<string, Record<string, number | null>>()
  const userSet = new Set<string>()

  for (const item of apiList) {
    const pName = item.projectName
    const uName = item.userName?.trim() || '未知负责人'
    userSet.add(uName)
    if (!rowMap.has(pName)) {
      rowMap.set(pName, { projectName: pName })
    }
    const rowObj = rowMap.get(pName)!
    const oldVal = rowObj[uName] ?? 0
    rowObj[uName] = oldVal + item.totalWorkingHours
  }
  const userList = Array.from(userSet)

  const userFieldMap: Record<string, string> = {}
  const columns: VxeGridProps['columns'] = []
  columns.push({ field: 'projectName', title: '项目', width: 260, fixed: 'left' })

  userList.forEach((userName, idx) => {
    const fieldKey = `col_${idx + 1}`
    userFieldMap[fieldKey] = userName
    columns.push({ field: fieldKey, title: userName, width: 120, align: 'center' })
  })
  columns.push({ field: 'sum_total', title: '合计', width: 120, align: 'center', fixed: 'right' })

  const data: any[] = []
  const colSumMap: Record<string, number> = {}
  Object.keys(userFieldMap).forEach(f => colSumMap[f] = 0)

  for (const [projName, userValObj] of rowMap) {
    const row: any = { projectName: projName }
    let rowSumVal = 0
    for (const [fieldKey, realUserName] of Object.entries(userFieldMap)) {
      const cellVal = userValObj[realUserName] ?? 0
      const numVal = Number(cellVal)
      row[fieldKey] = cellVal || null
      rowSumVal += numVal
      colSumMap[fieldKey] += numVal
    }
    row.sum_total = rowSumVal
    data.push(row)
  }

  // 底部汇总行
  const footerRow: any = { projectName: '列合计', sum_total: 0 }
  let grandTotal = 0
  for (const [fieldKey] of Object.entries(userFieldMap)) {
    const colTotal = colSumMap[fieldKey]
    footerRow[fieldKey] = colTotal
    grandTotal += colTotal
  }
  footerRow.sum_total = grandTotal
  data.push(footerRow)

  return { columns, data }
}

/** 人员维度透视 */
function transformApiToUserGrid(apiList: ApiProjectItem[]) {
  const rowMap = new Map<string, Record<string, number | null>>()
  const projectSet = new Set<string>()

  for (const item of apiList) {
    const uName = item.userName?.trim() || '未知负责人'
    const pName = item.projectName + "b"
    projectSet.add(pName)
    if (!rowMap.has(uName)) {
      rowMap.set(uName, { userName: uName })
    }
    const rowObj = rowMap.get(uName)!
    const oldVal = rowObj[pName] ?? 0
    rowObj[pName] = oldVal + item.totalWorkingHours
  }
  const projectList = Array.from(projectSet)

  const fieldMap: Record<string, string> = {}
  const columns: VxeGridProps['columns'] = []
  columns.push({ field: 'userName', title: '负责人', width: 200, fixed: 'left' })

  projectList.forEach((projName, idx) => {
    const fieldKey = `col_${idx + 1}`
    fieldMap[fieldKey] = projName
    columns.push({ field: fieldKey, title: projName, width: 140, align: 'center' })
  })
  columns.push({ field: 'sum_total', title: '合计', width: 120, align: 'center', fixed: 'right' })

  const data: any[] = []
  const colSumMap: Record<string, number> = {}
  Object.keys(fieldMap).forEach(f => colSumMap[f] = 0)

  for (const [userName, projValObj] of rowMap) {
    const row: any = { userName }
    let rowSum = 0
    for (const [fieldKey, projName] of Object.entries(fieldMap)) {
      const cellVal = projValObj[projName] ?? 0
      const numVal = Number(cellVal)
      row[fieldKey] = cellVal || null
      rowSum += numVal
      colSumMap[fieldKey] += numVal
    }
    row.sum_total = rowSum
    data.push(row)
  }

  const footerRow: any = { userName: '列合计', sum_total: 0 }
  let grandTotal = 0
  for (const [fieldKey] of Object.entries(fieldMap)) {
    const colTotal = colSumMap[fieldKey]
    footerRow[fieldKey] = colTotal
    grandTotal += colTotal
  }
  footerRow.sum_total = grandTotal
  data.push(footerRow)

  return { columns, data }
}

// ===================== Grid配置 重点新增 exportConfig 修复导出报错 =====================
const gridOptions_Project = reactive<VxeGridProps<any>>({
  border: true,
  round: true,
  stripe: true,
  size: 'small',
  height: 700,
  showOverflow: true,
  showHeaderOverflow: true,
  rowConfig: { isHover: true },
  columns: [],
  data: [],
  // ✅ 修复导出报错核心配置
  exportConfig: {
    type: 'xlsx',
    types: ['xlsx', 'csv'],
    isHeader: true,
    isFooter: true, // 导出包含尾部合计行
    modes: ['current', 'all'],
    filename: '工时统计-项目维度'
  },
  toolbarConfig: {
    enabled: true,
    refresh: true,
    export: true,
    // print: true,
    custom: true,
    buttons: [
      { code: 'reloadApi', name: 'Project_API刷新数据', icon: 'vxe-icon-refresh' }
    ]
  },
  virtualYConfig: { enabled: true, gt: 80, bufferSize: 10 },
  virtualXConfig: { enabled: true, gt: 30, bufferSize: 6 }
})

const gridOptions_User = reactive<VxeGridProps<any>>({
  border: true,
  round: true,
  stripe: true,
  size: 'small',
  height: 700,
  showOverflow: true,
  showHeaderOverflow: true,
  rowConfig: { isHover: true },
  columns: [],
  data: [],
  // ✅ 修复导出报错核心配置
  exportConfig: {
    type: 'xlsx',
    types: ['xlsx', 'csv'],
    isHeader: true,
    isFooter: true,
    modes: ['current', 'all'],
    filename: '工时统计-人员维度'
  },
  toolbarConfig: {
    enabled: true,
    refresh: true,
    export: true,
    print: true,
    custom: true,
    buttons: [
      { code: 'reloadApi', name: 'User_API刷新数据', icon: 'vxe-icon-refresh' }
    ]
  },
  virtualYConfig: { enabled: true, gt: 80, bufferSize: 10 },
  virtualXConfig: { enabled: true, gt: 30, bufferSize: 6 }
})

/** 请求后端接口，时间格式：2026‑09‑01 00:00:00 */
async function refreshGridDataByApi_September() {
  try {
    let startTime = '2026-01-01 00:00:00'
    let endTime = '2026-03-31 23:59:59'
    if (dateRange.value && dateRange.value.length === 2) {
      startTime = dayjs(dateRange.value[0]).format('YYYY-MM-DD 00:00:00')
      endTime = dayjs(dateRange.value[1]).format('YYYY-MM-DD 23:59:59')
    }
    // const resp = await getWorkingHoursSummary({ startTime, endTime })
    const res = await getWorkingHoursSummary(filtersForApi.value)
   
    rawApiList = res.result

            const data = (res?.data ?? res?.result ?? []) as SummaryRecord[]
        summaryRecords.value = data.map((item) => ({
            ...item,
            projectNo: item.projectNo ?? item.ProjectNo ?? '',
        }))
    ElMessage.success(" successful")
    renderFilteredGrid()
  } catch (err) {
    console.error(err)
  }
}

/** 根据筛选渲染表格+统计卡片 */
function renderFilteredGrid() {
  const filterList = getFilterList()
  calcStat(filterList)
  const projectView = transformApiToGrid(filterList)
  const userView = transformApiToUserGrid(filterList)
  Object.assign(gridOptions_Project, projectView)
  Object.assign(gridOptions_User, userView)
}

// 查询按钮：重新请求接口
function handleQuery() {
  refreshGridDataByApi_September()
}

// 重置按钮
// function handleReset() {
//   dateRange.value = null
//   searchProject.value = ''
//   searchUser.value = ''
//   refreshGridDataByApi_September()
// }

// 工具栏按钮事件
function handleToolbarClick({ code }: { code: string }) {
  console.log(code, "toolbar click")
  if (code === 'reloadApi') {
    refreshGridDataByApi_September()
  }
}

onMounted(() => {
  refreshGridDataByApi_September()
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
