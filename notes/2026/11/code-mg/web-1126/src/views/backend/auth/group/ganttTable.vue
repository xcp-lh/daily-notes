
<template>
    <div style="background-color: white">
        <!-- 老板要求日历组件在 甘特图组件的上方-->
                    <div class="time-box">
                <el-form :model="search" inline>
                    <el-form-item>
                        <span class="el-form-item__label">项目选择：</span>
                        <!-- 这里不能加 clearable  因为业务要求必须默认一个project -->
                        <el-select
                            v-model="fullData.selectedProject"
                            filterable
                            style="width: 260px"
                            placeholder="请选择项目"
                            @change="handleProjectChange"
                            @search="handleProjectSearch"
                        >
                            <el-option v-for="item in fullData.projectOptions" :key="item.value" :label="item.label" :value="item.value" />
                        </el-select>
                    </el-form-item>
                    <el-form-item v-if="getCurrentProjectOwners()">
                        <span class="el-form-item__label">负责人：</span>
                        <div class="project-owners">
                            <el-tag v-for="owner in getCurrentProjectOwners()" :key="owner" type="primary" size="small" class="owner-tag">
                                {{ owner }}
                            </el-tag>
                        </div>
                    </el-form-item>
                    <el-form-item v-if="getCurrentManagerOwners()">
                        <span class="el-form-item__label">管理负责人：</span>
                        <div class="project-owners">
                            <el-tag v-for="owner in getCurrentManagerOwners()" :key="owner" type="primary" size="small" class="owner-tag">
                                {{ owner }}
                            </el-tag>
                        </div>
                    </el-form-item>
             
                    <el-form-item>
                        项目类型：
                        <!-- <el-input v-model="fullData.taskLabel" placeholder="请输入项目类型" style="width: 200px" /> -->
                        <el-select v-model="fullData.taskLabel" 
                        clearable
                        placeholder="请选择项目类型">
                            <el-option v-for="item in projectTypeList" :key="item.value" :label="item.label" :value="item.value"></el-option>
                        </el-select>
                        <!--换成下拉选项-->
                      
                    </el-form-item>
                        <el-form-item label="管理负责人" prop="managerNames" >
                            <el-input v-model="fullData.managerNames" clearable style="width: 180px" />
                        </el-form-item>
                        <el-button size="default" type="primary" @click="handleSearch" style="margin-left: 10px;">
                            搜索
                        </el-button>
                  
                  
                </el-form>
            </div>
        <calendarTodo :projectId="fullData.selectedProject" />
        
      
            <!-- 统计数字行：核心新增部分 -->
        <div class="stats-container">

              <!-- <div>
                <el-button size="default" type="primary" @click="handleFormReport">
                            报告上传
                </el-button>
              </div> -->
            <div
                class="stat-item"
                v-for="(item, index) in statsData"
                :key="index"
                :style="{ '--color': item.color }"
                @click="handleStatClick(item)"
            >
                <span class="stat-label">{{ item.name }}</span>
                     
                <span class="stat-value">{{ item.value }}</span>
            </div>
            
        </div>

                <!-- ====================== vxe-grid 树形表格（v-bind 绑定） ====================== -->
        <div class="grid-wrapper" >
        <vxe-grid v-if="tableHeaderMode=='complex'"
            v-bind="gridOptions"
            :data="treeTableData"
            v-on="gridEvents"
            class="mygrid-style1"
        >
        
        
            <!-- 进度条插槽 -->
            <template #progressSlot="{ row }">
            <div style="display: flex; align-items: center; gap: 8px;">
                <div style="width: 100px; height: 8px; background: #f0f0f0; border-radius: 4px; overflow: hidden;">
                <div
                    style="height:100%; background:#409eff; border-radius:4px; transition: width 0.3s;"
                    :style="{ width: row.progress + '%' }"
                ></div>
                </div>
                <span style="font-size:12px">{{ row.progress }}%</span>
            </div>
            </template>
        </vxe-grid>
        </div>
            <div class="time-box">
                <el-form :model="search" inline>
                   
                       <el-form-item>
                        <span class="el-form-item__label">时间：</span>
                        <el-radio-group v-model="fullData.timeState">
                            <el-radio-button v-for="(time, t_index) in fullData.timeList" :key="t_index" :label="time.code" size="small" border>
                                {{ time.name }}
                            </el-radio-button>
                        </el-radio-group>
                    </el-form-item>
              
                    <!-- 新增表头切换按钮 -->
                <el-form-item>
                <span class="el-form-item__label">表头模式：</span>
                <el-radio-group v-model="tableHeaderMode" size="small" border @change="handleHeaderModeChange">
                    <el-radio-button label="simple">精简</el-radio-button>
                    <el-radio-button label="complex">复杂</el-radio-button>
                </el-radio-group>
                </el-form-item>
                  
                </el-form>
            </div>
        <div class="header-title">甘特图</div>
        <section class="my-gantt">
 
            <div ref="ganttContainer" class="gantt-container"></div>
        </section>


        <!-- 子任务 ,为什么不写弹窗组件写法？-->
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

 

        <dialogTimelIne ref="dialogTimelIneRef" 
        :detailData="detailData" 
         :necessaryData="necessaryData" 
         :approvalHistory="approvalHistory" 
          :linefilePath="linefilePath" />

          <!-- 参考绿色勾勾按钮的 2026年1月21日16:28:40 -->
        <TaskReportDialog ref="reportDialog"   v-model:visible="NEW_DialogVisible"/>
        <!-- 引入抽离的弹窗组件  2026年1月21日11:30:12  
         ++ 触发免上传按钮后 + 监听刷新事件 
        -->
            <ProductionExceptionDialog
                v-model="tableDialogVisible"
                :table-data="tableData"
                @refresh-table-data="fetchAbnormalTableData"
                :table-loading="tableLoading"
              
            />

        <New_Zero_TaskReportDialog
                v-model="zero_dialogVisible"
                :table-data="zero_tableData"
                @refresh-table-data="fetchAbnormalTableData"
                :table-loading="zero_tableLoading"
              
            />

         <TaskReportAbnormalDialog ref="reportAbnormalDialog"   v-model:visible="NEW_Abnormal_DialogVisible"/>
    <!-- <Zero_TaskReportDialog ref="reportDialogZero"   v-model:visible="zero_dialogVisible"/> -->
         <!-- -->
        <popupCutForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />
    </div>
</template>
<script setup>


import { ref, reactive, toRefs, onMounted,onActivated,onDeactivated, onUnmounted,watchEffect,nextTick, defineExpose, watch } from 'vue'

import dayjs from 'dayjs'
import { ElMessage } from 'element-plus'

import TaskReportDialog  from '/@/components/ReportPage/index.vue'
// import Zero_TaskReportDialog  from '/@/components/dialogTimelIne/index.vue'
import TaskReportAbnormalDialog  from '/@/components/ReportPage/abnoramlIndex.vue'
import { gantt } from 'dhtmlx-gantt'  //  甘特图引用
import 'dhtmlx-gantt/codebase/dhtmlxgantt.css'

import popupCutForm from "/@/views/backend/security/dataRecycleLog/popupForm.vue";

import ProductionExceptionDialog  from '/@/components/dialogTimelIne/ProductionExceptionDialog.vue'
import New_Zero_TaskReportDialog  from '/@/components/dialogTimelIne/NewAPQPDialog.vue'
import { useRoute } from 'vue-router'

const route = useRoute()

import { updateTask, addTask, decompositionProject,
    // getProjectDailyDetail,
    getProjectAPQPList,
    getProjectList, getProjectTasksAsync, taskDetail,getMesGanttList,loginToOA } from '/@/api/backend/taskManage/list'

import calendarTodo from './calendarTodo.vue'

import { getTaskSubmitLo,GetTaskLogById } from '/@/api/backend/taskManage/taskMains'

// import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'
import dialogTimelIne from '/@/components/dialogTimelIne/index0928.vue'
import Cookies from 'js-cookie'
import { useAdminInfo } from '/@/stores/adminInfo' 

import {  getAbnoramlOrdersList,getHoldDescriptionList,getTaskReportByType } from '/@/api/backend/taskManage/list'
import { ca, fa } from 'element-plus/es/locale/index.mjs'


const NEW_DialogVisible = ref(false)  //用于控制报告附件 弹窗
const NEW_Abnormal_DialogVisible = ref(false) 

const zero_dialogVisible = ref(false) 
const formVisible = ref(false)

const tableDialogVisible = ref(false)
const tableData = ref([])
const tableLoading = ref(false)

const zero_tableData = ref([])
const zero_tableLoading = ref(false)
const userInfo = useAdminInfo()

// 接收父组件传递的唯一标识（用于隔离实例，可选)
const dialogTimelIneRef = ref(null)
const currentPage = ref(1)
const pageSize = ref(10)
const detailData = ref('')

const necessaryData = {
    projectId :'',
    taskName:'',
    sort :0,
    taskId:'',
    ownerNames:'', //项目负责人
    productNos :''
}

const approvalHistory = ref([
    // {
    //     id: 1,
    //     operator: '张三（审批人）',
    //     action: '同意', // 同意/拒绝/完成
    //     time: '2024-09-28 10:20:30',
    //     remark: '内容符合要求，同意审批',
    // },
    // {
    //     id: 2,
    //     operator: '李四（提交人）',
    //     action: '提交',
    //     time: '2024-09-28 09:15:22',
    //     remark: '提交9月28日工作汇报',
    // },

])

// ====================== 核心：vxe-grid 配置（v-bind 绑定用） ======================
// ====================== Core：vxe-grid configuration（user for v-bind binding ） ======================
const gridOptions = reactive({
  border: true,
  cellClassName ({ row, column }) {
    if (column.field === 'taskName' ||column.field === 'planEndDate'  ) { //不固定字段就是正行
      if (row.taskName !='') {

        //  console.log(row,"CXY")
        if(row.progress === 98){
   
               return 'col-bigred'
        }
        if(row.isRedFlag){
            return 'col-red'
        }
        return ''
        
      } 

    }
    return null
  },
  height :700,
  stripe: true,
  loading:false,
  rowConfig:{
    isCurrent : true,
    isHover: true
  },
  seqConfig:{
    startIndex:100
  },
  size: 'small',
  rowId: 'id',
    columnConfig: {
    resizable: true
  },
  // 树形配置：默认展开所有 + 子字段children
  treeConfig: {
    children: 'children',
    expandAll: true,
    indent: 25,
     lazy: false          // 关闭懒加载 → 才能自动展开
  },
  // 表格列定义（JS 配置）
  columns: [
    {type :'seq' ,width:59},
    {
      field: 'taskName',
      title: '任务名称',
      width: 280,
    //   fixed :"left",
      treeNode: true // 树形节点（必须）
    },
    {
      field: 'taskContent',
      title: '具体实施内容',
      width: 180,
      align: 'center'
    },
    {
      field: 'assistantNames',
      title: '协助人',
      width: 80,
      align: 'center'
    },
       {
      field: 'progress',
      title: '进度',
      width: 180,
      align: 'center',
      slots: {
        default: 'progressSlot'
      }
    },
    {
      field: 'startDate',
      title: '开始日期',
      width: 130,
      align: 'center'
    },
    {
      field: 'planEndDate',
      title: '计划结束日期',
      width: 130,
      align: 'center'
    },
    {
      field: 'cycle',
      title: '周期',
      width: 50,
      align: 'center'
    },
    { field: 'subTime', title: '上报完成时间', width: 130, align: 'left' },
    {
      field: 'bak1',
      title: '审核人', showOverflow:true,
      width: 130,
      align: 'center'
    },
    {
      field: 'bak2',
      title: '审核时间',
      width: 130,
      align: 'center'
    },
    { field: 'completeStandard', title: '完成标准', width: 280, align: 'left' }, // 新增列
    { field: 'bak4', title: '待审核人', width: 130, align: 'left' },

 

  ]
})

const gridEvents ={
//         cellClick({ row,column ,$event}){
//   console.log("cAAAAAlick",row)
//   ElMessage.success(row.taskName)
//     } ,
cellDblclick ({ row,column ,$event}){
  console.log("click",row.id)
    // ElMessage.success("双击事件 Dbl")
        //   initDetail_Copy({ row})
                initDetail_Copy( row.id )
    } 
}

// const rowClickEvent =({row, rowIndex,$rowIndex,column,$event}) =>{
  
// }
// 树形表格数据
const treeTableData = ref([])

// 生成100-299字随机完成标准文本
const getStandardText = () => {
  const templates = [
    '1. 完成需求文档全部内容编写；2. 通过内部评审无重大问题；3. 接口文档同步更新；4. 测试用例覆盖率达到100%；5. 系统稳定性达标，无崩溃无异常；6. 数据准确性校验通过；7. 性能指标满足预设要求；8. 交付物完整可上线；9. 相关人员签字确认；10. 项目归档完成。',
    '需严格按照项目计划执行，确保所有任务节点按时交付，代码规范符合团队标准，功能测试全部通过，界面交互符合设计稿，用户体验达到预期，文档齐全且格式统一，安全漏洞扫描无高危风险，部署流程顺畅无阻碍，验收环节一次性通过，满足业务方全部使用场景与实际需求。',
    '完成模块开发、单元测试、集成测试、联调测试；修复所有已知BUG；提交完整版本包；输出操作手册、维护手册、部署手册；完成内部验收与客户验收；确保系统7*24小时稳定运行；数据迁移无误；日志完整；权限配置正确；业务流程闭环无断点。'
  ]
  return templates[Math.floor(Math.random() * templates.length)]
}

// 打开日期单元的任务详情
const openTodoDialog = (date) => {

    // ElMessage.success('打开新的任务详情页C')
    // currentDate.value = date
   
    zero_dialogVisible.value =  true
    // queryParms.month = date;
    // const dyData = initDataTest(date)
 const dyData = zero_fetchAbnormalTableData(date)
}

const zero_fetchAbnormalTableData =async()=>{

        try {
            zero_tableLoading.value = true
                const params = {
                ProjectId: fullData.selectedProject,//'9a9f21bf-8633-4718-99bd-7af99ef3f5af', //queryParms.projectId,
                page: currentPage.value,
                departmentType :1,
                limit: 199,//pageSize.value,
                key: '1111' //searchQuery.value,
            }
 
            var res =  await getProjectAPQPList(params)  

            if(res.code != 200) {
                ElMessage.error("获取MES数据失败")
                return 
            }

          
            zero_tableData.value = res.data || []
            // zero_tableDialogVisible.value = true
        } catch (err) {
            ElMessage.error('获取生产异常数据失败')
            console.error(err)
        } finally {
            zero_tableLoading.value = false
        }
}

const initDataTest =  (date) => { //点击具体日期只查当天的
    const params = {
        ProjectId: fullData.selectedProject,//'9a9f21bf-8633-4718-99bd-7af99ef3f5af', //queryParms.projectId,
        page: currentPage.value,
        departmentType :1,
        limit: 199,//pageSize.value,
        key: '1111' //searchQuery.value,
    }
 
     let returnData = []

     getProjectAPQPList(params).then(res =>{

        console.log("接口返回结果:" ,res.data)
        // returnData = res.data
          viewReports(res.data)
     }).catch(err =>{

        console.log("获取数据失败" ,err)
     })
    
    return returnData
}

const reportDialogZero = ref()  
function viewReports(data) {

    reportDialogZero.value.openDialog(data)
}


// 新增：表头模式（默认精简）
// const tableHeaderMode = ref('simple')
const tableHeaderMode = ref('complex')
// 新增：定义两套表头配置
const headerConfigs = {
  // 精简版（现有字段）
  simple: [
    {
      name: 'text',
      label: '任务名称',
      tree: true,
      width: 250,
      template: function (task) {
        const content = task.type === 'project' ? `<b>${task.text}</b>` : task.text

        //   const isOverdue = dayjs().isAfter(dayjs(task.start_date), 'day');
        // // const re =dayjs(task.start_date).format('YYYY-MM-DD')
        // if (isOverdue) {
        //     // return `<span ">${re}</span>`;
        //         return `<div style="color:red; font-weight:bold;" class="task-name-cell" data-task-id="${task.id}">${content}</div>`
        // }
            return `<div class="task-name-cell" data-task-id="${task.id}">${content}</div>`

    
      },
    },
    {
      name: 'start_date',
      label: '开始日期',
      align: 'center',
      width: 100,
      template: function (task) {
        // return dayjs(task.start_date).format('YYYY-MM-DD')
        // const isOverdue = dayjs().isAfter(dayjs(task.start_date), 'day');
        const re =dayjs(task.start_date).format('YYYY-MM-DD')
        // if (isOverdue) {
        //     return `<span style="color:red; font-weight:bold;">${re}</span>`;
        // }
        //   return task.start_date;
        return  re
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
    {
      name: 'progress',
      label: '进度',
      align: 'center',
      width: 250,
      template: function (task) {
        const parentStyle = `width: 150px; height: 8px; background-color: #f0f0f0; border-radius: 4px; position: relative;`
        const progressWidth = Math.round(task.progress * 150) + 'px'
        const progressStyle = `width: ${progressWidth}; background-color: #71ea35; height: 8px; position: absolute;left: 0; top: 0; border-radius: 4px;`
        return `<div class="progress-bar" style="${parentStyle}"><span style="${progressStyle}"></span></div><span style="display: inline-block;width: 30px;font-size: 12px">${Math.round(task.progress * 100)}%</span>`
      },
    },
    {
      name: '',
      label: '+',
      align: 'center',
      width: 200,
      template: function (task) {
        return `<div class="task-cuPlus-cell" data-task-id="${task.id}"> + </div>`
      },
    },
  ],
  // 复杂版（新增测试列）
  complex: [
        {
            name: 'text',
            label: '任务名称', 
            tree: true,
            width: 250,
            template: function (task) {
                const content = task.type === 'project' ? `<b>${task.text}</b>` : task.text
                return `<div class="task-name-cell" data-task-id="${task.id}">${content}</div>`
            },
        },
        {
            name: 'taskContent',
            label: '具体实施内容', 
            width: 300,
            template: function (task) {
                const content = task.type === 'project' ? `<b>${task.taskContent}</b>` : task.taskContent

                if(content == null) return ''
                return `<div class="task-content-x" data-task-id="${task.id}" >${content}</div>`
            },
        },
        {
            name: 'assistantNames',
            label: '协助人', 
            width: 120,
            template: function (task) {
                if(task.assistantNames ==null) return `<div ></div>`
                return `<div >${task.assistantNames}</div>`
            },
        },
        {
            name: 'start_date',
            label: '开始日期',
            align: 'center',
            width: 100,
            template: function (task) {
                const testDate =  dayjs(task.start_date).format('YYYY-MM-DD')
                // console.log(task,"1")// 这里取的都是计划时间
                return testDate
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
        {
            name: 'end_date',
            label: '周期',
            align: 'center',
            width: 70,
            template: function (task) {
                const itemCycle1 =  dayjs( dayjs(task.end_date).format('YYYY-MM-DD')) 
                const itemCycle2 =  dayjs( dayjs(task.start_date).format('YYYY-MM-DD'))
                // const itemCycle = task.end_date - task.start_date
                const itemCycle = itemCycle1.diff(itemCycle2,'day')
                return itemCycle + 1
            },
        },
        {
            name: 'completionStandard',
            label: '完成标准', 
            width: 200,
            template: function (task) {
                if(task.completionStandard ==null) return `<div ></div>`
                return `<div >${task.completionStandard}</div>`
            },
        },
        {
            name: 'bak1',
            label: '审核人', 
            width: 200,
            template: function (task) {
                if(task.bak1 ==null) return `<div ></div>`
                return `<div >${task.bak1}</div>`
            },
        },
      {
            name: 'bak2',
            label: '审核时间', 
            width: 200,
            template: function (task) {
                if(task.bak2 ==null) return `<div ></div>`

                // return `<div ></div>`
                return `<div >${task.bak2}</div>`
            },
        },
        {
            name: 'progress',
            label: '进度',
            align: 'center',
            width: 250,
            template: function (task) {


                const parentStyle = `width: 150px; height: 8px; background-color: #f0f0f0; border-radius: 4px; position: relative;`
                // 根据180宽度计算进度条宽度
                const progressWidth = Math.round(task.progress * 150) + 'px'
                const progressStyle = `width: ${progressWidth}; background-color: #71ea35; height: 8px; position: absolute;left: 0; top: 0; border-radius: 4px;`
                // 返回进度条
                return `<div class="progress-bar" style="${parentStyle}"><span style="${progressStyle}"></span></div><span style="display: inline-block;width: 30px;font-size: 12px">${Math.round(task.progress * 100)}%</span>`
            },
        },
               {
            name: '',
            label: '+',
            align: 'center',
            width: 100,
            template: function (task) {
                return `<div class="task-cuPlus-cell" data-task-id="${task.id}"> + </div>`
            },
        },
    ],
}

// 新增：表头模式切换处理函数
const handleHeaderModeChange = () => {
  if (ganttContainer.value && gantt) {
    // 更新甘特图列配置
    gantt.config.columns = headerConfigs[tableHeaderMode.value]

    const screenWith = window.innerWidth
    if(tableHeaderMode.value ==='complex'){
        console.log(screenWith,"屏幕宽度")
        gantt.config.grid_width = 1600
        console.log("tableHeaderMode.value ")
        // gantt.config.layout.cols[0].width = 600
    }
    else{
 
        gantt.config.grid_width = Math.min(screenWith * 0.6 ,800)

    }
    // 重新渲染甘特图
    gantt.render()
    ElMessage.success("切换成功")
  }
}

const statsData = ref([ //根据罗工需求2025年12月26日13:59:22 改写
  { name: 'APQP文件', value: 0, key: 'zero', color: '#409eff' }, //是字的数量导致 卡片的大小不一样吗
  { name: '其他部门报告总数', value: 0, key: 'one', color: '#409eff' },// 其他部门报告总数
  { name: '研发部门报告总数', value: 0, key: 'two', color: '#67c23a' },// 研发部门报告总数
  { name: '个人撰写报告总数', value: 0, key: 'three', color: '#e6a23c' }, // 个人撰写报告总数
   { name: '异常单报告数量', value: 0, key: 'exceptionReportTotal', color: 'red' },//罗工要求这个放在异常单总数的前面
  { name: '异常单总数', value: 0, key: 'exceptionTotal', color: 'red' },

  { name: '批次总数', value: 0, key: 'batchTotal', color: '#67c23a' },
  { name: '总片数', value: 0, key: 'pieceTotal', color: '#e6a23c' },
  
])

const taskForm = ref(null)
const currentParentId = ref('')
const linefilePath = ref('')

const dialogVisible = ref(false)
const taskInfo = ref({})
const isNewTask = ref(false)


const ganttContainer = ref(null)
// 关键标记：记录当前组件的gantt是否已初始化（避免keep-alive缓存导致重复初始化）
let isComponentGanttInitialized = false  //2025年12月12日18:35:36  这个的问题 ，不用这个了 ，我找到答案了  哈哈哈哈

// 记录当前组件的gantt容器DOM（避免全局gantt.$container指向错误）
let currentContainer = null


const formData = ref({}) 

const rowId = ref({ id: '', projectId: '',parentId:'' })



const handleFormSubmit = async (formData, visible) => {
    
    if (rowId.value) {
        // const api = formData.type === 'edit' ? mainUpdateTask : addTask
 
        //没有协助人填写时 就会join失败
        console.log(formData.assistantList ,"12")
        if(formData.assistantList ==null) formData.assistantList =""  //赋值为空  防止后续join失败

        let params ={
            ...formData,
            planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD HH:mm:ss'),
            planEndTime: dayjs(formData.planEndTime).format('YYYY-MM-DD HH:mm:ss'),
            // id: rowId.value?.id,
            id: rowId.value?.parentId,
            orgId:localStorage.getItem("loginOrgId")?.toString(),
            projectId: rowId.value.projectId,
            // parentId:rowId.value.parentId,
            ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
            // assistantList: typeof formData.assistantList === 'string' ? formData.assistantList : formData.assistantList.join(),
            assistantList: Array.isArray(formData.assistantList) ? formData.assistantList.join() : (formData.assistantList || ""),
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
        };
        const t = await decompositionProject(params)

            // console.log(t,"新增OK ?")
            if(t.code === 200){
                ElMessage.success("分解成功")
                    // await api(params)

                                // // 生成静态子任务
                        const newTask = {
                            id :rowId.value?.id,
                            text: formData.taskName,
                            start_date: formData.planStartTime,
                            duration: formData.progress,
                            parent: formData.parentId
                        }

                        gantt.addTask(newTask) // const newId = 
            }else{
                     ElMessage.success("分解失败")
            }

  

    }

    
    console.log("回调操作成功")
    //    updateGanttData()
          gantt.render()
    // ElMessage.success('回调操作成功')
    formVisible.value = visible
}

const handleEdit = async (taskId, type ="cutoff") => {  // (row: any, type: string) 
    const t = await taskDetail({ id: taskId}) // 这个taskId其实是父级ID
    const { filePath, taskName ,projectId} = t.result
    formVisible.value = true // 打开弹窗组件
    formData.value = {
        ...t.result,
        parentId:taskId,
        taskName,
        filePath: filePath
            ? JSON.parse(filePath).map((item) => {
                  return { name: item.fileName || item.name, url: item.filePath || item.url }
              })
            : [],
        type: type,
    }
    rowId.value = { id: Date.now() ,projectId :projectId ,parentId :taskId}
}

const initDetail = async (row) => {
    dialogTimelIneRef.value.showDialog()

    console.log(row,"是id 那这里是什么？")
    const params = {
        page: currentPage.value,
        limit: 300, //
        TaskId: row.id,
    }

    const tResult = await getTaskSubmitLo(params)
    detailData.value = tResult.data

    const historyResult = await GetTaskLogById(params)
    console.log(historyResult,"data")
    approvalHistory.value  = historyResult.data

    const tt = await taskDetail({ id: row.id })

    if(tt.result.projectId){
       
        necessaryData.projectId = tt.result.projectId
        necessaryData.productNos = tt.result.productNos
        necessaryData.taskName = tt.result.taskName
        necessaryData.ownerNames = tt.result.ownerNames
        necessaryData.sort = tt.result.sort
        necessaryData.taskId =  row.id
        // necessaryData.value.productNos = tt.result.productNos
        // if(tt.result.productNos){
        //     necessaryData.productNos = tt.result.productNos
        // }
    }

   
    if (tt.result.filePath) {
        linefilePath.value = JSON.parse(tt.result.filePath)
    }
}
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
    taskLabel: '',
    managerNames: '', //管理负责人
    timeState:  'year', //'month',
    demoData: { data: [] },
    selectedProject: '',
    originData: [],
    projectOptions: [],
    currentTasks: [], // 存储当前项目的任务
})

const reportDialog = ref()   // new 
const reportAbnormalDialog = ref()


const initDetail_Copy = async (id) => {
    dialogTimelIneRef.value.showDialog()

    console.log(id,"是id 那这里是什么？")
    const params = {
        page: currentPage.value,
        limit: 300, //
        TaskId: id,
    }

    const tResult = await getTaskSubmitLo(params)
    detailData.value = tResult.data

    const historyResult = await GetTaskLogById(params)

    approvalHistory.value  = historyResult.data

    const tt = await taskDetail({ id: id })

    if(tt.result.projectId){
       
        necessaryData.projectId = tt.result.projectId
        necessaryData.productNos = tt.result.productNos
        necessaryData.taskName = tt.result.taskName
        necessaryData.ownerNames = tt.result.ownerNames
        necessaryData.sort = tt.result.sort
        necessaryData.taskId =  id // row.id

    }

   
    if (tt.result.filePath) {
        linefilePath.value = JSON.parse(tt.result.filePath)
    }
}
// 初始化甘特图
const initGantt = async () => {
    // 等待DOM完全挂载
    await nextTick()

    if (!ganttContainer.value ) {
             console.log("个人甘特图===容器不存在或已初始化，直接返回")
      return // 容器不存在或已初始化，直接返回
    }
   

    // 强制设置容器样式
    ganttContainer.value.style.width = '100%'
    ganttContainer.value.style.height = '600px'
    // // 重新配置gantt（每次初始化都重置配置，避免冲突）
    // gantt.clearAll() // 清空旧数据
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
    gantt.config.columns = headerConfigs[tableHeaderMode.value]

    const currentDate = dayjs(); // 当前时间
    // ========== 新增：行样式判断逻辑 ==========
    //  task_row_class  ,这TMD 源码里面有 英文解释  specifies the CSS class that will be applied to the row of the timeline area
    // grid_row_class
    gantt.templates.grid_row_class = function(start, end, task) {  // specifies the CSS class that will be applied to a grid row

        // if(task.id =='bcf9eab1-040b-4370-b889-e03ecfcaf840'){
        //      console.log("实际完成实际",task)
        // }
       
            task.isRedFlag =false
        // 1. 检查任务是否有计划结束日期
        if (!task.end_date) return '';
        

         // 2. 转换为日期对象（根据实际字段格式调整，这里假设是 'YYYY-MM-DD' 格式）
        const planEndDate = dayjs(task.end_date);
        if (task.progress >= 1){ //进度大于100
            // 计划结束日期与实际完成日期对比
            // 如果实际完成日期 在计划结束日期内 则不显示红色背景 否则显示

            // const act1 = task.actuallyEndtime 
            // const act2 = task.end_date   
             const act1 =  dayjs( task.actuallyEndtime ) 
                        //   const act2 =  dayjs( task.end_date)
          


            // // 实际结束日期 大于 计划结束日期   OLD 
            //  if (act1.isAfter(planEndDate, 'day')) {
            //       return 'overdue-task-row';
            //  }

            if (act1.isAfter(planEndDate, 'day')) {
                //   return 'overdue-task-row';
                return '' //已完成的， 默认变为白色？？ 2026年4月14日10:17:48
             }
             else{
                return ''
             }
        }

        if(task.progress == 0.98){
             console.log(task,"nnnn")
             return 'overdue-task-rowbigred'; 
        }

  

        

        // 3. 判断：当前时间 > 计划结束日期 → 添加红色背景类
        if (currentDate.isAfter(planEndDate, 'day')) {
            // console.log(planEndDate,'处理成功了吗')
            //   console.log("gantt.templates.grid_row_class",task)
            task.isRedFlag =true

           
            return 'overdue-task-row'; // 自定义样式类名
        }
        
        return ''; // 无逾期则返回空
    };
 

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

        // console.log("gantt.templates.task_class")
        return task.type === 'project' ? 'gantt-project-task' : 'gantt-regular-task'
    }


    
    // 初始化甘特图
    gantt.init(ganttContainer.value)
    // 记录当前组件的容器和初始化状态
    currentContainer = ganttContainer.value
    isComponentGanttInitialized = true
    // console.log('【GanttPageA】甘特图初始化成功')

           // 确保 Gantt 初始化完成后绑定事件
    gantt.attachEvent('onGanttReady', function () {
        const container = gantt.$container

        // 鼠标悬停显示弹框
        container.addEventListener('mouseover', function (e) {
            const cell = e.target.closest('.task-name-cell')
            const cellX = e.target.closest('.task-content-x')
            if (cell) {
                const taskId = cell.getAttribute('data-task-id')
                const task = gantt.getTask(taskId)
                showCustomTooltip(task, cell)
            }

            if (cellX) {
                const taskId = cellX.getAttribute('data-task-id')
                const task = gantt.getTask(taskId)
                // showCustomTooltip(task, cell)
                // ElMessage.success("可以")
                 showCustomTooltipX(task, cellX)
            }
        })

        // 鼠标离开隐藏弹框
        container.addEventListener('mouseout', function (e) {
            if (e.target.closest('.task-name-cell')) {
                hideCustomTooltip()
            }

            if (e.target.closest('.task-content-x')) {
                hideCustomTooltip()
            }

        })

        
    })
    
    updateGanttData()
}

// ====================== 核心：甘特图数据 → 转换为树形表格数据（互相独立） ======================
const convertGanttToTreeData = (ganttTasks) => {
  if (!ganttTasks || ganttTasks.length === 0) return []

  // 1. 创建映射
  const taskMap = {}
  ganttTasks.forEach(task => {

    const itemCycle1 =  dayjs( dayjs(task.end_date).format('YYYY-MM-DD')) 
    const itemCycle2 =  dayjs( dayjs(task.start_date).format('YYYY-MM-DD'))
    const itemCycle = itemCycle1.diff(itemCycle2,'day');
        
    
    if(task.isRedFlag ==true){
            console.log("popop")
    }else{
        //   console.log(task.isRedFlag,"AAAAA")
    }

    // console.log(task ,"进度")
    // if(task.parent !="0" && task.progress< 99){
         
    // }else{
            taskMap[task.id] = {
            id: task.id,
            taskName: task.text || '未命名任务',
            taskContent:task.taskContent,
            startDate:    dayjs(task.start_date).format('YYYY-MM-DD') || '',
            planEndDate:   dayjs(task.end_date).format('YYYY-MM-DD') || '',
            //   test_EndData :    dayjs(task.end_date),
            //   actuallyEndtime:task.endTime,
            isRedFlag :task.isRedFlag,
            cycle : itemCycle + 1,
            progress: Math.round((task.progress || 0) * 100), // 转为百分比
            bak1 :task.bak1,
            bak2 :task.bak2,
            bak4 :task.bak4, //当前审核人 大于99
            subTime : task.subTime,
            assistantNames: task.assistantNames,
            completeStandard:  task.completionStandard  ,// 测试数据getStandardText(),
            children: []
            }
    // }

  })

  // 2. 构建三层树形结构
  const treeData = []
  ganttTasks.forEach(task => {
    const node = taskMap[task.id]
    if (task.parent == 0 || !task.parent) {
        if(task.progress < 0.99 ){ // task都是共用的,node 只是vxe-table-tree的
            node.bak1 ="" //还没审核，不显示
        }
       treeData.push(node) // 根节点
    } else {
        if(task.progress < 0.99){
             node.bak1 =""
        }
        //    console.log(task.progress ,"OK")
            const parent = taskMap[task.parent]
            if (parent) parent.children.push(node)
        // }

    }
  })

  return treeData
}


// ====================== 监听甘特图数据变化，自动更新表格（完全独立） ======================
watch(
  () => fullData.currentTasks,
  (newVal) => {
    if (newVal && newVal.length > 0) {
      treeTableData.value = convertGanttToTreeData(newVal)
    }
  },
  { deep: true }
)

// 打开甘特图的报告附件
const openReoprtFile = (reportType) => {

    NEW_DialogVisible.value =  true
     const params = {
        ProjectId: fullData.selectedProject,
        //  ProjectId:pName[0].label,
        // StartTime: date,
        // EndTime: date+" 23:59:59",
        // page: 1,
        reportType :reportType, //其他部门报告
        // limit: 199,//pageSize.value,
        // key: '',
    }

     let returnData = []
    // console.log(params,"请求详细信息参数")
    // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理

     getTaskReportByType(params).then(res =>{

        console.log("接口返回结果:" ,res.data)
        // returnData = res.data
        //   viewReports(res.data)
           reportDialog.value.openDialog(res.data)
     }).catch(err =>{

        console.log("获取数据失败" ,err)
     })
    
    return returnData
  
}

const openAbnormalReoprtFile = () => {
    NEW_Abnormal_DialogVisible.value =  true
     const params = {
        ProjectId: fullData.selectedProject,
        reportType :4, // MES 异常单报告数量
    }

     let returnData = []
  
     getAbnoramlOrdersList(params).then(res =>{

        // console.log("接口返回结果:" ,res.data)
       
           reportAbnormalDialog.value.openDialog(res.data)
     }).catch(err =>{

        console.log("获取数据失败" ,err)
     })
    
    return returnData
  
}

const handleStatClick = async(item) => {
//   console.log('点击统计项：', item)
  // 根据不同统计项实现不同业务逻辑
  switch (item.key) {
    case 'zero':
      ElMessage.success(`APQP_Successful`)
    //   ElMessage.success("即将打开当前项目的报告文件列表")
     openTodoDialog('2026-09-17')
      // 可扩展：打开报告详情弹窗/跳转到报告列表页
      break
    case 'one':
      ElMessage.success(`其他部门报告总数：${item.value}，已触发报告总数：`)
    //   ElMessage.success("即将打开当前项目的报告文件列表")
     openReoprtFile(1)
      // 可扩展：打开报告详情弹窗/跳转到报告列表页
      break
    case 'two':
    //   ElMessage.success(`其他部门报告总数：${item.value}，已触发报告总数：`)
     openReoprtFile(2)
      // 可扩展：打开报告详情弹窗/跳转到报告列表页
      break
    case 'three':
        openReoprtFile(3)
      break
    case 'batchTotal':
      ElMessage.success(`批次总数：${item.value}，已触发批次总数：`)
      // 可扩展：打开批次详情弹窗/跳转到批次列表页
      break
    case 'pieceTotal':
      ElMessage.success(`总片数：${item.value}，已触发总片数：`)
      // 可扩展：打开片数统计详情弹窗/跳转到片数列表页
      break
    case 'exceptionTotal':
      ElMessage.success(`异常单总数：${item.value}`)
        await fetchAbnormalTableData()
      break
    case 'exceptionReportTotal':
      ElMessage.success(`异常单报告数量：${item.value}`)  //报告是指的文件？ OR 异常单编号？
     
        openAbnormalReoprtFile()
      break

      
    default:

     // 在这里
      ElMessage.info(`C点击了${item.name}`)

      
    

  }
}




const fetchAbnormalTableData =async()=>{
     // 可扩展：打开片数统计详情弹窗/跳转到片数列表页
        try {
            tableLoading.value = true
            
            // console.log(fullData.selectedProject , "获取选中的项目ID")
            var res =  await getAbnoramlOrdersList(
                {
                    ProjectId : fullData.selectedProject, // queryParms.projectId,
                })  

            if(res.code != 200) {
                ElMessage.error("获取MES数据失败")
                return 
            }

            // ElMessage.success("获取MES生产异常数据成功")
            tableData.value = res.data || []
            tableDialogVisible.value = true
        } catch (err) {
            ElMessage.error('获取生产异常数据失败')
            console.error(err)
        } finally {
            tableLoading.value = false
        }
}

watch( //不要在watch里面attchEvent ,严重的性能/逻辑隐患。 后果：每切换一次单位，都会重复绑定一次事件。切换10次，点击一下就会触发10次弹窗，最终会导致内存泄漏或页面卡死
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

        gantt.render()
        ElMessage.success("重新渲染甘特图成功")

    },
    { immediate: true }
)


function showCustomTooltipX(task, element) {
    // 创建或显示弹框，示例使用简单提示框
    // console.log("具体实施内容",task.taskContent)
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
                                <h4>具体实施内容：</h4>
                                    <div style="
                                        font-size: 16px;
                                        font-weight: 600;
                                        color: ${task.type === 'project' ? '#1677ff' : '#666'};
                                    ">${task.taskContent}</div>
                                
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
// 自定义弹框显示函数
function showCustomTooltip(task, element) {
    // 创建或显示弹框，示例使用简单提示框
    // console.log("具体实施内容",task.taskContent)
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

   try{
  
    gantt.clearAll()


    //   console.log("当前任务数据",fullData.currentTasks)

      if(fullData.currentTasks.length > 0){
        // console.log(fullData.currentTasks ,"这是全部数据?")
            gantt.parse({ data: fullData.currentTasks })
      }
      else{
        // console.log("暂时没有子任务数据")
      }
  
    

    // 监听双击任务事件

    gantt.attachEvent('onTaskDblClick', (id, e) => {
            // ElMessage.success('双击任务是不是也触发多次呢 ') YES
            console.log(id,"这肯定不是id")
        initDetail({ id })
        // ElMessage.success(" CCCDDDQWER----应该是在这里触发的!")
        return false // 允许默认行为
    })

    //  ElMessage.info("111")
    gantt.attachEvent("onTaskClick", function(id, e){  
 
        const cell = e.target.closest(".gantt_cell")
        if(!cell) return true

        // 获取列索引
        const columnIndex = cell.getAttribute("data-column-index")

        // console.log("点击任务:", id)
        // console.log("列索引:", columnIndex)

        const task = gantt.getTask(id)

        // 通过索引判断列
        // if(columnIndex == 0){
        //     console.log("点击了第一列（任务名称）")
        //     // ElMessage.success("点击了第一列（任务名称）")
        // }

        // if(columnIndex == 2){
        //     console.log("点击了第三列（duration）")
        //     //  ElMessage.success("点击了第三列（duration））")
        // }

        if(columnIndex != 4) return true

        if(columnIndex == 4){ //这是根据 "+" 在第几列决定的 。
        //    if(!isThreeClick){
            // isThreeClick =true
                        console.log(id,"THIS IS THE TASK ID ")
            //  ElMessage.info("弹窗vue项目分解页面A") //为什么这里总是会触发多次那  ,目前发现是3-4次。
           
            handleEdit(id) //项目分解提交组件
            

              
        }


        return false
        })
   }catch(error){
    console.log(error,"这里进入了Error")
   }
}
// 获取项目的子任务数据
const getSubTaskData = async (id) => {
    try {
        const res = await getProjectTasksAsync(
            { id :id,
                orgId : localStorage.getItem("loginOrgId").toString()

            })

        const resTEST = await getMesGanttList({projectId:id})  //2025年12月17日19:14:46 


        statsData.value[0].value = resTEST.data.zeroCount
        statsData.value[1].value = resTEST.data.oneCount
        statsData.value[2].value =  resTEST.data.twoCount //resTEST.data.oneCount
        statsData.value[3].value =  resTEST.data.threeCount
          statsData.value[4].value =  resTEST.data.sevenCount  //新增的 但是位置要移到前面 2026年1月22日10:32:11 
        statsData.value[5].value =  resTEST.data.fourCount
      
        statsData.value[6].value =  resTEST.data.fiveCount
        statsData.value[7].value =  resTEST.data.sixCount
     
      
        res.data = res.data.sort((a, b) => a.sort - b.sort || new Date(a.planStartTime).getTime() - new Date(b.planStartTime).getTime())
          
        // 存储任务数据
        // 根据 sort 和 planStartTime 排序
        fullData.currentTasks = res.data.map((project) => ({
            id: project.id,
            text: project.taskName || project.text || '未命名项目', // 确保显示名称一致
            taskContent: project.taskContent,
            completionStandard: project.completionStandard,
            assistantNames: project.assistantNames, //协助人
            bak1: project.bak1, 
               bak4: project.bak4, 
            subTime: project.subTime, 
            bak2: project.bak2, 
            actuallyEndtime:project?.endTime,
            actuallyStarttime:project?.startTime,
            start_date: project?.planStartTime
                ? new Date(dayjs(project?.planStartTime).year(), dayjs(project.planStartTime).month(), dayjs(project.planStartTime).date(), 23, 59)
                : '',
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
            // open: true, // 默认展开项目    new 去掉 2025年9月17日09:21:36 
            open: true, // 单独根据项目展开 不超过1000条 -不会出现加载慢的问题
            icon: project.parentId ? 'gantt-icon-task' : 'gantt-icon-project',
        }))


        // 如果有项目数据，默认选择第一个项目
        if (fullData.projectOptions.length > 0 && !fullData.selectedProject) {
            fullData.selectedProject = route.query?.projectId || fullData.projectOptions[0].value
            // fullData.selectedProject = route.query?.projectId || fullData.projectOptions[2].value  //暂时默认选择 2 ,后面测试完毕后还原为0
            // 获取默认项目的项目类型
            // console.log(fullData.originData ,"如果有项目数据，默认选择第一个项目")
        }


   
        updateGanttData()
    } catch (error) {
        console.log(error)
        ElMessage.error('getSubTaskData TS进入CATCH EXCEPTION')
    }
}

const handleSearch = () => { //点击搜索时  甘特图中的 被下拉选中的项目会变换 ，应该是这个 GetProjectList 默认取值的问题
    getDashedData()
}


// const initialize = async (row: any) => {
//      window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/flowinstances/detail/${row.flowInstance_id}/11`, "_blank");

// }


// const init = async () => {
const handleFormReport =  (async () =>{ 
    const OAToken = Cookies.get('X-Token'); //获取指定KEY的cookie
    // Cookies.get();// 获取所有Cookie
    // Cookies.remove('key')
    console.log(OAToken ,"能拿到吗")
    if(OAToken !="" && OAToken !=undefined ){
    /*********** 上述代码没问题 ，问题是我该如何拿到 OA的token呢  掉OA的接口？ */
     // 这里不是跳转详情页面 而是流程审批的发起||上传 页面
      window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/formreports/index?projectId=${fullData.selectedProject}`, "_blank");
    }
    else{
         // 那我这里从 PLM的API 直接调用OA的登录接口 从而拿到OA的X-token .
    
         const oaResult = await loginToOA({
            Account:userInfo.id,
            Password:userInfo.password,
            AppKey :'openauth'
        })
        console.log(oaResult,"用户今天还没有登录过OA")
        if(oaResult.code === 200) {
                     Cookies.set('X-Token' ,oaResult.result,{
                expires:9,
                path:'/',// 全站生效
                // secure:true 
            })
        }else{
               ElMessage.success('OA接口请求失败')
               return 
        }
        window.open(`${import.meta.env.VITE_OAClient_BASE_URL}/#/formreports/index?projectId=${fullData.selectedProject}`, "_blank");
    }
})


// const setCookie =(name ,value,days =7,path='/',do)
// 获取当前选中项目的负责人列表
const getCurrentProjectOwners = () => {
    if (!fullData.selectedProject) return []
    
    const currentProject = fullData.projectOptions.find((project) => project.value === fullData.selectedProject)
    if (!currentProject || !currentProject.ownerNames) return []
    
    // 按逗号分隔负责人名字，并去除空白字符
    return currentProject.ownerNames
        .split(',')
        .map((name) => name.trim())
        .filter((name) => name)
}

const getCurrentManagerOwners = () => {

    if (!fullData.selectedProject) return []
    
    const currentProject = fullData.projectOptions.find((project) => project.value === fullData.selectedProject)
    // console.log(currentProject ,"获取管理负责人姓名")
    if (!currentProject || !currentProject.managerNames) return []
    
    // 按逗号分隔负责人名字，并去除空白字符
    return currentProject.managerNames
        .split(',')
        .map((name) => name.trim())
        .filter((name) => name)
}

// 获取项目列表和任务数据
const getDashedData = async () => {
    try {
        // console.log(localStorage.getItem("loginOrgId").toString(),"A")
        const params = {
         taskLabel: fullData.taskLabel.trim(),
         page:1,
         allDataFlag:"10",
         managerNames : fullData.managerNames,
         orgId: localStorage.getItem("loginOrgId").toString(),// 2026年1月19日18:37:09 
         limit:150  //暂时限制为150条  2026年2月10日10:42:00  to 2026年8月20日15:02:55 
         }
        const res = await getProjectList(params)  //这里其实只要项目名称和ID

        // 更新项目选项，只显示项目名称
        fullData.projectOptions = res.data.map((project) => ({
            value: project.id,
            label: project.taskName,
            ownerNames: project.ownerNames, // 保存负责人信息
            managerNames: project.managerNames, // 管理负责人信息
        }))

        fullData.projectOptions = fullData.projectOptions.filter((item) => item.label)

        fullData.originData = res.data
        // getSubTaskData(route.query?.projectId || res.data[2]?.id)  //暂时默认选择 2 ,后面测试完毕后还原为0

  

         //修改点击搜索的时候 顶部的项目选择的项目  与下面的甘特图 列表显示不一致的问题 ！
         if(fullData.selectedProject !=""  && fullData.selectedProject !=  undefined){
                 getSubTaskData(fullData.selectedProject)
         }else{
                 getSubTaskData(route.query?.projectId || res.data[0]?.id)  
         }
         
    } catch (error) {
        ElMessage.error('获取数据失败A')
    }
}

// 处理项目选择变更
const handleProjectChange = (value) => {
    
    getSubTaskData(value)
    updateGanttData()
}

// 保存任务
const handleSaveTask = async () => {
    taskForm.value.validate(async (valid) => {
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

// Handle project search
const handleProjectSearch = (query) => {
    if (query) {
        // You can implement additional search logic here if needed
    }
}

const projectTypeList = [
    { label: '二极管研发项目', value: '二极管研发项目' },
    { label: '封装研发项目', value: '封装研发项目' },
    { label: 'MOS研发项目', value: 'MOS研发项目' },
    { label: '芯片其他研发项目', value: '芯片其他研发项目' },
    { label: '设备导入项目', value: '设备导入项目' },
    // { label: '工艺实验项目', value: '工艺实验项目' },
    // { label: '工艺开发项目', value: '工艺开发项目' },
    { label: '电源研发项目', value: '电源研发项目' },
]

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




onMounted( async () => {

    // console.log("个人甘特图 组件开始挂载")

    initGantt()


 
})


// 3. 彻底销毁逻辑（9.0.3版本兼容）
const destroyGanttCompletely = () => {
  try {
    // 仅当当前组件的gantt已初始化时才销毁
    if (isComponentGanttInitialized && currentContainer) {
      // 优先调用destroy方法（9.0.3可用）
      if (typeof gantt.destroy === 'function') {
        gantt.destroy()
        console.log('【GanttPageA】调用destroy成功')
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
      console.log('【GanttPageA】甘特图销毁成功')
    }
  } catch (err) {
    console.warn('【GanttPageA】销毁甘特图异常：', err)
  }
}

watchEffect(() => {})
defineExpose({
    ...toRefs(fullData),
    initGantt,
    destroyGanttCompletely
})


</script>


<style lang="scss" scoped>
// ===================== 全局通用/布局样式 =====================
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

.el-silders {
    width: 100%;
    display: flex;
    align-items: center;
    .margin-left-10 {
        margin-left: 10px;
    }
}

.dialog-footer {
    padding-top: 20px;
    text-align: right;
}

.ml-2 {
    margin-left: 8px;
}

// ===================== 甘特图核心样式 =====================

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

        // 合并后补充的甘特图样式
        .gantt_grid_head_cell {
            font-weight: bold;
            color: #606266;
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


:deep(.overdue-task-row) {
    background-color: #ffcccc !important; // Normal overdue (light red)

    &.gantt_selected {
        background-color: red !important; // Selected overdue (slightly darker red)
    }
}

:deep(.overdue-task-rowbigred) {
    background-color:red !important; // Normal overdue (light red)

    &.gantt_selected {
        background-color: red !important; // Selected overdue (slightly darker red)
    }
}
/* Only the left table row background */
// :deep(.gantt_grid .overdue-task-row) {
//     background-color: greenyellow !important;
// }
/* 可选：加深文字对比，提升可读性 */
:deep(.overdue-task-row .gantt_grid_cell) {
    color: #d32f2f !important; /* 红色文字 */
    font-weight: 500;
}
/* 可选：逾期行的任务条也标红 */
:deep(.overdue-task-row .gantt_task_line) {
    background-color: #d32f2f !important;
    border-color: #b71c1c !important;
}
// 树状图标样式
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
    // background-color: #fafafa !important;
    background-color: greenyellow !important;
}

// ===================== 时间筛选/表单样式 =====================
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

// ===================== 日历样式 =====================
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

// ===================== 负责人标签样式 =====================
.project-owners {
    display: flex;
    flex-wrap: wrap;
    gap: 6px;
    align-items: center;
    min-height: 24px; // 确保即使没有负责人时也有一定高度

    .owner-tag {
        margin: 0;
        font-size: 12px;
        padding: 2px 8px;
        border-radius: 4px;
        transition: all 0.3s ease;
        
        &:hover {
            background-color: #e6f7ff;
            border-color: #91d5ff;
            color: #1890ff;
            transform: translateY(-1px);
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
        }
    }
}

// ===================== 表单布局优化 =====================
:deep(.el-form--inline .el-form-item) {
    margin-right: 20px;
    margin-bottom: 0;
    
    &:last-child {
        margin-right: 0;
    }
    
    .el-form-item__label {
        color: #606266;
        font-weight: 500;
        padding-right: 8px;
    }
}

// ===================== 统计行样式（核心显眼） =====================
.stats-container {
  display: flex;
  justify-content: space-around;
  align-items: center;
  padding: 30px 20px;
  margin: 1px 0;
  background: linear-gradient(135deg, #f0f8fb 0%, #e8f4f8 100%);
  border-radius: 20px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
}

.stat-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  cursor: pointer;
  padding: 25px 50px;
  background: #ffffff;
  border-radius: 16px;
  transition: all 0.3s ease-in-out;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
  min-width: 180px;
  position: relative;
  overflow: hidden;
}

/* 装饰性侧边条 */
.stat-item::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  width: 6px;
  height: 100%;
  background: var(--color, #409eff);
}

/* 悬浮效果 */
.stat-item:hover {
  transform: translateY(-8px);
  box-shadow: 0 12px 28px rgba(64, 158, 255, 0.25);
  background: var(--color, #409eff);
}

.stat-label {
  font-size: 18px;
  margin-bottom: 12px;
  color: #333333;
  font-weight: 500;
  transition: color 0.3s ease;
}

.stat-value {
  font-size: 32px;
  font-weight: bold;
  color: var(--color, #409eff);
  transition: color 0.3s ease;
}

.stat-item:hover .stat-label,
.stat-item:hover .stat-value {
  color: #ffffff;
}
</style>

<style lang="scss">

// .mygrid-style1.vxe-grid .vxe-header--column.col-blue {
//   background-color: #2db7f5;
//   color: #fff;
// }
// .mygrid-style1.vxe-grid .vxe-header--column.col-orange {
//   background-color: orange;
//   color: #fff;
// }
.mygrid-style1.vxe-grid .vxe-body--column.col-red {
  background-color: #ffcccc;
  color: black;
}

.mygrid-style1.vxe-grid .vxe-body--column.col-bigred {
  background-color: red;
  color: black;
}

</style>