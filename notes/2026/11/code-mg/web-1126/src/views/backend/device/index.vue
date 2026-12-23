<template>
    <div class="device-owner-page">
        <section class="owner-head">
            <div class="head-info">
                <p class="head-eyebrow">按工序快速定位负责人</p>
                <h2 class="head-title">工艺负责人矩阵</h2>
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
            <el-input v-model="keyword" placeholder="输入姓名、工号搜索" clearable class="filter-input">
                <template #prefix>
                    <el-icon><Search /></el-icon>
                </template>
            </el-input>
            <el-select v-model="selectedGroup" placeholder="筛选队伍" clearable class="filter-select">
                <el-option label="全部队伍" value="" />
                <el-option v-for="group in groupOptions" :key="group.value" :label="group.label" :value="group.value" />
            </el-select>
        </div>

        <el-skeleton v-if="loading" :rows="6" animated class="owner-skeleton" />

        <template v-else>
            <el-empty v-if="!filteredGroups.length" description="暂无负责人数据" class="owner-empty">
                <el-button type="primary" @click="refreshOwners">重新加载</el-button>
            </el-empty>
            <div v-else class="owner-group-list">
                <section v-for="group in filteredGroups" :key="group.key" class="group-section">
                    <header class="group-header">
                        <div class="group-header-main">
                            <span class="group-name">{{ group.label }}</span>
                            <span class="group-meta"> {{ group.members.length }} 人</span>
                        </div>
                        <el-tag type="info" effect="plain" size="small">{{ group.key }}</el-tag>
                    </header>
                    <div class="owner-chip-grid dense">
                        <div v-for="owner in group.members" :key="owner.id" class="owner-chip" @click="openPerson(owner)">
                            <div class="owner-avatar">
                                {{ owner.initials }}
                            </div>
                            <div class="owner-info">
                                 <div v-if="owner.description != 'overDue'" class="owner-name">{{ owner.name }}  ({{owner.taskCountForUser}})</div>

                                <div  v-else  class="owner-name-ex">{{ owner.name }}  ({{owner.taskCountForUser}})</div>
                                 <!--  <div class="owner-name">{{ owner.name }}  </div> -->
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
                        <span class="person-dialog-jobno" v-if="selectedOwnerJobNo"> {{ selectedOwnerJobNo }}</span>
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
                <div v-else class="person-dialog-empty">请选择负责人查看详情</div>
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

const resolveGroupLabel = (item) =>
    normalizeGroupLabel(pickNonEmpty(item?.optype, item?.OPTYPE, item?.group, item?.type, item?.lineName, item?.lineNo, item?.no)) || '未分组'

const resolveOwnerName = (item, index) =>
    String(pickNonEmpty(item?.opname, item?.OPNAME, item?.name, item?.userName, item?.realName) || `负责人${index + 1}`)

const resolveOwnerNo = (item, index) =>
    String(pickNonEmpty(item?.opno, item?.OPNO, item?.jobNo, item?.userCode, item?.no, item?.id) || `NO-${index + 1}`)


const resolveOwnerTask = (item, index) =>
{
    return item
}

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
    return groupedOwners.value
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
})

const summaryTiles = computed(() => {
    const totalGroups = groupedOwners.value.length
    const totalOwners = owners.value.length
    return [
        { key: 'groups', label: '队伍', value: totalGroups, desc: '来源于mes系统' },
        { key: 'owners', label: '人员', value: totalOwners, desc: '主/副负责人' },
    ]
})

const openPerson = (owner) => {
    if (!owner) return
    selectedOwner.value = owner
    personDialogVisible.value = true
}

const handlePersonDialogClosed = () => {
    selectedOwner.value = null
}

const fetchOwners = async () => {
    loading.value = true
    try {
       const response = await taskMains.LoadEquipmentOwnerList(
            {
                departmentType:0 ,
                orgId : localStorage.getItem("loginOrgId")?.toString()

            })
        const list = extractOwnerList(response)

        // const ss = list.filter(e=>e.opname==="段江")
        // console.log(ss ,"SSD ")
        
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

.owner-group-list {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(310px, 1fr));
    gap: 10px;
}

.group-section {
    border: 1px solid #ebeef5;
    border-radius: 10px;
    background: #fff;
    padding: 8px 10px;
    display: flex;
    flex-direction: column;
    gap: 6px;
}

.group-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 8px;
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

.owner-chip-grid {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(140px, 1fr));
    gap: 6px;
}

.owner-chip-grid.dense {
    margin-top: 2px;
}

.owner-chip {
    border: 1px solid #e4e7ed;
    border-radius: 8px;
    padding: 4px 8px;
    display: flex;
    align-items: center;
    gap: 6px;
    font-size: 13px;
    min-height: 48px;
    cursor: pointer;
    transition:
        border-color 0.15s ease,
        transform 0.15s ease;
}

.owner-chip:hover {
    border-color: #409eff;
    transform: translateY(-1px);
}

.owner-avatar {
    width: 32px;
    height: 32px;
    border-radius: 8px;
    color: #fff;
    font-weight: 600;
    display: flex;
    align-items: center;
    justify-content: center;
    background: #409eff;
}

.owner-info {
    flex: 1;
}

.owner-name {
    font-weight: 600;
    color: #303133;
        /* color: red; */
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.owner-name-ex {
    font-weight: 600;
        color: red;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}
.owner-arrow {
    color: #c0c4cc;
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

    .person-dialog :deep(.el-dialog) {
        width: 100% !important;
    }
}
</style>
