<!-- src/components/PlmFormViewer.vue -->
<template>
    <div class="plm-form-viewer">
      <v-form-render
        :form-json="formJson"
        :form-data="formData"
        :preview="false"
        :disabled="false"
        @formChange="handleFormChange"
      />
    </div>
  </template>
  
  <script lang="ts" setup>
  import { ref } from 'vue'
  
  // 示例表单 JSON（通常来自后端或 OA 系统）
  const formJson = ref(
    {
    widgetList: [
      {
        type: 'input',
        label: '项目名称',
        model: 'projectName',
        options: {
          required: true,
          placeholder: '请输入项目名称'
        }
      },
      {
        type: 'date',
        label: '立项日期',
        model: 'startDate',
        options: {
          required: true
        }
      }
    ]
  }
)
  
  // 示例数据（可以传空对象）
  const formData = ref({
    projectName: '',
    startDate: ''
  })
  
  // 监听表单变化（可选）
  function handleFormChange(newData: any) {
    console.log('表单数据变更:', newData)
  }
  </script>
  
  <style scoped>
  .plm-form-viewer {
    padding: 20px;
  }
  </style>
  