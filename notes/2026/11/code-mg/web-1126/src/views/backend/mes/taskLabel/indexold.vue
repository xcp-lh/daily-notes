<template>
    <div class="device-owner-page">
        <section class="owner-head">
            <div class="head-info">
                <p class="head-eyebrow">按类型快速定位</p>
                <h2 class="head-title">项目类型矩阵</h2>
                <div class="head-meta">
                    <el-tag type="info" effect="dark" size="small">最新同步 {{ lastSyncText }}</el-tag>
                    <el-button type="primary" size="small" :icon="RefreshRight" @click="refreshOwners" :loading="loading"> 刷新数据 </el-button>
                </div>
            </div>
            <div class="head-stats">
                <div v-for="tile in summaryTiles" :key="tile.key" class="summary-tile">
                    <div class="summary-label">{{ tile.label }}</div>
                    <div class="summary-value">{{ tile.value }}</div>
                    <div class="summary-desc">{{ tile.desc }}</div>
                </div>
            </div>
        </section>

        <div class="owner-toolbar">
            <!-- <el-input v-model="keyword" placeholder="输入项目名称、项目类型搜索" clearable class="filter-input">
                <template #prefix>
                    <el-icon><Search /></el-icon>
                </template>
            </el-input> -->
            <el-select v-model="selectedGroup" placeholder="筛选类型" clearable class="filter-select">
                <el-option label="全部队伍" value="" />
                <el-option v-for="group in groupOptions" :key="group.value" :label="group.label" :value="group.value" />
            </el-select>
        </div>

        <el-skeleton v-if="loading" :rows="6" animated class="owner-skeleton" />

        <template v-else>
            <el-empty v-if="!filteredGroups.length" description="暂无数据" class="owner-empty">
                <el-button type="primary" @click="refreshOwners">重新加载</el-button>
            </el-empty>
            <div v-else class="owner-group-list"> <!-- 核心修改区域 -->
                <section v-for="group in filteredGroups" :key="group.key" class="group-section">
                    <header class="group-header">
                        <div class="group-header-main">
                            <span class="group-name">{{ group.label }}</span>
                            <span class="group-meta"> {{ group.members.length }} 人</span>
                        </div>
                        <el-tag type="info" effect="plain" size="small">{{ group.key }}</el-tag>
                    </header>
                    <div class="owner-chip-grid dense"> <!-- 优化长文本显示 -->
                        <div v-for="owner in group.members" :key="owner.id" class="owner-chip" @click="openPerson(owner)">
                        
                            <div class="owner-avatar">
                                {{ owner.initials }}
                            </div>
                            <div class="owner-info">
                                <div v-if="owner.description != 'overDue'" class="owner-name" :title="owner.name">{{ owner.name }} 
                                     <!-- ({{owner.taskCountForUser}})   -->
                                     <!-- this  is useless  -->
                                    </div>
                                <div v-else class="owner-name-ex">{{ owner.name }}  
                                    <!-- ({{owner.taskCountForUser}}) -->

                                </div>
                            </div>
                            <el-icon class="owner-arrow"><ArrowRight /></el-icon>
                        </div>
                    </div>
                </section>
            </div>
        </template>

        <el-dialog
            v-model="personDialogVisible"
            width="90%"
            top="2vh"
            destroy-on-close
            class="person-dialog"
            :close-on-click-modal="false"
            @closed="handlePersonDialogClosed"
        >
            <template #header>
                <div class="person-dialog-title">
                    <span class="person-dialog-name">
                        {{ selectedOwner?.name || '负责人详情' }}
                        <!-- <span class="person-dialog-jobno" v-if="selectedOwnerJobNo"> AAA{{ selectedOwnerJobNo }}</span> -->
                    </span>
                </div>
            </template>
            <div class="person-dialog-body">
                <Suspense v-if="personDialogVisible && selectedOwner">
                    <template #default>
                        <div class="person-dialog-scroll">
                            <DeviceDetail :job-no="selectedOwnerJobNo" class="person-dialog-content" />
                        </div>
                    </template>
                    <template #fallback>
                        <div class="person-dialog-skeleton">
                            <el-skeleton :rows="10" animated />
                        </div>
                    </template>
                </Suspense>
                <!-- <div v-else class="person-dialog-empty">请选择负责人查看详情</div> -->
            </div>
        </el-dialog>
    </div>
</template>

<script setup>
import { computed, defineAsyncComponent, onMounted, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { ArrowRight, RefreshRight, Search } from '@element-plus/icons-vue'
import * as taskMains from '/@/api/backend/taskManage/taskMains'

const DeviceDetail = defineAsyncComponent(() => import('./detail.vue'))

const loading = ref(false)
const keyword = ref('')
const selectedGroup = ref('')
const owners = ref([])
const lastSyncedAt = ref(null)
const personDialogVisible = ref(false)
const selectedOwner = ref(null)
const selectedOwnerJobNo = computed(() => selectedOwner.value?.no || '')

const GROUP_FLOW_ORDER = ['成膜', '注入', '光刻', '干刻', '湿刻', '金属', '减薄', '划片', '测试', '检测', '可靠性测试', '出货']

const normalizeGroupLabel = (value) => String(value ?? '').trim()
const getGroupPriority = (label) => {
    const cleaned = normalizeGroupLabel(label)
    const index = GROUP_FLOW_ORDER.indexOf(cleaned)
    return index === -1 ? Number.MAX_SAFE_INTEGER : index
}

const pickNonEmpty = (...values) => {
    for (const value of values) {
        if (value === undefined || value === null) continue
        const text = String(value).trim()
        if (text) return value
    }
    return ''
}

const resolveOwnerTask = (item, index) =>
{
    return item
}

const resolveGroupLabel = (item) =>
    normalizeGroupLabel(pickNonEmpty(item?.optype, item?.OPTYPE, item?.group, item?.type, item?.lineName, item?.lineNo, item?.no)) || '未分组'

const resolveOwnerName = (item, index) =>
    String(pickNonEmpty(item?.opname, item?.OPNAME, item?.name, item?.userName, item?.realName) || `负责人${index + 1}`)

const resolveOwnerNo = (item, index) =>
    String(pickNonEmpty(item?.opno, item?.OPNO, item?.jobNo, item?.userCode, item?.no, item?.id) || `NO-${index + 1}`)

const formatTimestamp = (value) => {
    if (!value) return '尚未同步'
    return new Intl.DateTimeFormat('zh-CN', {
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
    }).format(value)
}

const lastSyncText = computed(() => formatTimestamp(lastSyncedAt.value))

const extractOwnerList = (response) => {
    if (Array.isArray(response?.result)) return response.result
    if (Array.isArray(response?.data)) return response.data
    if (Array.isArray(response?.data?.result)) return response.data.result
    if (Array.isArray(response)) return response
    return []
}

const normalizeOwner = (item = {}, index = 0) => {
    const groupLabel = resolveGroupLabel(item)
    const displayName = resolveOwnerName(item, index)
    const initials = displayName ? displayName.charAt(0) : ''
    const taskCountForUserItem = resolveOwnerTask (item)
    return {
        id: item.id || `${groupLabel}-${displayName}-${index}`,
        groupKey: groupLabel,
        groupLabel,
        description : taskCountForUserItem.description,
        no: resolveOwnerNo(item, index),
        name: displayName,
        voltage_level:taskCountForUserItem.voltage_level,
        current_level:taskCountForUserItem.current_level,
        taskCountForUser:taskCountForUserItem.taskCountForUser,
        initials,
    }
}

const groupedOwners = computed(() => {
    const map = new Map()
    owners.value.forEach((owner) => {
        const key = owner.groupKey || '未分组'
        if (!map.has(key)) map.set(key, [])
        map.get(key).push(owner)
    })
    const sorted = Array.from(map.entries())
        .map(([key, members]) => ({
            key,
            label: key,
            members,
        }))
        .sort((a, b) => {
            const diff = getGroupPriority(a.label) - getGroupPriority(b.label)
            if (diff !== 0) return diff
            return normalizeGroupLabel(a.label).localeCompare(normalizeGroupLabel(b.label), 'zh-CN')
        })
    return sorted
})

const groupOptions = computed(() =>
    groupedOwners.value.map((group) => ({
        label: `${group.label} · ${group.members.length}人`,
        value: group.key,
    }))
)

const filteredGroups = computed(() => {
    const kw = keyword.value.trim().toLowerCase()
    const targetGroup = selectedGroup.value
    const test_DATA = groupedOwners.value
        .filter((group) => !targetGroup || group.key === targetGroup)
        .map((group) => {
            if (!kw) return group
            const members = group.members.filter((owner) => {
                const tokens = [owner.name, owner.no, owner.groupLabel].map((val) => String(val || '').toLowerCase())
                return tokens.some((token) => token.includes(kw))
            })
            return { ...group, members }
        })
        .filter((group) => group.members.length)

        console.log(test_DATA,"sort")  //按每个子项里members数组的长度从大到小排序，长度最长的排第一，依次往后！
    return test_DATA.sort((a , b) => b.members.length - a.members.length )
})

const summaryTiles = computed(() => {
    const totalGroups = groupedOwners.value.length
    const totalOwners = owners.value.length
    return [
        { key: 'groups', label: '项目类型', value: totalGroups, desc: 'PLM' },
        { key: 'owners', label: '项目名称', value: totalOwners, desc: 'PLM' },
    ]
})

const openPerson = (owner) => {
    if (!owner) return

    console.log(owner,"ccc")
    selectedOwner.value = owner
    personDialogVisible.value = true

    // ElMessage.info('暂未实现')
}

const handlePersonDialogClosed = () => {
    selectedOwner.value = null
}

const fetchOwners = async () => {
    loading.value = true
    try {
        const response = await taskMains.LoadEquipmentOwnerList(
            {
                departmentType:2 ,
                orgId : localStorage.getItem("loginOrgId")?.toString(),
                isOld : true
            })
        const list = extractOwnerList(response)
        owners.value = list.map((item, index) => normalizeOwner(item, index))
        lastSyncedAt.value = new Date()
    } catch (error) {
        owners.value = []
        ElMessage.error(error?.message || '加载负责人列表失败')
    } finally {
        loading.value = false
    }
}

const refreshOwners = () => {
    if (!loading.value) fetchOwners()
}

onMounted(fetchOwners)
</script>


<style scoped>
.device-owner-page {
    padding: 12px;
    display: flex;
    flex-direction: column;
    gap: 8px;
}

.owner-head {
    display: grid;
    grid-template-columns: minmax(220px, 1fr) minmax(220px, 1fr);
    gap: 20px;
    padding: 18px 20px;
    border-radius: 18px;
    background: linear-gradient(135deg, #edf2ff 0%, #f6fbff 60%, #ffffff 100%);
    border: 1px solid #d6e4ff;
    box-shadow: 0 20px 45px rgba(15, 23, 42, 0.08);
}

.head-info {
    display: flex;
    flex-direction: column;
    gap: 10px;
}

.head-eyebrow {
    font-size: 12px;
    letter-spacing: 0.24em;
    text-transform: uppercase;
    color: #5c6ac4;
    margin: 0;
}

.head-title {
    margin: 0;
    font-size: 26px;
    color: #0f172a;
    font-weight: 600;
}

.head-meta {
    display: flex;
    align-items: center;
    gap: 10px;
}

.head-stats {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
    gap: 12px;
}

.summary-tile {
    background: rgba(255, 255, 255, 0.9);
    border-radius: 14px;
    padding: 12px 14px;
    border: 1px solid rgba(93, 110, 203, 0.2);
    box-shadow: inset 0 1px 0 rgba(255, 255, 255, 0.6);
}

.summary-label {
    font-size: 13px;
    color: #5c6ac4;
    margin-bottom: 6px;
}

.summary-value {
    font-size: 28px;
    font-weight: 700;
    color: #111836;
}

.summary-desc {
    font-size: 12px;
    color: #6b7280;
    margin: 0;
}

.owner-toolbar {
    display: flex;
    flex-wrap: wrap;
    gap: 10px;
    padding: 8px 12px;
    background: #fff;
    border: 1px solid #ebeef5;
    border-radius: 10px;
}

.filter-input {
    width: 220px;
}

.filter-select {
    width: 200px;
}

/* 核心修改：owner-group-list 布局 */
.owner-group-list {
    /* 自适应2列优先：最小宽度310px，最多2列，自动平分宽度 */
    display: grid;
    grid-template-columns: repeat(2, minmax(310px, 1fr));
    gap: 15px; /* 增加间距，提升体验 */
    width: 100%;
}

.group-section {
    border: 1px solid #ebeef5;
    border-radius: 10px;
    background: #fff;
    padding: 12px 15px; /* 微调内边距 */
    display: flex;
    flex-direction: column;
    gap: 8px;
    height: 100%; /* 让分组卡片高度一致 */
}

.group-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 10px;
}

.group-header-main {
    display: flex;
    align-items: baseline;
    gap: 8px;
}

.group-name {
    font-weight: 600;
    color: #1f2d3d;
}

.group-meta {
    font-size: 12px;
    color: #909399;
}

/* 优化长文本显示：卡片网格布局 */
.owner-chip-grid {
    /* 单个卡片最小宽度适配长文本，自动换行 */
    display: grid;
    /* grid-template-columns: repeat(auto-fill, minmax(180px, 1fr)); */
        grid-template-columns: repeat(2, minmax(180px, 1fr));
    gap: 8px;
    flex: 1; /* 占满剩余高度 */
}

.owner-chip-grid.dense {
    margin-top: 2px;
}

.owner-chip {
    border: 1px solid #e4e7ed;
    border-radius: 8px;
    padding: 8px 10px; /* 增加内边距，给长文本更多空间 */
    display: flex;
    align-items: center;
    gap: 8px;
    font-size: 13px;
    min-height: 60px; /* 增加最小高度，适配换行 */
    cursor: pointer;
    transition:
        border-color 0.15s ease,
        transform 0.15s ease;
    word-break: break-word; /* 长单词/字符换行 */
}

.owner-chip:hover {
    border-color: #409eff;
    transform: translateY(-1px);
}

.owner-avatar {
    width: 36px;
    height: 36px; /* 微调头像大小，视觉更协调 */
    border-radius: 8px;
    color: #fff;
    font-weight: 600;
    display: flex;
    align-items: center;
    justify-content: center;
    background: #409eff;
    flex-shrink: 0; /* 头像不收缩 */
}

.owner-info {
    flex: 1;
    min-width: 0; /* 关键：让文本容器能收缩，触发溢出 */
}

/* 优化长文本显示：允许换行+溢出省略 */
.owner-name {
    font-weight: 600;
    color: #303133;
    /* 允许最多2行换行，超出省略 */
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
    text-overflow: ellipsis;
    line-height: 1.4; /* 优化行高，提升换行体验 */
}

.owner-name-ex {
    font-weight: 600;
    color: red;
    /* 同上，适配红色文本 */
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
    text-overflow: ellipsis;
    line-height: 1.4;
}

.owner-arrow {
    color: #c0c4cc;
    flex-shrink: 0; /* 箭头不收缩 */
}

.person-dialog :deep(.el-dialog__body) {
    padding: 0;
}

:deep(.el-dialog__header) {
    padding: 10px 15px 0px 15px;
}

.person-dialog-title {
    display: flex;
    flex-direction: column;
    gap: 2px;
    font-size: 16px;
    font-weight: 600;
    color: #222;
    padding: 2px 0 2px 2px;
    margin-left: 15px;
}
.person-dialog-title .person-dialog-name {
    font-size: 18px;
    font-weight: 700;
    color: #222;
    line-height: 1.2;
}
.person-dialog-title .person-dialog-jobno {
    font-size: 13px;
    color: #409eff;
    font-weight: 500;
    margin-top: 2px;
    letter-spacing: 0.5px;
}

.person-dialog-body {
    height: 90vh;
    display: flex;
    flex-direction: column;
}

.person-dialog-scroll {
    flex: 1;
    overflow: auto;
    background: #f5f7fa;
}

.person-dialog-content {
    min-height: 100%;
    display: block;
}

.person-dialog-skeleton {
    padding: 24px;
}

.person-dialog-empty {
    padding: 32px;
    text-align: center;
    color: #909399;
}

/* 响应式适配：小屏幕强制1列 */
@media (max-width: 768px) {
    .owner-head {
        grid-template-columns: 1fr;
        padding: 16px;
    }

    .head-meta {
        flex-direction: column;
        align-items: flex-start;
    }

    .owner-toolbar {
        flex-direction: column;
        align-items: stretch;
    }

    .filter-input,
    .filter-select {
        width: 100%;
    }

    /* 小屏幕强制1列 */
    .owner-group-list {
        grid-template-columns: 1fr !important;
    }

    .person-dialog :deep(.el-dialog) {
        width: 100% !important;
    }
}

/* 中等屏幕（平板）保持2列 */
@media (min-width: 769px) and (max-width: 1200px) {
    .owner-group-list {
        grid-template-columns: repeat(2, 1fr) !important;
    }
}
</style>
