<!-- 别乱删-->
<template>
  <el-dialog
    v-model="dialogVisible"
    title="工作汇报记录"
    width="80%"
    top="5vh"
    class="task-report-dialog"
  >
    <TaskReportFormList :reports="taskReportList" />

    <template #footer>
      <el-button @click="dialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup >
import { ref ,onMounted} from 'vue'
import TaskReportFormList from './TaskReportFormList.vue'

const dialogVisible = ref(false)
const taskReportList = ref([])

onMounted(() =>{

  // console.log(taskReportList,"重新 --dialogTime")

   
})

// 打开弹框并加载数据
function openDialog(reports) {
  taskReportList.value = reports
  dialogVisible.value = true
}

defineExpose({
  openDialog
})
</script>
