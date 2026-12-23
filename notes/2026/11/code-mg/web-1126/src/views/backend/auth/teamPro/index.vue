<template> 
    <div class="default-main ba-table-box">
        <div class="small-panel-box"> 
            <el-row :gutter="8">
                <el-col :sm="12" :lg="6">
                    <div class="small-panel user-reg suspension">
                        <div class="small-panel-title">进行中</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#8595F4" size="20" name="fa fa-line-chart" />
                                <el-statistic :value="userRegNumberOutput" :value-style="statisticValueStyle" />
                            </div>
                            <div class="content-right">+14%</div>
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel file suspension">
                        <div class="small-panel-title">已完成</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#AD85F4" size="20" name="fa fa-file-text" />
                                <el-statistic :value="fileNumberOutput" :value-style="statisticValueStyle" />
                            </div>
                            <div class="content-right">+80%</div>
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel users suspension">
                        <div class="small-panel-title">超期项目</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#74A8B5" size="20" name="fa fa-users" />
                                <el-statistic :value="usersNumberOutput" :value-style="statisticValueStyle" />
                            </div>
                            <div class="content-right">+28%</div>
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel addons suspension">
                        <div class="small-panel-title">超预算项目</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#F48595" size="20" name="fa fa-object-group" />
                                <el-statistic :value="addonsNumberOutput" :value-style="statisticValueStyle" />
                            </div>
                            <div class="content-right">+10%</div>
                        </div>
                    </div>
                </el-col>
            </el-row>
        </div>
        <!-- 表格区域 -->
        <div class="table-container">
            <!-- 表格工具栏 -->
            <div class="table-header">
                <div class="toolbar-container">
                    <!-- 第一行：基础查询条件和操作按钮 -->
                    <div class="toolbar-main">
                        <div class="search-form" style="margin-left: 30px;">
                            <el-form :model="searchForm" ref="searchFormRef" :inline="true" label-width="auto">
                                <el-form-item label="项目全称" prop="taskName">
                                    <el-input v-model="searchForm.taskName" clearable style="width: 180px" />
                                </el-form-item>
                                <el-form-item label="项目类型" prop="taskLabel" style="margin-left: 35px;">
                                    <el-select v-model="searchForm.taskLabel" clearable style="width: 180px">
                                        <el-option label="全部" value="" />
                                        <el-option label="二极管研发项目" value="二极管研发项目" />
                                        <el-option label="封装研发项目" value="封装研发项目" />
                                        <el-option label="MOS研发项目" value="MOS研发项目" />
                                        <el-option label="芯片其他研发项目" value="芯片其他研发项目" />
                                        <el-option label="设备导入项目" value="设备导入项目" />
                                        <el-option label="工艺实验项目" value="工艺实验项目" />
                                        <el-option label="工艺开发项目" value="工艺开发项目" />
                                        <el-option label="电源研发项目" value="电源研发项目" />
                                    </el-select>
                                </el-form-item>
                                <el-form-item label="负责人" prop="ownerNames" style="margin-left: 35px;">
                                    <el-input v-model="searchForm.ownerNames" clearable style="width: 180px" />
                                </el-form-item>
                                <el-form-item label="管理负责人" prop="managerNames" >
                                    <el-input v-model="searchForm.managerNames" clearable style="width: 180px" />
                                </el-form-item>
                                 <el-form-item label="直属上级" prop="directSuperior" >
                                    <el-input v-model="searchForm.directSuperior" clearable style="width: 180px" />
                                </el-form-item>      
                            </el-form>
                        </div>
                        <div class="toolbar-actions">
                            <el-button type="primary" @click="handleSearch" :loading="searchLoading"
                                :disabled="searchLoading">
                                <el-icon v-if="!searchLoading">
                                    <Search />
                                </el-icon>
                                {{ searchLoading ? '搜索中...' : '搜索' }}
                            </el-button>
                            <el-button @click="handleReset" :disabled="searchLoading">
                                <el-icon>
                                    <RefreshLeft />
                                </el-icon>重置
                            </el-button>
                            <el-button class="expand-toggle-btn" type="info" plain @click="toggleSearchExpand"
                                :disabled="searchLoading">
                                <el-icon class="expand-icon" :class="{ expanded: searchExpanded }">
                                    <ArrowDown />
                                </el-icon>
                                <span>{{ searchExpanded ? '收起' : '展开' }}</span>
                            </el-button>
                            <el-divider direction="vertical" />
                            <!-- <el-button type="primary" @click="handleAdd">
                                <el-icon>
                                    <Plus />
                                </el-icon>新增项目
                            </el-button> -->
                        </div>
                    </div>

                    <!-- 展开的高级查询条件 - 占据整个工具栏宽度 -->
                    <div v-show="searchExpanded" class="expanded-search">
                        <el-form :model="searchForm" ref="searchFormRef" :inline="true" label-width="auto">
                            <div class="search-row">
                                <el-form-item label="项目简称" prop="projectSubName">
                                    <!-- <el-input v-model="searchForm.projectSubName" clearable style="width: 180px" /> -->
                                      <el-select 
                                            v-model="searchForm.projectSubName" 
                                            clearable 
                                            style="width: 180px"
                                            placeholder="请选择项目简称"
                                            :loading="selectLoading.subName"
                                        >
                                            <el-option
                                            v-for="item in projectOptions.subNames"
                                            :key="item.value"
                                            :label="item.label"
                                            :value="item.value"
                                            />
                                        </el-select>
                                </el-form-item>
                                <el-form-item label="项目编号" prop="projectNo">
                                    <!-- <el-input v-model="searchForm.projectNo" clearable style="width: 180px" /> -->
                                       <el-select 
                                        v-model="searchForm.projectNo" 
                                        clearable 
                                        style="width: 180px"
                                        placeholder="请选择项目编号"
                                        :loading="selectLoading.no"
                                    >
                                        <el-option
                                        v-for="item in projectOptions.nos"
                                        :key="item.value"
                                        :label="item.label"
                                        :value="item.value"
                                        />
                                    </el-select>
                                </el-form-item>
                                <!-- <el-form-item label="细分类型a" prop="typeDetail">
                                    <el-input v-model="searchForm.typeDetail" clearable style="width: 180px" />
                                </el-form-item> -->
                                <el-form-item label="细分类型" prop="typeDetail">
                                        <el-select v-model="searchForm.typeDetail" placeholder="请选择项目类型" clearable style="width: 180px" > 
                                            <el-option v-for="item in projectTypeList1" :key="item.value" :label="item.label" :value="item.value"></el-option>
                                        </el-select>
                                </el-form-item>
                            </div>
                            <div class="search-row">
                                <el-form-item label="任务状态" prop="taskStatus">
                                    <el-select v-model="searchForm.taskStatus" clearable style="width: 180px">
                                        <el-option label="未开始" value="未开始" />
                                        <el-option label="进行中" value="进行中" />
                                        <el-option label="已完成" value="已完成" />
                                    </el-select>
                                </el-form-item>
                                <el-form-item label="任务内容" prop="taskContent">
                                    <el-input v-model="searchForm.taskContent" clearable style="width: 180px" />
                                </el-form-item>
                                <el-form-item label="进度范围" prop="progressRange">
                                    <el-slider v-model="searchForm.progressRange" range :min="0" :max="100" :step="5"
                                        show-input style="width: 180px" />
                                </el-form-item>
                            </div>
                            <div class="search-row">
                                <el-form-item label="计划开始时间" prop="planStartTimeRange">
                                    <el-date-picker v-model="searchForm.planStartTimeRange" type="daterange"
                                        range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
                                        format="YYYY-MM-DD" value-format="YYYY-MM-DD" clearable style="width: 335px" />
                                </el-form-item>
                                <el-form-item label="计划结束时间" prop="planEndTimeRange">
                                    <el-date-picker v-model="searchForm.planEndTimeRange" type="daterange"
                                        range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
                                        format="YYYY-MM-DD" value-format="YYYY-MM-DD" clearable style="width: 335px" />
                                </el-form-item>
                            </div>
                            <div class="search-row">
                                <el-form-item label="创建时间" prop="createTimeRange">
                                    <el-date-picker v-model="searchForm.createTimeRange" type="daterange"
                                        range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
                                        format="YYYY-MM-DD" value-format="YYYY-MM-DD" clearable style="width: 335px" />
                                </el-form-item>

                            </div>
                        </el-form>
                    </div>
                </div>
            </div>

            <!-- 表格主体 -->
            <el-table stripe :data="tableData" border style="width: 100%"
                :default-sort="{ prop: 'planStartTime', order: 'descending' }"
                :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }">
                <el-table-column prop="" label="序号" width="60" align="center">
                    <template #default="scope">
                        {{ (currentPage - 1) * pageSize + scope.$index + 1 }}
                    </template>
                </el-table-column>
                <el-table-column prop="taskName" label="项目全称" width="320" show-overflow-tooltip />
                <el-table-column prop="projectSubName" label="项目简称" width="120" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.projectInfo.projectSubName || '-' }}
                    </template>
                </el-table-column>
                <el-table-column prop="projectNo" label="项目编号" width="120" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.projectInfo.projectNo || '-' }}
                    </template>
                </el-table-column>
                <el-table-column prop="ownerNames" label="负责人" width="150" show-overflow-tooltip />

                <el-table-column prop="managerNames" label="管理负责人" width="150" show-overflow-tooltip />
            <el-table-column prop="directSuperior" label="直属上级" width="150" show-overflow-tooltip />
                <el-table-column prop="taskLabel" label="项目类型" width="130" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.taskLabel || '-' }}
                    </template>
                </el-table-column>
                <el-table-column prop="typeDetail" label="细分类型" width="100" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.projectInfo.typeDetail || '-' }}
                    </template>
                </el-table-column>
                <!-- <el-table-column prop="taskContent" label="任务内容" width="100" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.taskContent || '-' }}
                    </template>
                </el-table-column> -->
                <el-table-column prop="planStartTime" label="计划开始时间" sortable width="150" show-overflow-tooltip />
                <el-table-column prop="planEndTime" label="计划结束时间" width="150" show-overflow-tooltip />
                <el-table-column prop="progress" label="进度">
                    <template #default="scope"> {{ scope.row.progress }}% </template>
                </el-table-column>
                <el-table-column prop="createTime" label="开始时间" width="150" show-overflow-tooltip />
                <el-table-column prop="taskStatus" label="任务状态" width="90" />
                <el-table-column prop="timeProgress" label="时间进度" width="100" show-overflow-tooltip>
                    <template #default="scope">
                        <el-progress :percentage="scope.row.timeProgress"
                            :status="scope.row.timeProgress   ? '' : ''" />
                    </template>
                </el-table-column>
                <el-table-column prop="projectRemark" label="项目说明" width="120" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.projectInfo.projectRemark || '-' }}
                    </template>
                </el-table-column>
                <el-table-column label="操作" width="320" fixed="right" align="center">
                    <template #default="scope">
         
                        <el-button type="primary" size="small" plain :icon="Edit"
                            @click="handleEdit(scope.row)">团队维护</el-button>

                
                
                    </template>
                </el-table-column>
            </el-table>

            <!-- 分页 -->
            <div class="pagination-container">
                <el-pagination v-model:current-page="currentPage" v-model:page-size="pageSize" :total="total"
                    :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next"
                    @size-change="handleSizeChange" @current-change="handleCurrentChange" />
            </div>
        </div>
        <!-- 新增项目表单 -->
        <PopForm v-model:visible="formVisible" :form-data="formData" :team-list="teamList" @submit="handleFormSubmit" />
    </div>
</template>

<script setup lang="ts">

defineOptions({ name: 'projectManage'})
import { ref, onMounted, reactive,onDeactivated } from 'vue'

import { useRouter } from 'vue-router'
import { userProjectManageStore } from '/@/stores/projectManage'
const router = useRouter()
const store = userProjectManageStore()

// const {testSerchForm } = storeToRefs(store)



import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Edit, Delete, Search, CopyDocument, SetUp, RefreshLeft, ArrowDown } from '@element-plus/icons-vue'

import PopForm from './popForm.vue'

import {  addTeamRelationProject, getTeamLoadAll, getProjectList, getProjectListTestAsync } from '/@/api/backend/taskManage/list'
// import { storeToRefs } from 'pinia'

// 统计数据
const userRegNumberOutput = ref(0)
const fileNumberOutput = ref(0)
const usersNumberOutput = ref(0)
const addonsNumberOutput = ref(0)
const statisticValueStyle = ref({ fontSize: '18px' })

const teamList = ref([])

const projectTypeList1 = [
    { label: '电网高压产品', value: '电网高压产品' },
    { label: '车规产品', value: '车规产品' },
    { label: '工规产品', value: '工规产品' },
    { label: '代工产品', value: '代工产品' },
    { label: '其他产品', value: '其他产品' },
]

// 下拉选项数据
const projectOptions = ref({
    subNames: [] as { value: string; label: string }[], // 项目简称选项
    nos: [] as { value: string; label: string }[]      // 项目编号选项
})
const selectLoading = ref({
    subName: false,
    no: false
})

// 搜索表单
const searchForm = reactive({
    taskName: '',
    orgId:localStorage.getItem('loginOrgId')?.toString(),
    managerNames: '', // 管理负责人
    directSuperior: '',
    projectSubName: '',  // 绑定项目简称下拉选择值
    projectNo: '',       // 绑定项目编号下拉选择值
    ownerNames: '',
    taskLabel: '',
    typeDetail: '',
    taskContent: '',
    taskStatus: '',
    planStartTimeRange: [] as string[],
    planEndTimeRange: [] as string[],
    createTimeRange: [] as string[],
    progressRange: [0, 100] as number[],
})

const searchFormRef = ref()
const searchExpanded = ref(false)
const searchLoading = ref(false)

// 表格数据
const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const formVisible = ref(false)
const formData = ref({
    projectName: '',
    taskName: '',
    planStartTime: '',
    planEndTime: '',
    taskContent: '',
    taskLabel: '',
    progress: 0,
    startTime: '',
    endTime: '',
    taskStatus: '未开始',
    parentId: 0,
    isCopy: 1,
    projectInfo: {
        typeDetail: '',
        projectSubName: '',
        projectNo: '',
        projectRemark: '',
    },
})

// 获取下拉选项数据 - 根据新接口格式调整
const fetchProjectOptions = async () => {
    try {
        selectLoading.value.subName = true
        selectLoading.value.no = true
        
        // 调用接口获取项目编号和项目简称数据
        const res = await getProjectListTestAsync({orgId : searchForm.orgId})
        
        // 检查接口返回是否成功
        if (res.code === 200) {
            // 处理项目编号数据 - 将字符串数组转换为下拉选项格式
            projectOptions.value.nos = res.data.ProjectNo.map((item: string) => ({
                value: item,
                label: item
            }))
            
            // 处理项目简称数据 - 将字符串数组转换为下拉选项格式
            projectOptions.value.subNames = res.data.ProjectSubName.map((item: string) => ({
                value: item,
                label: item
            }))
        } else {
            ElMessage.warning(`获取数据失败: ${res.msg}`)
        }
    } catch (error) {
        console.error('获取项目下拉数据失败:', error)
        ElMessage.error('获取项目选项失败')
    } finally {
        selectLoading.value.subName = false
        selectLoading.value.no = false
    }
}

// 获取表格数据（保持原接口不变）
const getDashedData = async () => {
    try {
        searchLoading.value = true
        // 确保时间范围字段是数组，如果为null则设为空数组
        if (!Array.isArray(searchForm.planStartTimeRange)) {
            searchForm.planStartTimeRange = []
        }
        if (!Array.isArray(searchForm.planEndTimeRange)) {
            searchForm.planEndTimeRange = []
        }
        if (!Array.isArray(searchForm.createTimeRange)) {
            searchForm.createTimeRange = []
        }
        const params = {
            page: currentPage.value,
            limit: pageSize.value,
            // 基础查询条件
            taskName: searchForm.taskName,
            taskLabel: searchForm.taskLabel,
            owner: searchForm.ownerNames,
            allDataFlag :"1", //
            
             managerNames: searchForm.managerNames,
             directSuperior: searchForm.directSuperior,
            // 新增查询条件
            projectSubName: searchForm.projectSubName,
            projectNo: searchForm.projectNo,
            typeDetail: searchForm.typeDetail,
            taskContent: searchForm.taskContent,
            taskStatus: searchForm.taskStatus,
            orgId:searchForm.orgId,
            // 时间范围查询 - 安全访问数组元素
            planStartTimeStart: searchForm.planStartTimeRange?.[0] || '',
            planStartTimeEnd: searchForm.planStartTimeRange?.[1] || '',
            planEndTimeStart: searchForm.planEndTimeRange?.[0] || '',
            planEndTimeEnd: searchForm.planEndTimeRange?.[1] || '',
            createTimeStart: searchForm.createTimeRange?.[0] || '',
            createTimeEnd: searchForm.createTimeRange?.[1] || '',
            // 进度范围
            progressMin: searchForm.progressRange[0],
            progressMax: searchForm.progressRange[1],
        }
        const res = await getProjectList(params)
        // console.log( res.data ,"为什么排序不对那 ") // 好像更时间 和 进度有关？
        res.data.forEach((item: any) => {
            item.projectInfo = item.projectInfo
                ? JSON.parse(item.projectInfo)
                : { typeDetail: '', projectSubName: '', projectNo: '', projectRemark: '' }
        })
        tableData.value = res.data
        total.value = res?.count
    } catch (error) {
        console.error('获取数据失败:', error)
        ElMessage.error('获取数据失败')
    } finally {
        searchLoading.value = false
    }
}

// 搜索相关方法
const handleSearch = () => {
    currentPage.value = 1 // 重置页码

    console.log("保存当前搜索条件", searchForm)
    store.setSearchForm(searchForm)
    getDashedData()
}

const handleReset = () => {
    searchFormRef.value?.resetFields()
    Object.assign(searchForm, {
        taskName: '',
        projectSubName: '',
        projectNo: '',
        ownerNames: '',
        taskLabel: '',
        typeDetail: '',
        taskContent: '',
        taskStatus: '',
        planStartTimeRange: [],
        planEndTimeRange: [],
        createTimeRange: [],
        progressRange: [0, 100],
    })

    // 确保时间范围字段重置后是数组
    searchForm.planStartTimeRange = []
    searchForm.planEndTimeRange = []
    searchForm.createTimeRange = []

    handleSearch()
}

const toggleSearchExpand = () => {
    searchExpanded.value = !searchExpanded.value
}

// 表格操作方法（保持不变）
const handleAdd = () => {
    formData.value = {
        projectName: '',
        taskName: '',
        planStartTime: '',
        planEndTime: '',
        taskContent: '',
        taskLabel: '',
        progress: 0,
        startTime: '',
        endTime: '',
        taskStatus: '未开始',
        parentId: 0,
        isCopy: 1,
        projectInfo: {
            typeDetail: '',
            projectSubName: '',
            projectNo: '',
            projectRemark: '',
        },
    } // 清空表单数据
    formVisible.value = true
}

const handleEdit = (row: any) => {
    formData.value = { ...row, isCopy: 2 } // 复制行数据到表单
    console.log(formData.value ," 这是用ref的形式 不是reactive")
    formVisible.value = true
}





const handleSizeChange = (val: number) => {
    pageSize.value = val
    getDashedData()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    getDashedData()
}

const handleFormSubmit = async (formData: any, visible: boolean) => {
    try {
        if (formData.id) {
            if (formData.isCopy == 2) {
              
             
                const thisPar = {...formData}
                  console.log(thisPar,"121323")
                await addTeamRelationProject(thisPar)
            }
        
        } 
        
        await getDashedData() // 重新加载数据
        ElMessage.success('操作成功')
        formVisible.value = visible
    } catch (error) {
        console.error('操作失败:', error)
        ElMessage.error('操作失败')
    }
}



// 组件挂载时先加载下拉数据，再加载表格数据
onMounted(async () => {
    // console.log('test teamPro activated',store)
    // searchForm.orgId =    localStorage.getItem('loginOrgId')?.toString()
    
    await fetchProjectOptions()  // 先获取下拉选项
    await getDashedData()              // 再获取表格数据


    const res = await getTeamLoadAll(
        {
        team_name :"" ,
        orgId: localStorage.getItem("loginOrgId").toString(),
    })
     teamList.value  = res.data
})

onDeactivated(()=>{
    // console.log("projectManage 页面被缓存 ")
})
</script>



<style scoped lang="scss">
.margin-r-4 {
    margin-right: 4px;
}

.table-header {
    margin-bottom: 12px;

    .toolbar-container {
        padding: 12px 16px 4px 16px;
        background: #f8f9fa;
        border-radius: 6px;
        border: 1px solid #e9ecef;

        .toolbar-main {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
        }

        .search-form {
            flex: 1;

            :deep(.el-form) {
                .el-form-item {
                    margin-right: 16px;
                    margin-bottom: 8px;

                    .el-form-item__label {
                        font-weight: 500;
                        color: #606266;
                        margin-right: 8px;
                    }
                }
            }
        }

        .expanded-search {
            margin-top: 6px;
            padding-top: 12px;
            border-top: 1px solid #e9ecef;
            width: 100%;

            :deep(.el-form) {
                .el-form-item {
                    margin-right: 24px;
                    margin-bottom: 8px;

                    .el-form-item__label {
                        font-weight: 500;
                        color: #606266;
                        margin-right: 8px;
                    }
                }

                .search-row {
                    display: flex;
                    flex-wrap: wrap;
                    align-items: center;
                    margin-bottom: 8px;

                    .el-form-item {
                        margin-right: 24px;
                        margin-bottom: 8px;
                    }
                }
            }
        }

        .toolbar-actions {
            display: flex;
            align-items: center;
            gap: 8px;
            flex-shrink: 0;

            .el-button {
                font-size: 14px;

                &.el-button--primary {
                    background: #409eff;
                    border-color: #409eff;
                }
            }

            .expand-toggle-btn {
                border: 1px solid #d9d9d9;
                background: #fff;
                color: #606266;
                transition: all 0.3s ease;

                &:hover {
                    border-color: #409eff;
                    color: #409eff;
                    background: #f0f8ff;
                }

                span {
                    margin-left: 4px;
                }

                .expand-icon {
                    transition: transform 0.3s ease;

                    &.expanded {
                        transform: rotate(180deg);
                    }
                }
            }

            .el-divider--vertical {
                height: 20px;
                margin: 0 8px;
            }
        }
    }
}

.pagination-container {
    margin-top: 16px;
    padding: 16px 0;
    text-align: right;
    display: flex;
    justify-content: flex-end;
    background: #fafbfc;
    border-radius: 8px;

    :deep(.el-pagination) {
        margin-left: auto;
    }
}

.table-container {
    overflow: hidden;
    padding: 0;
    background: #fff;
    border-radius: 8px;
    box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);

    :deep(.el-table) {
        border-radius: 8px;
        overflow: hidden;

        .el-table__header-wrapper {
            .el-table__header {
                th {
                    background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
                    color: #495057;
                    font-weight: 600;
                    border-bottom: 2px solid #dee2e6;
                }
            }
        }

        .el-table__body-wrapper {
            .el-table__body {
                tr {
                    transition: all 0.3s ease;

                    &:hover {
                        background: #f8f9ff;
                        transform: scale(1.01);
                    }

                    td {
                        border-bottom: 1px solid #f0f0f0;

                        .cell {
                            padding: 8px 12px;
                        }
                    }
                }
            }
        }
    }
}

.ba-table-box {
    background-color: #fff;
    border-radius: 8px !important;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
    overflow: hidden;
}

.small-panel-box {
    margin-top: 8px;
}

.small-panel {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    border-radius: 12px;
    padding: 25px;
    margin-bottom: 8px;
    color: white;
    position: relative;
    overflow: hidden;
    transition: all 0.3s ease;

    &::before {
        content: '';
        position: absolute;
        top: 0;
        right: 0;
        width: 100px;
        height: 100px;
        background: rgba(255, 255, 255, 0.1);
        border-radius: 50%;
        transform: translate(30px, -30px);
    }

    &:hover {
        transform: translateY(-5px);
        box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
    }

    &.user-reg {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    }

    &.file {
        background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    }

    &.users {
        background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
    }

    &.addons {
        background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
    }

    .small-panel-title {
        color: rgba(255, 255, 255, 0.9);
        font-size: 16px;
        font-weight: 500;
        position: relative;
        z-index: 1;
    }

    .small-panel-content {
        display: flex;
        align-items: flex-end;
        margin-top: 20px;
        color: white;
        position: relative;
        z-index: 1;

        .content-left {
            display: flex;
            align-items: center;
            font-size: 28px;
            font-weight: bold;

            .icon {
                margin-right: 15px;
                opacity: 0.9;
            }
        }

        .content-right {
            font-size: 18px;
            margin-left: auto;
            background: rgba(255, 255, 255, 0.2);
            padding: 4px 12px;
            border-radius: 20px;
            font-weight: 500;
        }

        .color-success {
            color: var(--el-color-success);
        }

        .color-warning {
            color: var(--el-color-warning);
        }

        .color-danger {
            color: var(--el-color-danger);
        }

        .color-info {
            color: var(--el-text-color-secondary);
        }
    }
}
</style>
