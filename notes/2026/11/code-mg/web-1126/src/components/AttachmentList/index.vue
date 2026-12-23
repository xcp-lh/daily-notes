<template>
  <div class="attachment-list" v-if="fileNames && filePaths">
    <template v-for="(name, idx) in fileNameArray" :key="idx">
      <div class="attachment-row">
        <el-icon class="file-icon">
          <Document />
        </el-icon>
        <span
          class="file-name"
          @click="handlePreview(getFileUrl(idx), name)"
          :title="name">
          {{ name }}
        </span>
      </div>
    </template>
    
    <!-- 集成的文件预览对话框 -->
    <viewAnyFile 
      :file-url="previewFileUrl" 
      :file-name="previewFileName" 
      ref="viewFile" />
  </div>
</template>

<script setup>
import { computed, ref } from 'vue'
import { Document } from '@element-plus/icons-vue'
import viewAnyFile from './viewAnyFile.vue'

// ==================== 组件 Props ====================
const props = defineProps({
  /** 文件名称，多个文件用逗号分隔 */
  fileNames: {
    type: String,
    default: ''
  },
  /** 文件路径，多个路径用逗号分隔 */
  filePaths: {
    type: String,
    default: ''
  },
  /** 基础URL */
  baseUrl: {
    type: String,
    default: ''
  },
  /** 是否显示文件名点击预览 */
  enableNamePreview: {
    type: Boolean,
    default: true
  },
  /** 是否启用内置预览功能 */
  enableBuiltinPreview: {
    type: Boolean,
    default: true
  }
})

// ==================== 组件事件 ====================
const emit = defineEmits(['preview', 'download'])

// ==================== 响应式数据 ====================
const viewFile = ref(null)
const previewFileUrl = ref('')
const previewFileName = ref('')

// ==================== 计算属性 ====================
/** 将文件名字符串转换为数组 */
const fileNameArray = computed(() => {
  return props.fileNames ? props.fileNames.split(',').filter(name => name.trim()) : []
})

/** 将文件路径字符串转换为数组 */
const filePathArray = computed(() => {
  return props.filePaths ? props.filePaths.split(',').filter(path => path.trim()) : []
})

// ==================== 组件方法 ====================
/**
 * 获取完整的文件URL
 * @param {number} index 文件索引
 * @returns {string} 完整的文件URL
 */
const getFileUrl = (index) => {
  const path = filePathArray.value[index]
  if (!path) return ''
  
  // 如果路径已经是完整URL，直接返回
  if (path.startsWith('http://') || path.startsWith('https://')) {
    return path
  }
  
  // 否则拼接基础URL
  const baseUrl = props.baseUrl || ''

    console.log(baseUrl,"这里那 ")
  const returnUrl = baseUrl ? `${baseUrl}/${path}` : path
console.log(returnUrl,"获取完整的文件URL")

  if (returnUrl.startsWith('http://') || returnUrl.startsWith('https://')) {
    return returnUrl
  }



  return  "http://192.168.2.14:90/"+returnUrl  //补足特殊异常情况
}

/**
 * 处理文件预览
 * @param {string} url 文件URL
 * @param {string} fileName 文件名
 */
const handlePreview = (url, fileName) => {
  if (props.enableBuiltinPreview) {
    // 使用内置预览功能
    previewFileUrl.value = url
    // console.log(url,"test")
    previewFileName.value = fileName
    viewFile.value?.open()
  } else {
    // 触发外部预览事件
    emit('preview', {
      url,
      fileName,
      index: fileNameArray.value.indexOf(fileName)
    })
  }
}

/**
 * 处理文件下载（备用方法，当前版本主要通过预览窗口下载）
 * @param {string} url 文件URL
 * @param {string} fileName 文件名
 */
const handleDownload = (url, fileName) => {
  // 触发下载事件，让父组件有机会自定义下载逻辑
  emit('download', {
    url,
    fileName,
    index: fileNameArray.value.indexOf(fileName)
  })
  
  // 执行默认下载（备用方法）
  try {
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.target = '_blank'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
  } catch (error) {
    console.error('下载失败:', error)
  }
}
</script>

<style scoped>
.attachment-list {
  color: #666;
  font-size: 15px;
}

.file-icon {
  color: #409eff;
  font-size: 16px;
  margin-right: 8px;
  transition: color 0.3s ease;
  flex-shrink: 0;
}

.attachment-row:hover .file-icon {
  color: #66b1ff;
}

.meta-label {
  color: #999;
  margin-right: 4px;
  font-weight: 500;
}

.attachment-row {
  display: flex;
  align-items: center;
  margin-bottom: 6px;
  padding: 0px 4px;
  border-bottom: 1px solid #f0f2f5;
  transition: all 0.3s ease;
  border-radius: 6px;
}

.attachment-row:last-child {
  border-bottom: none;
  margin-bottom: 0;
}

.attachment-row:hover {
  background-color: #f8fafe;
  border-radius: 6px;
  padding-left: 8px;
  padding-right: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.04);
}

.file-name {
  flex: 1;
  color: #409eff;
  font-size: 14px;
  word-break: break-all;
  cursor: pointer;
  transition: all 0.3s ease;
  line-height: 1.5;
  padding: 2px 2px;
  border-radius: 4px;
  background: transparent;
  border: 1px solid transparent;
  font-weight: 500;
  text-decoration: none;
}

.file-name:hover {
  color: #66b1ff;
  background: linear-gradient(135deg, #ecf5ff 0%, #f0f9ff 100%);
  border-color: #b3d8ff;
  transform: translateY(-1px);
  box-shadow: 0 2px 8px rgba(64, 158, 255, 0.15);
  text-decoration: underline;
}

/* 响应式设计 */
@media (max-width: 768px) {
  .attachment-row {
    padding: 0px 8px;
  }
  
  .file-name {
    margin-left: 4px;
    font-size: 13px;
    padding: 4px 4px;
  }
  
  .file-icon {
    font-size: 14px;
    margin-right: 6px;
  }
}
</style>
