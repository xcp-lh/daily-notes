
<!--项目管理页面  ==>注意注释不要 写在template的同一行-->
<template> 
    <div class="default-main ba-table-box">
        <div class="small-panel-box"> 
            <el-row :gutter="8">
                <el-col :sm="12" :lg="6">
                    <div class="small-panel user-reg suspension" @click="openInProgressProjectDialog">
                        <div class="small-panel-title">进行中</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#8595F4" size="20" name="fa fa-line-chart" />
                                <el-statistic :value="inProgress" :value-style="statisticValueStyle" />
                            </div>
                  
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel file suspension" @click="openCompletelyProjectDialog">
                        <div class="small-panel-title">已完成</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#AD85F4" size="20" name="fa fa-file-text" />
                                <el-statistic :value="completed" :value-style="statisticValueStyle" />
                            </div>
                          
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel users suspension"  @click="openOverdueProjectDialog">
                        <div class="small-panel-title">超期项目</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#74A8B5" size="20" name="fa fa-users" />
                                <el-statistic :value="overDue" :value-style="statisticValueStyle" />
                            </div>
               
                        </div>
                    </div>
                </el-col>
                <el-col :sm="12" :lg="6">
                    <div class="small-panel addons suspension" @click="openDeletedProjectDialog">
                        <div class="small-panel-title">已关闭项目</div>
                        <div class="small-panel-content">
                            <div class="content-left">
                                <Icon color="#F48595" size="20" name="fa fa-object-group" />
                                <el-statistic :value="deletedCount" :value-style="statisticValueStyle" />
                            </div>
                       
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
                                    <el-input v-model="searchForm.taskName" clearable style="width: 180px" @keyup.enter="handleSearch" />
                                </el-form-item>
                                <el-form-item label="项目类型" prop="taskLabel" style="margin-left: 35px;">
                                    <el-select v-model="searchForm.taskLabel" clearable style="width: 180px">
                                        <el-option label="全部" value="" />
                                        <el-option label="二极管研发项目" value="二极管研发项目" />
                                        <el-option label="封装研发项目" value="封装研发项目" />
                                        <el-option label="MOS研发项目" value="MOS研发项目" />
                                        <el-option label="芯片其他研发项目" value="芯片其他研发项目" />
                                        <el-option label="设备导入项目" value="设备导入项目" />
                            
                                        <el-option label="电源研发项目" value="电源研发项目" />
                                    </el-select>
                                </el-form-item>
                                <el-form-item label="负责人" prop="ownerNames" style="margin-left: 35px;">
                                    <el-input v-model="searchForm.ownerNames" clearable style="width: 180px"   @keyup.enter="handleSearch"/>
                                </el-form-item>
                                <el-form-item label="管理负责人" prop="managerNames" >
                                    <el-input v-model="searchForm.managerNames" clearable style="width: 180px"  @keyup.enter="handleSearch" />
                                </el-form-item>
                                <el-form-item label="直属上级" prop="directSuperior" >
                                    <el-input v-model="searchForm.directSuperior" clearable style="width: 180px"   @keyup.enter="handleSearch"/>
                                </el-form-item>
                            <el-form-item label="项目简称" prop="projectSubName">
                                    <el-input v-model="searchForm.projectSubName" 
                                    clearable style="width: 180px" 
                                    @keyup.enter="handleSearch"/>
                                      <!-- <el-select 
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
                                        </el-select> -->
                                </el-form-item>
                                <el-form-item label="项目编号" prop="projectNo">
                                    <el-input v-model="searchForm.projectNo" clearable style="width: 180px"  @keyup.enter="handleSearch"/>
                                       <!-- <el-select 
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
                                    </el-select> -->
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
                                           <el-button type="primary" @click="importDialogVisible = true">
                                <el-icon>
                                    <RefreshLeft />
                                </el-icon>导入
                            </el-button>
                        <el-button type="primary" :loading="exportLoading" @click="handleExport" v-if="isShowDeleteButton" >
                            导出项目树Excel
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
                            <el-button type="primary"  v-if="isShowDeleteButton" @click="handleAdd">
                                <el-icon>
                                    <Plus />
                                </el-icon>新增项目
                            </el-button>
                        </div>
                    </div>

                    <!-- 展开的高级查询条件 - 占据整个工具栏宽度 -->
                    <div v-show="searchExpanded" class="expanded-search">
                        <el-form :model="searchForm" ref="searchFormRef" :inline="true" label-width="auto">
                            <div class="search-row">
 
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

            <!-- 表格主体  stripe  -->
            <el-table 
           
            :data="tableData"  :native-scrollbar="true"
            border 
            :row-class-name="tableRowClassName"
            style="width: 100%"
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
         
                <el-table-column 
                prop="planStartTime"
                 label="计划开始时间"
                  sortable 
                  width="150"
                   show-overflow-tooltip />
                <el-table-column prop="planEndTime" label="计划结束时间" width="150" show-overflow-tooltip />
                <el-table-column prop="progress" label="进度">
                    <template #default="scope"> {{ scope.row.progress }}% </template>
                </el-table-column>
                <el-table-column 
                prop="createTime"
                 label="开始时间" 
                 width="150" 
                 sortable
                 show-overflow-tooltip />
                <el-table-column prop="taskStatus" label="任务状态" width="90" />
                <el-table-column prop="timeProgress" label="时间进度" width="100" show-overflow-tooltip>
                    <template #default="scope">
                        <el-progress :percentage="scope.row.timeProgress"
                            :status="scope.row.timeProgress > 100 && scope.row.taskStatus == '进行中' ? 'exception' : ''" />
                    </template>
                </el-table-column>
                <el-table-column prop="projectRemark" label="项目说明" width="120" show-overflow-tooltip>
                    <template #default="scope">
                        {{ scope.row.projectInfo.projectRemark || '-' }}
                    </template>
                </el-table-column>
                <el-table-column label="操作" width="320" fixed="right" align="center">
                    <template #default="scope">
                        <el-button type="primary" size="small" plain :icon="SetUp"
                            @click="router.push(`/admin/auth/group?projectId=${scope.row.id}`)">详情</el-button>
                        <el-button type="primary" size="small" plain :icon="Edit"
                            @click="handleEdit(scope.row)">编辑</el-button>

                        <el-button   v-if="isShowDeleteButton" type="success" size="small" plain :icon="CopyDocument"
                            @click="handleCopy(scope.row)">复制</el-button>
                   
                        <el-button v-if="isShowDeleteButton" type="danger" size="small" plain :icon="Delete"
                            @click="handleDelete(scope.row)">删除</el-button>

                            <!--传产品名称-->
                    <el-button type="primary" size="small" plain :icon="SetUp"
                            @click="router.push(`/admin/productReoprt?productNames=${scope.row.productNames}`)">报表</el-button>
                       
                    </template>
                </el-table-column>
            </el-table>

            <!-- 分页 -->
            <div class="pagination-container">
                <el-pagination v-model:current-page="currentPage" v-model:page-size="pageSize" :total="total"
                    :page-sizes="[10, 20, 50, 100,500,1000]" layout="total, sizes, prev, pager, next"
                    @size-change="handleSizeChange" @current-change="handleCurrentChange" />
            </div>
        </div>
        <!-- 新增项目表单 -->
        <PopForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />

                    <!-- 研发项目--超期项目列表弹窗 -->
<el-dialog
  v-model="overdueDialogVisible"

 :title="`${dialogText}`"
  width="45%"
  top="10vh"
  append-to-body
  :close-on-click-modal="false"
>
  <!-- 固定表头表格       :data="overdueTableDataTemp"
      border
      stripe
      height="100%"
      :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }" -->
  <div class="overdue-table-wrapper">
    <el-table
        stripe
            row-key="id"
            lazy
            :data="overdueTableDataTemp"
            :load="loadChildren"
            :tree-props="{ children: 'children' ,hasChildren:'hasChildren'}"
            :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
    >
                <el-table-column
                    v-for="(item, index) in columns"
                    :key="index"
                    :prop="item.prop"
                    :label="item.label"
                    :width="item.width"
                    :formatter="item.formatter"
                    :fixed="item.fixed"
                    :show-overflow-tooltip="item.showOverflowTooltip"
                >
                
                    <template #default="scope">
                        
                   
                              <a   v-if="item.prop === 'taskName'"
                           
                            href="javascript:;" 
                            :style="{
                                cursor:dialogLoading ? 'not-allowed':'pointer',
                                color:dialogLoading ? '#999' :'#409eff',
                            pointerEvents:dialogLoading? 'none':'auto'}"
                            
                            @click="handleLotClick(scope.row)">
                            
                              
                            {{ scope.row.taskName }}

                            
                            </a>
                     
                               
                  
               
                    
                    </template>
                </el-table-column>

    </el-table>
  </div>

  <!-- 分页   @size-change="getOverdueProjectList"
      @current-change="getOverdueProjectList" -->
  <div class="pagination-overdue">
    <el-pagination
      v-model:current-page="overdueCurrentPage"
      v-model:page-size="overduePageSize"
      :total="overdueTotal"
      layout="total, sizes, prev, pager, next"
    
    />
  </div>
</el-dialog>

  <!-- Import Dialog Wrapper -->
    <el-dialog
      v-model="importDialogVisible"
      title="导入 Excel 任务数据"
      width="60%"
      destroy-on-close
    >
      <!-- Listen to the custom @on-success event from the child component -->
      <ExcelImport @on-success="handleImportSuccess" />
      
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="importDialogVisible = false">取消</el-button>
          <el-button 
            type="primary" 
            :loading="apiLoading" 
            :disabled="tempImportData.length === 0"
            @click="submitToBackend"
          >
            确认导入并提交后端
          </el-button>
        </div>
      </template>
    </el-dialog>
    
    </div>


</template>

<script setup lang="ts">

defineOptions({ name: 'projectManage'})
import { ref, onMounted, reactive,onDeactivated } from 'vue'
import dayjs from 'dayjs'
import { useRouter } from 'vue-router'
import { userProjectManageStore } from '/@/stores/projectManage'
const router = useRouter()
const store = userProjectManageStore()

import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Edit, Delete, Search, CopyDocument, SetUp, RefreshLeft, ArrowDown } from '@element-plus/icons-vue'

import PopForm from './popForm.vue'
// import ExcelImport from './ExcelImport.vue' // Adjust your import path

import ExcelImport  from '/@/components/ExcelImport/index.vue'
import { addProject, updateProject,loadChildrenApi, deleteTask,getProjectSatistics, getProjectList, copyProject, 
    getProjectListTestAsync ,exportProjectMultiSheet
,ExImportSheets
} from '/@/api/backend/taskManage/list'
// import { storeToRefs } from 'pinia'

// 统计数据
const inProgress = ref(0)
const completed = ref(0)
const overDue = ref(0)
const deletedCount = ref(0)
const deletedTable = ref([]) 
const statisticValueStyle = ref({ fontSize: '18px' })


// ===================== 超期项目弹窗 =====================
const dialogLoading = ref(false);
const overdueDialogVisible = ref(false) // 弹窗显示
const dialogText= ref('') 
const overdueTableData = ref([]) // 列表数据
const overdueTableData2 = ref([]) 
const overdueTableData3 = ref([]) 
const overdueTableDataTemp = ref([])
const overdueCurrentPage = ref(1)
const overduePageSize = ref(1000)
const overdueTotal = ref(0)


// Dialog toggle and loading state
const importDialogVisible = ref(false)
const apiLoading = ref(false)

// Temporary holder for the uploaded flat data
const tempImportData = ref<any[]>([])

const exportLoading = ref(false)

// Step 1: Capture the data payload emitted from the child component
const handleImportSuccess = (parsedData: any[]) => {
  tempImportData.value = parsedData
  ElMessage.info(`准备提交 ${parsedData.length} 条扁平化任务数据...`)
}

// Step 2: Simulate backend API submission using a Mock Promise
const submitToBackend = async () => {
  if (tempImportData.value.length === 0) return

  apiLoading.value = true
  
  try {
    // Simulated Post Payload
    console.log(tempImportData.value,'--- Sending JSON to Backend API ---')
    // console.log(JSON.stringify(tempImportData.value, null, 2))

    // Fake Axios API call with a 1.5-second latency
    // await new Promise((resolve) => setTimeout(resolve, 1500))


    await ExImportSheets({Items:tempImportData.value ,OrgId:localStorage.getItem('loginOrgId')?.toString()})
    ElMessage.success('后端 API 调用成功，数据已安全存入数据库！')
    
    // Refresh your list view locally with the new imported data
    // tableData.value = [...tableData.value, ...tempImportData.value]
    
    // Close the modal and clean temp buffer
    importDialogVisible.value = false
    tempImportData.value = []
    handleSearch()
  } catch (error) {
    ElMessage.error('API 传输报错异常')
  } finally {
    apiLoading.value = false
  }
}

/**
 * 导出处理：先确认弹窗
 */
const handleExport = async () => {
  try {
    await ElMessageBox.confirm(
      '确认要导出全部项目树数据吗？数据量大时导出会耗时较长，请耐心等待。',
      '导出确认',
      {
        confirmButtonText: '确认导出',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )
  } catch {
    // 用户点取消，直接return
    return
  }

  exportLoading.value = true
  try {
    const res: Blob = await exportProjectMultiSheet({orgId:localStorage.getItem('loginOrgId')?.toString()})

    // 从blob创建下载链接
    const blob = new Blob([res], {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    })
    const url = URL.createObjectURL(blob)

    const a = document.createElement('a')
    a.href = url
    // 后端文件名示例：项目树导出_20260828153022.xlsx
    // 前端可以自定义文件名，也可以读取response‑header拿后端返回文件名
    a.download = `项目树导出_${new Date().toLocaleString()}.xlsx`
    document.body.appendChild(a)
    a.click()

    // 释放资源
    document.body.removeChild(a)
    URL.revokeObjectURL(url)

    ElMessage.success('导出成功')
  } catch (err) {
  console.error('导出失败：', err)  
    ElMessage.error('导出失败，请检查网络或后台日志')
  } finally {
    exportLoading.value = false
  }
}

// 打开弹窗
const openOverdueProjectDialog = () => {
  overdueCurrentPage.value = 1
  overdueDialogVisible.value = true
   overdueTableDataTemp.value =overdueTableData.value 
  dialogText.value = "超期项目"
//   getOverdueProjectList()
   overdueTotal.value = overdueTableData.value.length
}

const openInProgressProjectDialog = () => {
  overdueCurrentPage.value = 1
  overdueDialogVisible.value = true
  dialogText.value = "进行中项目"
  overdueTableDataTemp.value =overdueTableData2.value 
  inProgress.value = overdueTableData2.value.length
  overdueTotal.value = overdueTableData2.value.length
//   getOverdueProjectList()
}
const openCompletelyProjectDialog = () => {
  overdueCurrentPage.value = 1
  overdueTableDataTemp.value =overdueTableData3.value 
  overdueDialogVisible.value = true
    completed.value = overdueTableData3.value.length
  dialogText.value = "已完成项目"
   overdueTotal.value = overdueTableData3.value.length
//   getOverdueProjectList()
}

const openDeletedProjectDialog = () => {
  overdueCurrentPage.value = 1
  overdueTableDataTemp.value = deletedTable.value 
  overdueDialogVisible.value = true
    deletedCount.value = deletedTable.value.length
  dialogText.value = "已关闭项目"
   deletedCount.value = deletedTable.value.length

}


const columns = [
    {
        label: '项目名称',
        prop: 'taskName',
        width: '420px',
        showOverflowTooltip: true,
    },
    {
        label: '负责人',
        prop: 'ownerNames',
        showOverflowTooltip: true,
    },

    {
        label: '计划结束时间',
        prop: 'planEndTime',
        width: '160px',
        showOverflowTooltip: true,
    },
    {
        label: '逾期天数',
        prop: 'taskStatus',
        formatter: (row: any) => {
            if(row.taskStatus==="已完成")  return '-'

            const now = dayjs()

      
                const itemCycle1 =  dayjs( dayjs(row.planEndTime).format('YYYY-MM-DD')) 
      
                const itemCycle = itemCycle1.diff(now,'day')
                //    const itemCycle = now.diff(itemCycle1,'day')
                if(itemCycle < 0){
                       return itemCycle +"天"
                }
             
                return '-'
 
        },
    },

]

const loadChildren = async(row,treeNode,resolve) =>{
   

   try{
      const t = await loadChildrenApi(
        { 
            id : row.id , 
            allDataFlag :"2",
            taskStatus :"超期",//只查超期的子任务
            orgId : localStorage.getItem('loginOrgId')?.toString(),
            taskLevel : row.taskLevel
        })
     
     console.log(t ,"loadChildren")
     resolve(t.data)
   }catch(error){
    console.error("加载子节点失败")
    resolve([])
   }
}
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
    orgId:'',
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
const pageSize = ref(50)
const total = ref(0)
// The code didn't work  ( I tested)
const isShowDeleteButton = ref(false)
const formVisible = ref(false)
const formData = ref({
    projectName: '',
    taskName: '',
    planStartTime: '',
    current_level: '',
    product_type: '',
    voltage_level: '',
    planEndTime: '',
    taskContent: '',
    non_productNames:'',
    orgId: localStorage.getItem('loginOrgId')?.toString(),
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

const tableRowClassName = ({ row ,index}) =>{  
    // if(row.bak2 ===""){
    //     return 'warning-row'  // 返回定义的css类名.
    // }

    // console.log("有用，但是目前不用")
    // return 'warning-row'  //     The code worked . 
     return '' 
}


// jump to Gantt chart interface
const handleLotClick = async (row:any) => {

    if(row.taskLevel >1) {
        ElMessage.info("请选择项目节点跳转至GANTT")
        return 
    }
    if(row.isDelete){

        ElMessage.info("已删除项目无法查询")
        return  
    }
    
    dialogLoading.value = true; // 弹窗加载状态置为true
    console.log("jump to Gantt chart interface")

  try {

    overdueDialogVisible.value = false


    router.push(`/admin/auth/group?projectId=${row.id}`)
    dialogLoading.value = false
  } catch (error) {
    console.error('AAA', error);

  } finally {

  }
}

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

        const resSatistics = await getProjectSatistics({
                orgId:searchForm.orgId,
                allDataFlag:"2"
          })  
       
          if(resSatistics.code === 200){
                inProgress.value = resSatistics.data.inProgress
                completed.value = resSatistics.data.completed 
                overDue.value = resSatistics.data.overDue 
                overDue.value = resSatistics.data.overDue 

                overdueTableData.value = resSatistics.data.overDueList 
                // overdueTableData2.value = resSatistics.data.inProgressList 
                // overdueTableData3.value = resSatistics.data.completedList 

                let cu_Index =1
                overdueTableData.value.forEach(element => {
                    element.taskName = cu_Index+"."+element.taskName
                    cu_Index++

                  
                })


                let cu2_Index =1
                overdueTableData2.value = resSatistics.data.inProgressList 

                overdueTableData2.value.forEach(element => {
                    element.taskName = cu2_Index+"."+element.taskName
                    cu2_Index++

                })

                let cu3_Index =1
                overdueTableData3.value = resSatistics.data.completedList 
                
                overdueTableData3.value.forEach(element => {
                    element.taskName = cu3_Index+"."+element.taskName
                    cu3_Index++

                })
                 overdueTotal.value = resSatistics.data.overDueList.length// 总数设为15
               
                 deletedTable.value = resSatistics.data.deletedList 
                 deletedCount.value = resSatistics.data.deletedList.length
          }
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
          current_level: '',
        product_type: '',
        voltage_level: '',
        orgId: localStorage.getItem('loginOrgId')?.toString(),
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
    // console.log(formData.value ," 这是用ref的形式 不是reactive")
    formVisible.value = true
}

const handleCopy = (row: any) => {
    formData.value = { ...row, isCopy: 3 } // 复制行数据到表单
    console.log(formData.value ,"copyData")
    formVisible.value = true
}

const handleDelete = async (row: any) => {
    try {
        await ElMessageBox.confirm('确定要删除这条记录吗？', '提示', {
            type: 'warning',
        })
        await deleteTask([row.id])
        ElMessage.success('删除成功')
        getDashedData() // 重新加载数据
    } catch {
        // 用户取消删除
    }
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
                // console.log(formData.isCopy,"编辑项目来这里了应该")
                if(formData.ownerNames.length > 0 && formData.ownerList.length > 0){
                    if( formData.ownerNames.length  != formData.ownerList.length){
                        if(formData.ownerNames.length <  formData.ownerList.length){
                             let newArray = formData.ownerList.slice(0,-1);
                             formData.ownerList = newArray
                            //  console.log(newArray,"1111")
                        }
                    }
                }
                await updateProject({
                    ...formData,
                    projectInfo: JSON.stringify(formData.projectInfo),
                    ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
                })
            } else {
                // 复制项目接口的逻辑
                // if (typeof formData.ownerList === 'string') {
                //     formData.ownerList = formData.ownerList
                //         .split(',')
                //         .map((s: string) => s.trim())
                //         .filter((s: string) => s !== '')

                //     console.log( formData.ownerList , " ownerList 有问题吧 ？这是string?")
                // }

                if (typeof formData.ownerNames === 'string') {
                    let strOne = formData.ownerNames
                        .split(',')
                        .map((s: string) => s.trim())
                        .filter((s: string) => s !== '')

                        formData.ownerNames = strOne
                        console.log( formData.ownerNames , "ownerNames")
                }

                 if (typeof formData.managerNames === 'string') {
                    let strOneT = formData.managerNames
                        .split(',')
                        .map((s: string) => s.trim())
                        .filter((s: string) => s !== '')

                        formData.managerNames = strOneT
                        console.log( formData.managerNames , "managerNames")
                 }

                if (typeof formData.chipMakingNames === 'string') {
                    let strThree = formData.chipMakingNames
                        .split(',')
                        .map((s: string) => s.trim())
                        .filter((s: string) => s !== '')

                        formData.chipMakingNames = strThree
                                            console.log( formData.chipMakingNames , "chipMakingNames")
                }

                let params = {
                    ...formData,
                    ProjectName: formData.taskName,
                    ProjectId: formData.id,
                    projectInfo: JSON.stringify(formData.projectInfo),
                }

                console.log(params ,"整个复制项目的参数")
                await copyProject(params)   //复制项目
            }
        } else {
            let octDATA  ={
                ...formData,
                projectInfo: JSON.stringify(formData.projectInfo),
                ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
                managerList: typeof formData.managerList === 'string' ? formData.managerList : formData.managerList.join(),
            }

            // console.log(octDATA ,"测试参数不正确")
            await addProject(octDATA)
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
    console.log('projectManage activated',store)
    searchForm.orgId =    localStorage.getItem('loginOrgId')?.toString()

    //这里要注意 这个字符串false的小问题 。
    if(localStorage.getItem('isAdministrators') ==='false')   isShowDeleteButton.value  =false
    else  isShowDeleteButton.value  =true


    // console.log('AAAAAAAAAAAA',      isShowDeleteButton.value )
    await fetchProjectOptions()  // 先获取下拉选项
    await getDashedData()              // 再获取表格数据
})

onDeactivated(()=>{
    console.log("projectManage 页面被缓存 ")
})
</script>



<style scoped lang="scss">
.ba-table-box {
    background-color: #fff;
    border-radius: 8px !important;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
    overflow: hidden;
    padding: 16px;
}

.small-panel-box {
    margin-bottom: 16px;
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
    }
}

.table-container {
    background: #fff;
    border-radius: 8px;
    box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
    height: calc(100vh - 280px);
    display: flex;
    flex-direction: column;
    overflow: hidden;
}

.table-header {
    padding: 12px 16px;
    border-bottom: 1px solid #e9ecef;

    .toolbar-container {
        .toolbar-main {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            margin-bottom: 8px;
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

        .toolbar-actions {
            display: flex;
            align-items: center;
            gap: 8px;
            flex-shrink: 0;

            .el-button {
                font-size: 14px;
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

        .expanded-search {
            margin-top: 12px;
            padding-top: 12px;
            border-top: 1px solid #e9ecef;

            :deep(.el-form) {
                .search-row {
                    display: flex;
                    flex-wrap: wrap;
                    align-items: center;
                    margin-bottom: 8px;

                    .el-form-item {
                        margin-right: 24px;
                        margin-bottom: 8px;

                        .el-form-item__label {
                            font-weight: 500;
                            color: #606266;
                            margin-right: 8px;
                        }
                    }
                }
            }
        }
    }
}

.table-wrapper {
    flex: 1;
    overflow: auto;
    padding: 0 16px;
}

:deep(.el-table .warning-row){
    --el-table-tr-bg-color: #fdf6ec;
    background-color: #8aebf0 !important;
}
.pagination-container {
    flex-shrink: 0;
    padding: 16px;
    text-align: right;
    background: #fafbfc;
    border-top: 1px solid #e9ecef;

    :deep(.el-pagination) {
        margin-left: auto;
    }
}

// 表格样式优化
:deep(.el-table) {
    width: 100%;
    height: 100%;
    --el-table-header-text-color: #495057;
    --el-table-row-hover-bg-color: #f8f9ff;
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

/* 超期项目弹窗表格样式 - 固定表头 */
.overdue-table-wrapper {
  height: 550px;
  overflow: hidden;
  margin-bottom: 10px;
}
.overdue-table-wrapper .el-table {
  height: 100%;
}
.pagination-overdue {
  text-align: right;
  margin-top: 10px;
}
</style>