<template>
  <el-dialog
    v-model="visible"
    :title="`批号【${lotNo}】- 作业站列表:${props.workstationList.length}`"
    width="95%"
    
    :close-on-click-modal="false"
    @close="$emit('close')"
  >
    <!-- 加载中占位 
    <div v-if="loading" class="loading-tip">
      <el-icon size="20"><Loading /></el-icon>
      <span>加载作业站数据中...</span>
    </div>-->

    <!-- 作业站列表表格   v-loading="loading" -->
    <el-table 
    
   
      :data="workstationList" 
      border 
      stripe 
      style="width:100%"
      empty-text="暂无作业站数据"
       :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
    >
    <!-- <el-table-column prop="lotNo" label="批号" width="150" /> -->
      <el-table-column prop="opNo" label="作业站编号" width="175" />
      <el-table-column prop="opName" label="作业站名称" width="300" />
       <el-table-column prop="processNo" label="流程编号" width="200" />
       <!-- <el-table-column prop="productNo" label="产品编号" width="150" />   cj说不用勒-->
         <el-table-column prop="lg_equipmentNo" label="设备编号" width="150" />
         <!-- <el-table-column prop="minusTime" label="设备结束时间 - 设备开始时间" width="230" /> -->
   <el-table-column prop="minusTime" label="设备机时" width="90" />
         <!-- <el-table-column prop="endTime" label="设备结束时间" width="200" /> -->
             <el-table-column prop="lg_userNo" label="作业人员" width="150" />
         <el-table-column prop="lg_brNo" label="作业阶段" width="200" />
             <el-table-column prop="lg_MATERIALNO" label="物料编号" width="200" />
       <el-table-column prop="lg_materialName" label="物料名称" width="200" />
      

      <!-- 更多列根据接口返回扩展 -->
    </el-table>

    <template #footer>
      <el-button @click="visible = false">关闭</el-button>
      <!-- 可选：添加导出、刷新等操作按钮 -->
      <el-button type="primary" @click="handleRefresh">刷新数据</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
import { fa } from 'element-plus/es/locale/index.mjs';
import { defineProps, defineEmits, ref, watch } from 'vue'
// import { ElMessage } from 'element-ui'

// 定义Props
const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false
  },
  lotNo: { // 当前批号
    type: String,
    default: ''
  },
  workstationList: { // 作业站列表数据
    type: Array,
    default: () => []
  }
});

// 定义Emits
const emit = defineEmits(['close', 'update:modelValue']);

// 内部变量
const visible = ref(props.modelValue);
const loading = ref(true); // 刷新按钮的加载状态

// 双向绑定弹窗显隐
watch(() => props.modelValue, (val) => {
  // loading.value = true;
  // console.log( props.workstationList.length,"岳麓山 日常")
  visible.value = val;
  // loading.value = true;
}, { immediate: true });

watch(() => visible.value, (val) => {
  emit('update:modelValue', val);
});

// 操作类型标签样式映射
const getTagType = (type) => {
  const typeMap = {
    '生产': 'success',
    '检验': 'primary',
    '入库': 'info',
    '出库': 'warning',
    '报废': 'danger'
  };
  return typeMap[type] || 'default';
};

// 刷新作业站数据（重新调用接口）
// const handleRefresh = async () => {
//   if (!props.lotNo) return;

//   try {
//     // loading.value = true;
//     const res = await axios.get('/api/lot/workstation-list', {
//       params: { lotNo: props.lotNo }
//     });

//     if (res.data.code === 200) {
//       // 通知父组件更新列表（通过父组件重新赋值）
//       // 注：也可通过emit触发父组件的handleLotClick方法
//       emit('refresh-workstation', props.lotNo);
//       ElMessage.success('数据刷新成功');
//     } else {
//       ElMessage.error(`刷新失败：${res.data.msg}`);
//     }
//   } catch (error) {
//     console.error('刷新作业站数据异常：', error);
//     ElMessage.error('刷新失败，请重试');
//   } finally {
//     // loading.value = false;
//   }
// };
</script>

<style scoped>
.loading-tip {
  text-align: center;
  padding: 80px 0;
  color: #666;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}
</style>