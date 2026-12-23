<template>
  <el-dialog 
    :title="dialogTitle" 
    v-model="dialogVisible" 
    :width="isFullscreen ? '100%' : '70%'"
    :fullscreen="isFullscreen"
    :before-close="handleClose"
    :show-close="false"
    top="5vh"
    :style="{ height: dialogHeight }"
    class="file-preview-dialog"
    :class="{ 'fullscreen-dialog': isFullscreen }"
    destroy-on-close
    append-to-body>
    
    <!-- 自定义头部 -->
    <template #header="{ close, titleId, titleClass }">
      <div class="dialog-header">
        <div class="header-left">
          <el-icon class="file-icon"><Document /></el-icon>
          <span :id="titleId" :class="titleClass">{{ dialogTitle }}</span>
          <el-tag :type="getFileTypeTag()" size="small" class="file-type-tag">
            {{ getFileType() }}
          </el-tag>
        </div>
        <div class="header-right">
          <el-tooltip content="下载文件" placement="bottom">
            <el-button :icon="Download" circle size="small" @click="downloadFile" />
          </el-tooltip>
          <el-tooltip content="调整高度" placement="bottom">
            <el-dropdown @command="handleHeightChange" trigger="click">
              <el-button circle size="small">
                <el-icon><DCaret /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item command="small">小高度 (70vh)</el-dropdown-item>
                  <el-dropdown-item command="medium">中等高度 (80vh)</el-dropdown-item>
                  <el-dropdown-item command="large">大高度 (90vh)</el-dropdown-item>
                  <el-dropdown-item command="auto">自适应高度</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </el-tooltip>
          <el-tooltip :content="isFullscreen ? '退出全屏' : '全屏显示'" placement="bottom">
            <el-button 
              :icon="isFullscreen ? ScaleToOriginal : FullScreen" 
              circle 
              size="small" 
              @click="toggleFullscreen" />
          </el-tooltip>
          <el-tooltip content="刷新预览" placement="bottom">
            <el-button :icon="Refresh" circle size="small" @click="refreshPreview" />
          </el-tooltip>
          <el-button :icon="Close" circle size="small" @click="close" />
        </div>
      </div>
    </template>

    <!-- 文件信息栏 -->
    <div class="file-info-bar" v-if="showFileInfo">
      <el-row :gutter="20">
        <el-col :span="8">
          <span class="info-label">文件名：</span>
          <span class="info-value">{{ fileName }}</span>
        </el-col>
        <el-col :span="8">
          <span class="info-label">文件类型：</span>
          <span class="info-value">{{ getFileType() }}</span>
        </el-col>
        <el-col :span="8">
          <span class="info-label">预览状态：</span>
          <el-tag :type="previewStatus === 'success' ? 'success' : 'danger'" size="small">
            {{ previewStatus === 'success' ? '正常' : '异常' }}
          </el-tag>
        </el-col>
      </el-row>
    </div>

    <!-- 文件预览区域 -->
    <div class="preview-container" :style="{ height: containerHeight }">
      <!-- 加载状态 -->
      <div v-if="loading" class="loading-container">
        <el-icon class="is-loading" size="50"><Loading /></el-icon>
        <p>正在加载文件预览...</p>
      </div>

      <!-- 预览错误 -->
      <div v-else-if="previewError" class="error-container">
        <el-result
          icon="error"
          title="文件预览失败"
          :sub-title="errorMessage">
          <template #extra>
            <el-button @click="refreshPreview">重新加载</el-button>
            <el-button type="primary" @click="downloadFile">下载文件</el-button>
          </template>
        </el-result>
      </div>

      <!-- Excel文件预览 -->
      <vue-office-excel
        v-else-if="isExcelFile"
        :src="url"
        :style="{ height: previewHeight }"
        @rendered="onPreviewSuccess"
        @error="onPreviewError" />

      <!-- Word文件预览 -->
      <vue-office-docx
        v-else-if="isWordFile"
        :src="url"
        :style="{ height: previewHeight }"
        @rendered="onPreviewSuccess"
        @error="onPreviewError" />

      <!-- PDF文件预览 -->
      <embed 
        v-else-if="isPdfFile" 
        :src="url" 
        :style="{ width: '100%', height: previewHeight }"
        @load="onPreviewSuccess"
        @error="onPreviewError" />

      <!-- PPTX文件预览 -->
      <vue-office-pptx
        v-else-if="isPptxFile"
        :src="url"
        :style="{ width: '100%', height: previewHeight, background: 'white' }"
        @rendered="onPreviewSuccess"
        @error="onPreviewError" />

      <!-- PPT文件预览（老版本格式） -->
      <div v-else-if="isPptFile" class="ppt-container">
        <el-alert
          title="文件格式提示"
          type="warning"
          description="检测到老版本PPT文件(.ppt)，预览效果可能不佳，建议下载查看"
          show-icon
          :closable="false"
          class="ppt-alert">
        </el-alert>
        <div class="ppt-preview-wrapper">
          <vue-office-pptx
            :src="url"
            :style="{ width: '100%', height: '600px', background: 'white', filter: 'brightness(1.2) contrast(1.1)' }"
            @rendered="onPreviewSuccess"
            @error="onPreviewError" />
        </div>
      </div>

      <!-- 图片文件预览 -->
      <div v-else-if="isImageFile" class="image-container">
        <img 
          :src="url" 
          class="preview-image" 
          @load="onPreviewSuccess"
          @error="onPreviewError"
          :style="{ maxWidth: '100%', maxHeight: previewHeight, objectFit: 'contain' }" />
      </div>

      <!-- 不支持的文件类型 -->
      <div v-else class="unsupported-file">
        <el-result
          icon="warning"
          title="不支持预览此文件类型"
          sub-title="请下载文件后查看">
          <template #extra>
            <el-button type="primary" @click="downloadFile">下载文件</el-button>
          </template>
        </el-result>
      </div>
    </div>

    <!-- 底部操作栏 -->
    <template #footer>
      <div class="dialog-footer">
        <div class="footer-center">
          <el-button @click="dialogVisible = false">关闭</el-button>
          <el-button type="primary" @click="downloadFile">
            <el-icon><Download /></el-icon>
            下载文件
          </el-button>
        </div>
      </div>
    </template>
  </el-dialog>
</template>
<script setup>
import { ref, computed, nextTick } from 'vue'
import { ElMessage } from 'element-plus'
import { 
  Document, 
  Download, 
  FullScreen,
  ScaleToOriginal, 
  Refresh, 
  Close, 
  Loading,
  DCaret
} from '@element-plus/icons-vue'

import VueOfficeExcel from '@vue-office/excel'
import '@vue-office/excel/lib/index.css'

import VueOfficeDocx from '@vue-office/docx'

import VueOfficePptx from '@vue-office/pptx'

// ==================== 响应式数据 ====================
const dialogVisible = ref(false)
const loading = ref(false)
const previewError = ref(false)
const errorMessage = ref('')
const previewStatus = ref('success')
const showFileInfo = ref(false) // 默认隐藏文件信息
const isFullscreen = ref(false)
const heightMode = ref('auto') // 'small', 'medium', 'large', 'auto'

// ==================== 组件 Props ====================
const props = defineProps({
  fileUrl: {
    type: String,
    default: '',
  },
  fileName: {
    type: String,
    default: '',
  },
})

// ==================== 计算属性 ====================
const url = computed(() => props.fileUrl)

const fileName = computed(() => {
  // 优先使用传入的文件名，否则从URL中提取
  return props.fileName || url.value.split('/').pop() || 'unknown'
})

const dialogTitle = computed(() => fileName.value)

// 对话框高度控制
const dialogHeight = computed(() => {
  if (isFullscreen.value) return '100vh'
  
  const heightMap = {
    small: '70vh',
    medium: '80vh',
    large: '90vh',
    auto: 'auto'
  }
  
  return heightMap[heightMode.value] || 'auto'
})

// 容器高度控制
const containerHeight = computed(() => {
  if (isFullscreen.value) return 'calc(100vh - 160px)'
  
  const heightMap = {
    small: 'calc(70vh - 160px)',
    medium: 'calc(80vh - 160px)',
    large: 'calc(90vh - 160px)',
    auto: 'auto'
  }
  
  return heightMap[heightMode.value] || 'calc(80vh - 160px)'
})

// 预览区域高度控制
const previewHeight = computed(() => {
  if (isFullscreen.value) return 'calc(100vh - 200px)'
  
  const heightMap = {
    small: 'calc(70vh - 200px)',
    medium: 'calc(80vh - 200px)',
    large: 'calc(90vh - 200px)',
    auto: '600px'
  }
  
  return heightMap[heightMode.value] || 'calc(80vh - 200px)'
})

// ==================== 文件类型判断 ====================

// 支持的文件类型配置
const FILE_TYPES = {
  excel: ['.xlsx', '.xls'],
  word: ['.docx', '.doc'],
  pdf: ['.pdf'],
  pptx: ['.pptx'],
  ppt: ['.ppt'],
  image: ['.jpg', '.jpeg', '.png', '.gif', '.bmp', '.webp', '.svg']
}

// 检查文件是否为指定类型
const checkFileType = (extensions) => {
  return extensions.some(ext => url.value.toLowerCase().includes(ext))
}

// 文件类型计算属性
const isExcelFile = computed(() => checkFileType(FILE_TYPES.excel))
const isWordFile = computed(() => checkFileType(FILE_TYPES.word))
const isPdfFile = computed(() => checkFileType(FILE_TYPES.pdf))
const isPptxFile = computed(() => checkFileType(FILE_TYPES.pptx))
const isPptFile = computed(() => checkFileType(FILE_TYPES.ppt) && !isPptxFile.value)
const isImageFile = computed(() => checkFileType(FILE_TYPES.image))

// 获取文件类型显示名称
const getFileType = () => {
  if (isExcelFile.value) return 'Excel'
  if (isWordFile.value) return 'Word'
  if (isPdfFile.value) return 'PDF'
  if (isPptxFile.value) return 'PowerPoint'
  if (isPptFile.value) return 'PowerPoint (老版本)'
  if (isImageFile.value) return '图片'
  return '未知类型'
}

// 获取文件类型标签样式
const getFileTypeTag = () => {
  if (isExcelFile.value) return 'success'
  if (isWordFile.value) return 'primary'
  if (isPdfFile.value) return 'danger'
  if (isPptxFile.value || isPptFile.value) return 'warning'
  if (isImageFile.value) return 'info'
  return ''
}

// ==================== 组件方法 ====================

/**
 * 打开文件预览对话框
 */
const open = () => {
  dialogVisible.value = true
  loading.value = true
  previewError.value = false
  previewStatus.value = 'success'
  
  // 模拟加载延迟，提升用户体验
  setTimeout(() => {
    loading.value = false
  }, 500)
}

/**
 * 关闭对话框前的处理
 */
const handleClose = (done) => {
  done()
}

/**
 * 文件下载处理函数
 * 使用多种方法确保文件能够以正确的文件名下载
 */
const downloadFile = async () => {
  if (!url.value) {
    ElMessage.error('文件URL无效')
    return
  }

  try {
    // 清理文件名，移除可能导致问题的特殊字符
    const cleanFileName = fileName.value.replace(/[<>:"/\\|?*]/g, '_')
    
    // 尝试使用 fetch + Blob 方式下载（推荐方式）
    await downloadWithFetch(cleanFileName)
    
  } catch (error) {
    console.error('下载失败:', error)
    // 使用备用下载方式
    await fallbackDownload(fileName.value.replace(/[<>:"/\\|?*]/g, '_'))
  }
}

/**
 * 使用 fetch + Blob 方式下载文件
 * 这种方式可以确保下载的文件使用正确的文件名
 */
const downloadWithFetch = async (fileName) => {
  const response = await fetch(url.value)
  if (!response.ok) {
    throw new Error(`网络请求失败: ${response.status}`)
  }
  
  const blob = await response.blob()
  const downloadUrl = window.URL.createObjectURL(blob)
  
  const link = document.createElement('a')
  link.href = downloadUrl
  link.download = fileName
  link.style.display = 'none'
  
  document.body.appendChild(link)
  link.click()
  
  // 清理资源
  setTimeout(() => {
    if (document.body.contains(link)) {
      document.body.removeChild(link)
    }
    window.URL.revokeObjectURL(downloadUrl)
  }, 100)
  
  ElMessage.success(`文件下载已开始: ${fileName}`)
}

/**
 * 备用下载方式
 * 当 fetch 方式失败时使用传统的 a 标签下载
 */
const fallbackDownload = async (fileName) => {
  try {
    // 方式1：传统 a 标签下载
    const link = document.createElement('a')
    link.href = url.value
    link.download = fileName
    link.target = '_blank'
    link.style.display = 'none'
    
    document.body.appendChild(link)
    link.click()
    
    setTimeout(() => {
      if (document.body.contains(link)) {
        document.body.removeChild(link)
      }
    }, 100)
    
    ElMessage.success(`文件下载已开始: ${fileName}`)
    
  } catch (linkError) {
    console.warn('传统下载方式失败，使用最后备用方法:', linkError)
    
    // 方式2：直接打开新窗口（最后备用）
    try {
      window.open(url.value, '_blank')
      ElMessage.success('文件已在新窗口打开，请右键保存')
    } catch (openError) {
      console.error('所有下载方法都失败:', openError)
      ElMessage.error('下载失败，请检查网络连接后重试')
    }
  }
}

/**
 * 切换全屏模式
 */
const toggleFullscreen = () => {
  isFullscreen.value = !isFullscreen.value
  ElMessage.info(isFullscreen.value ? '已开启全屏模式' : '已退出全屏模式')
}

/**
 * 处理高度模式切换
 */
const handleHeightChange = (command) => {
  heightMode.value = command
  const heightNames = {
    small: '小高度',
    medium: '中等高度',
    large: '大高度',
    auto: '自适应高度'
  }
  ElMessage.success(`已切换到${heightNames[command]}`)
}

/**
 * 刷新预览
 */
const refreshPreview = () => {
  loading.value = true
  previewError.value = false
  previewStatus.value = 'success'
  
  setTimeout(() => {
    loading.value = false
    ElMessage.success('预览已刷新')
  }, 1000)
}

/**
 * 预览成功回调
 */
const onPreviewSuccess = () => {
  previewStatus.value = 'success'
  previewError.value = false
  loading.value = false
}

/**
 * 预览失败回调
 */
const onPreviewError = (error) => {
  console.error('文件预览失败:', error)
  previewStatus.value = 'error'
  previewError.value = true
  loading.value = false
  errorMessage.value = '文件加载失败，可能是网络问题或文件格式不支持'
  ElMessage.error('文件预览失败')
}

// ==================== 组件暴露方法 ====================
defineExpose({
  open,
})
</script>

<style scoped>
.file-preview-dialog {
  border-radius: 8px;
}

.fullscreen-dialog {
  border-radius: 0 !important;
}

:deep(.el-dialog) {
  border-radius: 8px;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.15);
  max-height: 95vh;
  overflow-y: auto;
}

:deep(.fullscreen-dialog .el-dialog) {
  border-radius: 0 !important;
  margin: 0 !important;
  width: 100% !important;
  height: 100% !important;
  max-width: none !important;
  max-height: none !important;
  top: 0 !important;
  left: 0 !important;
  transform: none !important;
}

:deep(.el-dialog__header) {
  padding: 0 !important;
  border-bottom: 1px solid #ebeef5;
}

:deep(.el-dialog__body) {
  padding: 0 !important;
}

:deep(.fullscreen-dialog .el-dialog__body) {
  height: calc(100vh - 120px) !important;
  overflow: hidden;
}

:deep(.el-dialog__footer) {
  padding: 10px 20px !important;
  border-top: 1px solid #ebeef5;
  background-color: #fafafa;
}

.dialog-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 20px;
  background: linear-gradient(135deg, #f7f8fc 0%, #eef1f6 100%);
  color: #606266;
  border-radius: 8px 8px 0 0;
  border-bottom: 1px solid #e4e7ed;
}

.fullscreen-dialog .dialog-header {
  border-radius: 0 !important;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 10px;
}

.file-icon {
  font-size: 20px;
}

.file-type-tag {
  margin-left: 8px;
}

.header-right {
  display: flex;
  gap: 8px;
}

.header-right .el-button {
  background: #ffffff;
  border: 1px solid #dcdfe6;
  color: #606266;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.header-right .el-button:hover {
  background: #ecf5ff;
  border-color: #b3d8ff;
  color: #409eff;
}

.file-info-bar {
  padding: 15px 20px;
  background-color: #f8f9fa;
  border-bottom: 1px solid #ebeef5;
}

.info-label {
  font-weight: 600;
  color: #606266;
}

.info-value {
  color: #303133;
  margin-left: 5px;
}

.preview-container {
  position: relative;
  overflow-y: auto;
  background-color: #fafafa;
  padding: 20px;
}

.fullscreen-dialog .preview-container {
  height: calc(100vh - 160px) !important;
  max-height: none !important;
}

.loading-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 400px;
  color: #909399;
}

.loading-container p {
  margin-top: 15px;
  font-size: 14px;
}

.ppt-container {
  background: white;
  border-radius: 6px;
  overflow: hidden;
}

.ppt-alert {
  margin-bottom: 20px;
}

.ppt-preview-wrapper {
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  background: white;
  overflow: hidden;
}

.image-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 400px;
  background: white;
  border-radius: 6px;
  border: 1px solid #ebeef5;
}

.preview-image {
  border-radius: 4px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.unsupported-file,
.error-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 400px;
}

.dialog-footer {
  display: flex;
  justify-content: center;
  align-items: center;
}

.footer-center {
  display: flex;
  align-items: center;
  gap: 10px;
}

/* Office组件样式优化 */
:deep(.pptx-preview-wrapper) {
  width: 100% !important;
  height: 100% !important;
  background: white !important;
  border-radius: 6px;
  overflow: hidden;
}

:deep(.pptx-preview-wrapper .pptx-canvas) {
  background: white !important;
}

:deep(.pptx-preview-wrapper .pptx-slide) {
  background: white !important;
}

/* 滚动条样式 */
.preview-container::-webkit-scrollbar {
  width: 8px;
}

.preview-container::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 4px;
}

.preview-container::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 4px;
}

.preview-container::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}

/* 响应式设计 */
@media (max-width: 768px) {
  .dialog-header {
    flex-direction: column;
    gap: 10px;
    text-align: center;
  }
  
  .file-info-bar .el-row {
    flex-direction: column;
    gap: 10px;
  }
  
  .footer-center {
    flex-direction: column;
    gap: 15px;
  }
}
</style>
