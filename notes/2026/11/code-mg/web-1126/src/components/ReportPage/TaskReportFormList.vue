 <!-- 甘特图-日历点击新 页面-->
<template> 
  <div class="task-report-list" >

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
 
      <el-form
        :model="task"
        
        label-width="auto"
        class="task-form"
      >           
    
    <!-- 所以你能完全说出 v-if 和 v-show的区别吗-->

            <el-form-item label="其他部门报告" v-if="task.reportType===1" >
                   <template v-if="task.otherDeptReportFile && task.reportType===1">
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

            <el-form-item label="研发部门报告"  v-if="task.reportType===2" >
                   <template v-if="task.reDeptReportFile && task.reportType===2">
                      <template v-for="item in getPathSrc(task.reDeptReportFile)" :key="item.filePath">
                              
                                
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                </template>
                <template v-else>-</template>
            </el-form-item>

            <el-form-item label="个人撰写报告" v-if="task.reportType===3" >
                   <template v-if="task.personReportFile && task.reportType===3">
                      <template v-for="item in getPathSrc(task.personReportFile)" :key="item.filePath">
                              
                                       
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
                </template>
                <template v-else>-</template>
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
// import TaskReportTable from './TaskReportTable.vue'
// import MesTaskReportTable from './MesTaskReportTable.vue'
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
  // console.log("执行了嘛AAAA", newVal[0].id )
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
