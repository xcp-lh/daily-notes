<template>
  <div class="excel-import-container">
    <div class="template-download-alert">
      <el-alert 
        title="请务必在 Excel 的【排序】列中通过数字编码（如 1、1.1、1.1.1）来定义任务的上下级关系，系统将自动识别树状层级。" 
        type="success" 
        show-icon 
        :closable="false"
      >
        <template #default>
          <div style="margin-top: 8px;">
            <el-button type="primary" link icon="Download" @click="downloadTemplate">
              下载基于编码排序的《任务导入标准模板.xlsx》
            </el-button>
          </div>
        </template>
      </el-alert>
    </div>

    <el-upload
      class="excel-uploader"
      drag
      action="#"
      :auto-upload="false"
      :show-file-list="false"
      :on-change="handleFileChange"
      accept=".xlsx, .xls"
    >
      <el-icon class="el-icon--upload"><upload-filled /></el-icon>
      <div class="el-upload__text">将 Excel 文件拖到此处，或<em>点击上传</em></div>
    </el-upload>

    <!-- 预览区域 -->
    <div v-if="flatData.length > 0" class="preview-section">
      <h3>解析结果预览 (共 {{ flatData.length }} 条)</h3>
      <el-table :data="flatData" border style="width: 100%" max-height="300">
        <el-table-column prop="sort" label="排序 (编码)" width="110" />
        <el-table-column prop="id" label="ID (string)" width="90" />
        <el-table-column prop="parentId" label="父ID (string)" width="110" />
        <el-table-column prop="level" label="层级" width="70" />
        <el-table-column prop="taskName" label="任务名称" min-width="180">
          <template #default="scope">
            <!-- 仅在前端 UI 保留缩进渲染，方便用户肉眼校验层级是否正确 -->
            <span :style="{ paddingLeft: Number(scope.row.level) * 16 + 'px', fontWeight: scope.row.level === '0' ? 'bold' : 'normal' }">
              <span v-if="Number(scope.row.level) > 0">└─ </span>{{ scope.row.taskName }}
            </span>
          </template>
        </el-table-column>
        <el-table-column prop="owner" label="负责人" width="100" />
        <el-table-column prop="startDate" label="开始日期" width="110" />
        <el-table-column prop="status" label="项目状态" width="100" />
      </el-table>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage, type UploadFile } from 'element-plus'
import { UploadFilled, Download } from '@element-plus/icons-vue'
import * as XLSX from 'xlsx-js-style' // 统一使用你指定的依赖库导入

// 定义接口，所有的主外键、层级、排序全部定义为严格的 string 类型
interface FlatTaskItem {
  id: string;
  parentId: string; // 顶级为 ""
  level: string;    // 顶级为 "0"
  taskName: string;
  startDate: string;
  endDate: string;
  progress: string;
  owner: string;
  status: string;
  sort: string;     // 存储 "1"、"1.1" 等编码字符串
  assistant: string;
  content: string;
  standard: string;
}

// 列名映射表
const columnMapping: Record<string, keyof Omit<FlatTaskItem, 'id' | 'parentId' | 'level'>> = {
  '任务名称': 'taskName',
  '计划开始日期': 'startDate',
  '计划结束日期': 'endDate',
  '进度': 'progress',
  '任务负责人': 'owner',
  '项目状态': 'status',
  '排序': 'sort',
  '协助人': 'assistant',
  '项目内容': 'content',
  '完成标准': 'standard'
}

const flatData = ref<FlatTaskItem[]>([])

const emit = defineEmits<{
  (e: 'on-success', data: FlatTaskItem[]): void
}>()

const downloadTemplate = () => {
  const link = document.createElement('a')
  link.href = '/task_import_template.xlsx'
  link.setAttribute('download', '任务导入标准模板.xlsx')
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
}

const handleFileChange = (uploadFile: UploadFile) => {
  const rawFile = uploadFile.raw
  if (!rawFile) return

  const reader = new FileReader()
  reader.onload = (e) => {
    try {
      const data = e.target?.result
      const workbook = XLSX.read(data, { type: 'binary' })
      const firstSheetName = workbook.SheetNames
      const worksheet = workbook.Sheets[firstSheetName]
      
      flatData.value = parseExcelToFlatJson(worksheet)
      ElMessage.success('Excel 解析成功！已完成编码层级映射。')
      
      emit('on-success', flatData.value)
    } catch (error) {
      console.error(error)
      ElMessage.error('Excel 解析失败')
    }
  }
  reader.readAsBinaryString(rawFile)
}

// 核心排序编码（WBS）解析算法
const parseExcelToFlatJson = (sheet: XLSX.WorkSheet): FlatTaskItem[] => {
  const result: FlatTaskItem[] = []
  const range = XLSX.utils.decode_range(sheet['!ref'] || 'A1:A1')
  
  // 1. 解析表头，建立列名到字段的索引关系
  const headerMap: Record<number, string> = {}
  for (let col = range.s.c; col <= range.e.c; col++) {
    const cellAddress = XLSX.utils.encode_cell({ r: range.s.r, c: col })
    const cell = sheet[cellAddress]
    if (cell && cell.v) {
      const headerName = String(cell.v).trim()
      if (columnMapping[headerName]) {
        headerMap[col] = columnMapping[headerName]
      }
    }
  }

  const rawRows: any[] = []
  let sequence = 1

  // 2. 纯数据抽取，为每行分配纯字符串格式的基础值
  for (let row = range.s.r + 1; row <= range.e.r; row++) {
    const rowData: any = {
      id: String(sequence), // 自增临时 ID 统一转为 string
      parentId: '',
      level: '0',
      taskName: '', startDate: '', endDate: '', progress: '',
      owner: '', status: '', sort: '', assistant: '', content: '', standard: ''
    }

    let hasData = false
    for (let col = range.s.c; col <= range.e.c; col++) {
      const fieldName = headerMap[col]
      if (!fieldName) continue

      const cellAddress = XLSX.utils.encode_cell({ r: row, c: col })
      const cell = sheet[cellAddress]
      if (cell && cell.v !== undefined) {
        rowData[fieldName] = String(cell.v).trim()
        if (fieldName === 'taskName' && rowData[fieldName]) {
          hasData = true
        }
      }
    }

    if (hasData) {
      rawRows.push(rowData)
      sequence++
    }
  }

  // 3. 核心节点匹配：利用 sort 字符串编码计算父子链
  const codeToIdMap: Record<string, string> = {}
  
  // 将所有节点的【排序编码 => 系统分配的自增临时ID】进行全局注册
  rawRows.forEach(row => {
    if (row.sort) {
      codeToIdMap[row.sort] = row.id
    }
  })

  // 遍历计算真正的 parentId 和 level 树级指标
  rawRows.forEach(row => {
    const code = row.sort || '1'
    
    // if(code ==='1')  row.parentId ="0"

    // 计算点号的个数决定深度等级（例："1"->0, "1.1"->1, "1.1.2"->2）
    const dotCount = (code.match(/\./g) || []).length
    row.level = String(dotCount)

    // 切割出父级编码（例："1.1.2" 切割后找 "1.1"）
    if (dotCount > 0) {
      const lastDotIndex = code.lastIndexOf('.')
      const parentCode = code.substring(0, lastDotIndex)
      
      // 在注册表里寻找父级编码，找不到则兜底设为空字符串
      row.parentId = codeToIdMap[parentCode] || ''
    } else {
      // 顶级节点 parentId 直接为空字符串
      row.parentId = ''
    }

    result.push(row as FlatTaskItem)
  })

  return result
}
</script>

<style scoped>
.excel-import-container { padding: 10px 0; }
.template-download-alert { margin-bottom: 20px; }
.excel-uploader { margin-bottom: 20px; }
.preview-section h3 { margin-bottom: 10px; font-size: 15px; color: #606266; }
</style>
