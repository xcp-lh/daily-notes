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
import * as XLSX from 'xlsx-js-style'

// ✅甘特类型固定枚举
export type GanttType = 'Project' | 'Stage' | 'Task'

interface FlatTaskItem {
  id: string;
  parentId: string; // 根节点sort=1 parentId="0"
  level: string;
  taskName: string;
  startDate: string;
  endDate: string;
  progress: string;
  owner: string;
  status: string;
  sort: string;
  assistant: string;
  content: string;
  standard: string;
  // ✅新增字段
  taskLabel: string;      //项目类型
  ganttType: GanttType;   //甘特类型 Project / Stage / Task
}

// ✅表头映射新增【项目类型】【甘特类型】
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
  '完成标准': 'standard',
  '项目类型': 'taskLabel',
  '甘特类型': 'ganttType'
}

// 新增工具函数，放在script里面
function excelValueToDateStr(val: any): string {
  if (!val) return ''
  if (val instanceof Date) {
    const y = val.getFullYear()
    const m = String(val.getMonth() + 1).padStart(2, '0')
    const d = String(val.getDate()).padStart(2, '0')
    return `${y}-${m}-${d}`
  }
  if (typeof val === 'number') {
    const dt = XLSX.SSF.parse_date_code(val)
    const y = dt.y
    const m = String(dt.m).padStart(2, '0')
    const d = String(dt.d).padStart(2, '0')
    return `${y}-${m}-${d}`
  }
  return String(val).trim()
}


// ✅允许的甘特类型集合（做校验，忽略大小写）
const allowGanttType:Set<string> = new Set(['Project','Stage','Task'])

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
      const workbook = XLSX.read(data, {
         type: 'binary' ,
         cellDates: true // ✅关键开启
        })
      const firstSheetName = workbook.SheetNames[0]
      const worksheet = workbook.Sheets[firstSheetName]

      flatData.value = parseExcelToFlatJson(worksheet)
      ElMessage.success('Excel 解析成功！已完成编码层级映射。')
      emit('on-success', flatData.value)
    } catch (error: any) {
      console.error(error)
      ElMessage.error(error?.message || 'Excel解析失败')
    }
  }
  reader.readAsBinaryString(rawFile)
}



const parseExcelToFlatJson = (sheet: XLSX.WorkSheet): FlatTaskItem[] => {
  const result: FlatTaskItem[] = []
  const range = XLSX.utils.decode_range(sheet['!ref'] || 'A1:A1')

  //1.解析表头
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

  //2.读取原始行
  for (let row = range.s.r + 1; row <= range.e.r; row++) {
    const rowData: any = {
      id: crypto.randomUUID(),
      parentId: '',
      level: '0',
      taskName: '', startDate: '', endDate: '', progress: '',
      owner: '', status: '', sort: '', assistant: '', content: '', standard: '',
      taskLabel: '',
      ganttType: ''
    }
    let hasData = false
    for (let col = range.s.c; col <= range.e.c; col++) {
      const fieldName = headerMap[col]
      if (!fieldName) continue
      const cellAddress = XLSX.utils.encode_cell({ r: row, c: col })
      const cell = sheet[cellAddress]
      if (cell && cell.v !== undefined) {
        let val = String(cell.v).trim()
        // ✅甘特类型：统一首字母大写校验兼容用户输入大小写
       // ✅如果是【计划开始日期 / 计划结束日期】字段，做日期转换
        if (fieldName === 'startDate' || fieldName === 'endDate') {
        val = excelValueToDateStr(val)
     
        const date = new Date(val);

        // 使用 'en-CA' (加拿大英语) 默认就是 yyyy-mm-dd 格式
        const formattedDate = new Intl.DateTimeFormat('en-CA').format(date);

        console.log(formattedDate,"one "); // 输出: 2026-01-01
          val = formattedDate
      } else if(fieldName === 'ganttType')
      {
          val = val.charAt(0).toUpperCase() + val.slice(1).toLowerCase()
          if(!allowGanttType.has(val)){
            throw new Error(`第${row+1}行甘特类型非法！只允许：Project、Stage、Task`)
          }
        }
        rowData[fieldName] = val
        if (fieldName === 'taskName' && rowData[fieldName]) {
          hasData = true
        }
      }
    }
    if (hasData) {
      rawRows.push(rowData)
    }
  }

  //校验：必须有且仅有一条sort="1"根节点
  const rootRows = rawRows.filter(r => r.sort === '1')
  if (rootRows.length === 0) {
    throw new Error("校验失败：Excel【排序】列必须存在一条编码=1的根任务！")
  }
  if (rootRows.length > 1) {
    throw new Error(`校验失败：发现${rootRows.length}条排序=1的任务，只允许存在1条根任务！`)
  }

 
  const codeToIdMap: Record<string, string> = {}
  const codeToRowIndex: Record<string, number> = {}   // 编码 → Excel物理行号，用于报错定位
  rawRows.forEach((row, idx) => {
    if (row.sort) {
      codeToIdMap[row.sort] = row.id
      codeToRowIndex[row.sort] = idx + 2              // +2：表头占第1行，数据从第2行起
    }
  })
  rawRows.forEach((row, idx) => {
    const code = String(row.sort)
    const excelRow = idx + 2

    // 1. 根节点：parentId 固定为 "0"（非空）
    if (code === '1') {
      row.level = '0'
      row.parentId = '0'
      result.push(row as FlatTaskItem)
      return
    }

    // 2. 编码格式校验：必须以1开头、逐级以正整数递增，禁止空段（1..1 / 1.1.）和非1开头的编码
    if (!/^1(\.[1-9]\d*)+$/.test(code)) {
      throw new Error(`第${excelRow}行【排序】编码「${code}」非法：必须形如 1 → 1.1 → 1.1.1，各段均为正整数，不允许空段`)
    }

    // 3. 解析层级与父编码
    const dotCount = (code.match(/\./g) || []).length
    row.level = String(dotCount)
    const lastDotIndex = code.lastIndexOf('.')
    const parentCode = code.substring(0, lastDotIndex)

    // 4. 父编码必须真实存在，否则抛错（杜绝 parentId 为空）
    if (!codeToIdMap[parentCode]) {
      throw new Error(`第${excelRow}行【排序】编码「${code}」的上级编码「${parentCode}」在Excel中不存在，请检查层级是否断档（例如 1.2 之前必须有已定义的 1，或 1.2.1 之前必须有 1.2）`)
    }
    row.parentId = codeToIdMap[parentCode]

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
