<!--需求描述错误 ！-->
<template>
  <el-dialog
    v-model="visible"
    title="批号详情（接口返回）"
    width="700px"
    :close-on-click-modal="false"
    @close="$emit('close')"
  >
    <!-- 加载中占位 -->
    <div v-if="!lotDetail" class="loading-tip">
      <el-icon size="20"><Loading /></el-icon>
      <span>加载中...</span>
    </div>

    <!-- 详情内容（接口返回数据） -->
    <el-descriptions v-else :column="3" border style="margin-top: 10px;">
      <el-descriptions-item label="批号A" :span="3">{{ lotDetail[0].lotNo }}</el-descriptions-item>
      <!-- <el-descriptions-item label="产品名称">{{ lotDetail.productName }}</el-descriptions-item>
      <el-descriptions-item label="生产批次">{{ lotDetail.batchNo }}</el-descriptions-item>
      <el-descriptions-item label="生产数量">{{ lotDetail.productionQty }} 份</el-descriptions-item>
      <el-descriptions-item label="生产日期">{{ lotDetail.productionDate }}</el-descriptions-item>
      <el-descriptions-item label="有效期至">{{ lotDetail.expireDate }}</el-descriptions-item>
      <el-descriptions-item label="生产厂家">{{ lotDetail.manufacturer }}</el-descriptions-item>
      <el-descriptions-item label="检验状态">
        <el-tag :type="lotDetail.inspectStatus === '已检验' ? 'success' : 'warning'">
          {{ lotDetail.inspectStatus }}
        </el-tag>
      </el-descriptions-item> -->
      <!-- <el-descriptions-item label="入库时间">{{ lotDetail.storageTime }}</el-descriptions-item> -->
      <!-- 更多字段根据接口返回扩展 -->
    </el-descriptions>

    <template #footer>
      <el-button @click="visible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
import { defineProps, defineEmits, ref, watch } from 'vue';
// import { Loading } from '@element-plus/icons-vue';

// 定义Props
const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false
  },
  lotDetail: {
    type: Object,
    default: null
  }
});

// 定义Emits
const emit = defineEmits(['close', 'update:modelValue']);

// 内部显隐变量
const visible = ref(props.modelValue);

// 双向绑定v-model
watch(() => props.modelValue, (val) => {
    console.log(props,"输出一下props")
  visible.value = val;
}, { immediate: true });

watch(() => visible.value, (val) => {
  emit('update:modelValue', val);
});
</script>

<style scoped>
.loading-tip {
  text-align: center;
  padding: 50px 0;
  color: #666;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}
</style>