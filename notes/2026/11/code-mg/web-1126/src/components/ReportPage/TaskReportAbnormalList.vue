<template> 
  <div class="task-report-list" >
    <!-- 骨架屏：数据加载中展示 -->
    <el-skeleton
      v-if="loading"
      animated
      :rows="5"
      class="skeleton-container"
    >
      <template #template>
        <el-collapse>
          <el-collapse-item title="加载中...">
            <div class="skeleton-form">
              <div class="skeleton-item"></div>
              <div class="skeleton-item"></div>
              <div class="skeleton-item"></div>
            </div>
          </el-collapse-item>
        </el-collapse>
      </template>
    </el-skeleton>

    <!-- 实际数据内容：加载完成且有数据时展示 -->
    <el-collapse
      v-else
      class="task=collapse" 
      accordion
      v-model="activeNames"  
    > 
      <el-collapse-item
        v-for="(task, index) in reports"
        :key="task.id || index"
        :title="` #${index+1} 、异常单编号: ${task.erfNo}  —— ${task.creator}—— ${task.createdate}`"
        :name="task.id || index"
        class="task-report-block"
      >
        <el-form
          :model="task"
          label-width="auto"
          class="task-form"
        >           
          <el-form-item label="附件">
            <template v-for="item in getPathSrc(task.plmFile)" :key="item.filePath">
              <AttachmentList   
                :file-names="item.fileName"
                :file-paths="item.filePath"
                :base-url="baseURL"
                :enable-builtin-preview="true" />
            </template>
          </el-form-item>

          <!-- 2026年2月11日19:07:40  明天再加 部门领导角色的权限 。 -->
          <!-- 审批通过按钮（带确认提示） -->
          <el-form-item v-if="isShowPassButton"   label="审批操作" class="approve-btn-item">
            <el-button v-if="task.plmStatus !='2'"
              type="primary" 
              @click="handleApprove(task)"
              icon="el-icon-check"
            >
              审批通过
            </el-button>

            <div v-else-if ="task.plmStatus =='2'"style="color:green">已审批通过</div>
          </el-form-item>

            <el-form-item v-else  label="审批操作" class="approve-btn-item">
            <!-- <el-button v-if="task.plmStatus !='2'"
              type="primary" 
              @click="handleApprove(task)"
              icon="el-icon-check"
            >
              审批通过
            </el-button> -->

            <div v-if ="task.plmStatus =='2'"style="color:green">已审批通过</div>
            <div v-else style="color:grey">未审批</div>
          </el-form-item>
        </el-form>
      </el-collapse-item>
    </el-collapse>

    <!-- 无数据提示：加载完成但无数据时展示 -->
    <div v-if="!loading && (!reports || reports.length === 0)" class="empty-tip">
      暂无异常单报告数量数据
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus' // 审批提示相关
import AttachmentList from '/@/components/AttachmentList/index.vue'
import {updatePlmFileByErfNo} from '/@/api/backend/taskManage/list'

const baseURL = import.meta.env.VITE_BASE_API // api的base_url

// 新增：加载状态控制（骨架屏显示/隐藏）
const loading = ref(true)

// 控制折叠面板的展开状态 (手风琴模式下用字符串，非手风琴用数组)
const activeNames = ref('') // 因为用了accordion 所以用字符串


const isShowPassButton = ref(false) //2026年2月12日09:39:03

interface TaskReport {
  id?: number
  erfNo?: string // 异常单编号
  creator?: string // 创建人
  plmStatus?: string  //文件状态
  createdate?: string // 创建时间
  fileList?: { name: string; url: string }[]
  plmFile?: string // 附件字段
}

const props = defineProps<{
  reports: TaskReport[]
  // 新增：支持父组件传递加载状态（可选）
  isLoading?: boolean
}>()

// 新增：监听父组件传递的加载状态（如果有）
watch(() => props.isLoading, (newVal) => {
  if (typeof newVal === 'boolean') {
    loading.value = newVal
  }
}, { immediate: true })

// 新增：审批通过处理方法（带确认提示）
const handleApprove = async (task: TaskReport) => {
  try {
    // 弹出确认提示框
    await ElMessageBox.confirm(
      `确认要审批通过异常单【${task.erfNo}】吗？`,
      '审批确认',
      {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )


    const updateStatus ="2"
    // 确认后执行审批逻辑（替换为实际接口调用）
    console.log('审批通过：', task)
    // 示例接口调用：
    const apiRes = await updatePlmFileByErfNo({
        erfNo: task.erfNo,
        plmFile : '',
        plmStatus :updateStatus //表示审批通过
    })

    if(apiRes.code === 200)       
    {
      task.plmStatus = updateStatus
        ElMessage.success(`异常单【${task.erfNo}】审批通过成功！`)
      // emit('refresh-table-data') //这里暂时不需要触发 父组件
    }
    else   {
         ElMessage.error(`异常单【${task.erfNo}】操作失败！`)
    }
 

  } catch (error) {
    ElMessage.info('已取消审批操作')
  }
}

onMounted(() => {
   if(localStorage.getItem('isAdministrators') ==='false')   isShowPassButton.value  =false
    else  isShowPassButton.value  =true
  // 模拟加载（实际项目中可移除，由接口请求控制loading）
  // 如果父组件传递isLoading，这里的模拟可以删除
  setTimeout(() => {
   
    
    loading.value = false
  }, 800)
})

// 监听reports变化，控制折叠面板展开状态
watch(() => props.reports, (newVal) => {
  if (newVal.length === 1) {
    activeNames.value = newVal[0].id || 0
  } else {
    activeNames.value = ''
  }
  // 数据加载完成后关闭骨架屏
  loading.value = false
}, {
  immediate: true
})

const getPathSrc = (arr: any) => {
  console.log(arr, "11")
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

/* 新增：审批按钮样式 */
.approve-btn-item {
  margin-top: 16px;
  padding-top: 8px;
  border-top: 1px solid #eee;
}

/* 新增：骨架屏样式 */
.skeleton-container {
  padding: 20px;
}

.skeleton-form {
  padding: 20px;
}

.skeleton-item {
  height: 32px;
  margin-bottom: 16px;
  border-radius: 4px;
}
</style>