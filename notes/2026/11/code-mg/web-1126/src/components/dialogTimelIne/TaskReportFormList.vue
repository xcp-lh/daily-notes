 <!-- 甘特图-日历点击新 页面-->
<template> 
  <div class="task-report-list" >
    <!-- 多条记录 -->
  <!-- accordion 可设置为手风琴模式 -只展开一个 ，activeNames 绑定默认展开的KEY ,   :name="task.id || index" 唯一表示 与activeNames对应-->
    <el-collapse
     class="task=collapse" 
      accordion
      v-model="activeNames"  
      > 
      <el-collapse-item
       v-for="(task, index) in reports"
      :key="task.id || index"
      :title="` #${index+1} 、 ${task.topTaskName} —— ${task.taskName} —— ${task.createUser}—— ${task.createTime}`"
      :name="task.id || index"
      class="task-report-block" >
    <!-- 标题 -->
      <!-- <div class="form-grid-title">
        <el-icon size="18"><Connection /></el-icon>
        <span>工作汇报 #{{ index + 1 }}</span>
      </div> -->

      <!-- 每条记录是一个完整的表单布局，但禁用 -->
      <el-form
        :model="task"
        
        label-width="auto"
        class="task-form"
      >           
      
            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务信息</span>
            </div>
            <div class="form-grid">
               <el-form-item label="MES产品名称" v-if="task.productNos" prop="productNos">
                    <el-input disabled v-model="task.productNos" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="任务名称" prop="taskName">
                    <el-input disabled v-model="task.taskName" type="text" autocomplete="off" />
                </el-form-item>
                <!-- 项目负责人 改为任务负责人-->
                <el-form-item label="任务负责人" prop="ownerList">
                    <el-input disabled v-model="task.ownerNames" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="流片负责人" v-if="task.chipMakingNames"   prop="ownerList">
                    <el-input disabled v-model="task.chipMakingNames" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目状态" prop="taskStatus">
                    <el-select disabled v-model="task.taskStatus" placeholder="请选择任务状态">
                        <el-option label="未开始" value="未开始"></el-option>
                        <el-option label="进行中" value="进行中"></el-option>
                        <el-option label="已完成" value="已完成"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="排序" prop="sort">
                    <el-input disabled v-model="task.sort" type="number" autocomplete="off" />
                </el-form-item>
                <el-form-item label="计划开始时间" prop="planStartTime">
                    <el-date-picker disabled v-model="task.planStartTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="计划结束时间" prop="planEndTime">
                    <el-date-picker disabled v-model="task.planEndTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
            </div>
 

            <div class="form-grid-title">
                <el-icon size="18"><Connection /></el-icon>
                <span>任务汇报</span>
            </div>

            <el-form-item label="当前任务进度" prop="progress">
                <el-input disabled
                    style="width: 230px"
                    v-model="task.progress"
                    type="number"
                    :max="100"
                    :min="0"
                    :rows="3"
                    autocomplete="off"
          
                >
                    <template #append>%</template>
                </el-input>
                <!-- <el-button type="primary" >已完成</el-button> -->

              <el-form-item label="今日工时" prop="workingHoursOfToday"  >
                    <!-- <el-input  style="width: 230px"  v-model="ruleForm.workingHoursOfToday" type="number" autocomplete="off"   /> -->
                 <el-input-number disabled
                    v-model="task.workingHoursOfToday"
                    :min="0"
                    style="width: 230px"
                    />

            </el-form-item>
            </el-form-item>

            <el-form-item label="当日工作内容小结" >
                <el-input disabled v-model="task.todaySummary" type="textarea" />
            </el-form-item>
           <!-- 2026年3月20日17:45:02 v-if v-show区别之一 不管是否为true or false ，show都会完整的初始化组件，if在true的情况下才会 -->
            <el-form-item label="工作内容附件"  v-if="task.filePath">
                   <template v-if="task.filePath">
                      <template v-for="item in getPathSrc(task.filePath)" :key="item.filePath">
                              
                                        <!-- 用以下组件替换之前的EL-LINK -->
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                </template>
                <template v-else>-</template>
            </el-form-item>

            <el-form-item label="其他部门报告" v-if="task.otherDeptReportFile" >
                   <template v-if="task.otherDeptReportFile">
                      <template v-for="item in getPathSrc(task.otherDeptReportFile)" :key="item.filePath">
                              
                                        <!-- 用以下组件替换之前的EL-LINK -->
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                </template>
                <template v-else>-</template>
            </el-form-item>

            <el-form-item label="研发部门报告"  v-if="task.reDeptReportFile" >
                   <template v-if="task.reDeptReportFile">
                      <template v-for="item in getPathSrc(task.reDeptReportFile)" :key="item.filePath">
                              
                                        <!-- 用以下组件替换之前的EL-LINK -->
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                </template>
                <template v-else>-</template>
            </el-form-item>

            <el-form-item label="个人撰写报告"  v-if="task.personReportFile" >
                   <template v-if="task.personReportFile">
                      <template v-for="item in getPathSrc(task.personReportFile)" :key="item.filePath">
                              
                                        <!-- 用以下组件替换之前的EL-LINK -->
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                </template>
                <template v-else>-</template>
            </el-form-item>

     
            <el-form-item label="制品流动状态" prop="productFlowState">
                <el-input disabled v-model="task.productFlowState" type="textarea" />
            </el-form-item>

        <el-form-item label="需解决问题和计划" v-if="task.problemsAndPlansToBeMade">
               <TaskReportTable   :json-data="task.problemsAndPlansToBeMade" />
        </el-form-item>
          <el-form-item label="Mes InfomationList">
               <!-- <MesTaskReportTable  v-if="task.mesInfomationList" :json-data="task.mesInfomationList" /> -->
                <!-- 如果用户在提交工作汇报的时候 自动获取为空的 MESs数据，但是到了有人查看的时候 需要获取最新的，就用 v-if="task.problemsAndPlansToBeMade" -->
           <MesTaskReportTable  :json-data="task.mesInfomationList"
            :productNos="task.productNos" 
            :projectId="task.projectId" 
            :createTime="task.createTime" 
            />
        </el-form-item>
      </el-form>

      </el-collapse-item>
    </el-collapse>



    <!-- 无数据提示 -->
    <div v-if="!reports || reports.length === 0" class="empty-tip">
      暂无工作汇报数据
    </div>
  </div>
</template>

<script setup lang="ts">
import TaskReportTable from './TaskReportTable.vue'
import MesTaskReportTable from './MesTaskReportTable.vue'
import { ref ,onMounted ,watch} from 'vue'
import { Connection, Plus } from '@element-plus/icons-vue'

import AttachmentList from '/@/components/AttachmentList/index.vue'

const baseURL = import.meta.env.VITE_BASE_API // api的base_url
// const mockData = ref([])
// const viewAnyFileRef = ref(null)

// 控制折叠面板的展开状态 (手风琴模式下用字符串，非手风琴用数组)
const activeNames = ref('') // 因为用了accordion 所以用字符串

interface TaskReport {
  id?: number
  taskName: string
  productNos: string
  ownerNames: string
  chipMakingNames: string
  taskStatus: string
  sort: number
  planStartTime: string
  planEndTime: string
  progress: number
  workingHoursOfToday: number
  todaySummary: string
  fileList?: { name: string; url: string }[]
  productFlowState: string
  problemsAndPlansToBeMade: any[]
  mesInfomationList: any[]
}

const props = defineProps<{
  reports: TaskReport[]
}>()


onMounted(() =>{

})


//
watch(() => props.reports, (newVal) =>{

  if(newVal.length ===1){

    activeNames.value = newVal[0].id || 0
  }else{
    // 多条或空数据时 默认不展开
    activeNames.value = ''
  }

},{
 immediate :true  //初始加载时立即执行一次（处理初始传入的reports

})





const getPathSrc = (arr) => {
    if (arr) {
        const tt = JSON.parse(arr)
        return tt
    } else {
        return '-'
    }
}

</script>

<style scoped>

.task-form {
    padding: 20px;

    .form-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
        gap: 20px;
    }

    .full-width {
        grid-column: 1 / -1;
    }

    .form-footer {
        margin-top: 24px;
    }
}
.task-report-block {
  padding: 12px 0;
}

.form-grid-title {
  font-weight: bold;
  margin-bottom: 12px;
  display: flex;
  align-items: center;
  gap: 8px;
}

.empty-tip {
  text-align: center;
  padding: 24px;
  color: #999;
}
</style>
