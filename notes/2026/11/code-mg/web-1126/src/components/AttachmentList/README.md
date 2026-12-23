# AttachmentList 附件列表组件

一个通用的附件列表展示组件，支持文件预览和下载功能，内置了强大的文件预览对话框。

## 功能特性

- 📁 支持多文件展示
- 👀 内置文件预览功能（支持 Excel、Word、PDF、PPT、图片等格式）
- 📥 文件下载功能
- 🎨 美观的UI设计
- 📱 响应式布局
- 🔧 高度可定制
- 🖼️ 集成专业的文件预览对话框

## 基本用法

```vue
<template>
  <!-- 使用内置预览功能（推荐） -->
  <AttachmentList
    :file-names="fileNames"
    :file-paths="filePaths"
    :base-url="baseURL"
    :enable-builtin-preview="true"
    @download="handleDownload" />
    
  <!-- 使用自定义预览功能 -->
  <AttachmentList
    :file-names="fileNames"
    :file-paths="filePaths"
    :base-url="baseURL"
    :enable-builtin-preview="false"
    @preview="handlePreview"
    @download="handleDownload" />
</template>

<script setup>
import AttachmentList from '@/components/AttachmentList/index.vue'

// 文件数据（用逗号分隔多个文件）
const fileNames = ref('报告.pdf,数据.xlsx,图片.png')
const filePaths = ref('uploads/report.pdf,uploads/data.xlsx,uploads/image.png')
const baseURL = 'https://your-api.com'

// 处理预览（仅在 enableBuiltinPreview: false 时需要）
const handlePreview = (data) => {
  console.log('预览文件:', data)
  // data = { url, fileName, index }
}

// 处理下载（可选，用于自定义下载逻辑）
const handleDownload = (data) => {
  console.log('下载文件:', data)
  // data = { url, fileName, index }
  // 注意：即使不处理此事件，组件也会执行默认下载行为
}
</script>
```

## API

### Props

| 参数 | 说明 | 类型 | 默认值 |
|------|------|------|--------|
| fileNames | 文件名称，多个文件用逗号分隔 | String | '' |
| filePaths | 文件路径，多个路径用逗号分隔 | String | '' |
| baseUrl | 基础URL，用于拼接完整的文件地址 | String | '' |
| label | 标签文本 | String | '附件' |
| enableNamePreview | 是否启用文件名点击预览 | Boolean | true |
| enableBuiltinPreview | 是否启用内置预览功能 | Boolean | true |

### Events

| 事件名 | 说明 | 回调参数 |
|--------|------|----------|
| preview | 点击预览时触发（仅在 enableBuiltinPreview: false 时生效） | `{ url, fileName, index }` |
| download | 点击下载时触发（可选，用于自定义下载逻辑） | `{ url, fileName, index }` |

### 使用场景

1. **报告查询页面** - 展示报告附件
2. **表单详情页** - 显示表单相关文件
3. **通知公告** - 展示公告附件
4. **项目管理** - 显示项目相关文档
5. **任何需要展示文件列表的地方**

## 完整示例

### 在表单中使用

```vue
<template>
  <el-form>
    <el-form-item label="基本信息">
      <!-- 其他表单项 -->
    </el-form-item>
    
    <!-- 附件展示 -->
    <el-form-item label="相关附件">
      <AttachmentList
        :file-names="formData.attachmentNames"
        :file-paths="formData.attachmentPaths"
        :base-url="apiBaseUrl"
        label="表单附件"
        @preview="openPreviewDialog"
        @download="downloadAttachment" />
    </el-form-item>
  </el-form>
  
  <!-- 文件预览对话框 -->
  <FilePreviewDialog ref="previewDialog" />
</template>

<script setup>
import AttachmentList from '@/components/AttachmentList/index.vue'
import FilePreviewDialog from '@/components/FilePreviewDialog.vue'

const formData = ref({
  attachmentNames: '设计方案.pdf,预算表.xlsx',
  attachmentPaths: 'files/design.pdf,files/budget.xlsx'
})

const apiBaseUrl = import.meta.env.VITE_BASE_API

const previewDialog = ref(null)

const openPreviewDialog = (data) => {
  previewDialog.value.open(data.url, data.fileName)
}

const downloadAttachment = (data) => {
  // 创建下载链接
  const link = document.createElement('a')
  link.href = data.url
  link.download = data.fileName
  link.click()
}
</script>
```

## 样式定制

组件使用了 scoped 样式，如果需要自定义样式，可以使用深度选择器：

```vue
<style scoped>
:deep(.attachment-list) {
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  padding: 12px;
}

:deep(.attachment-row) {
  background-color: #f8f9fa;
}
</style>
```
