<template>
  <el-table :data="tableData" border style="width: 100%">
    <!-- <el-table-column prop="id" label="序号" width="80" /> -->
      <el-table-column prop="deptName" label="部门" />
       <el-table-column prop="userName" label="人员" />
           <el-table-column prop="workContent" label="工作内容" />
                   <el-table-column prop="workHours" label="工作时长" />
                                   <el-table-column prop="content" label="备注" />
            
    <!-- <el-table-column prop="problem" label="需解决问题" /> -->
    <!-- <el-table-column prop="plan" label="解决计划" /> -->

       <!-- 附件列 -->
    <el-table-column label="附件" min-width="240">
      <template #default="scope">
        <div v-if="scope.row.fileList && scope.row.fileList.length > 0">

                      <template v-for="item in  scope.row.fileList" >
                              
                                            <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath "
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                   
                                </template>
           
        </div>
        <span v-else style="color: #999;">无附件</span>
      </template>
    </el-table-column>
  </el-table>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import AttachmentList from '/@/components/AttachmentList/index.vue'

const baseURL = import.meta.env.VITE_BASE_API // api的base_url

const props = defineProps<{
  jsonData: string
}>()

const tableData = ref<any[]>([])

// 监听父组件传入的 JSON 字符串
watch(
  () => props.jsonData,
  (val) => {
    // console.log(val ," 到底是个什么飞机")
    if (val) {
      try {
        // files: [
    //   { fileName: '死锁分析.pdf', filePath: '/files/reports/deadlock_report.pdf' }
    // ]
        const testData =JSON.parse(val)[0].fileList
        // console.log(testData ,"好傻逼")
        const teFiles =[]
        testData.forEach(element => {
           var name = element.name;
           var filePath = element.response.result[0].filePath
           teFiles.push({
              fileName : name,
              filePath :filePath
           })
        });
        // console.log(teFiles ,"这里应该就有数据了")
        tableData.value = JSON.parse(val)
        tableData.value[0].fileList = teFiles
        // console.log(tableData.value[0],"应该是这里有问题")
      } catch (e) {
        console.error('解析 JSON 失败:', e)
        tableData.value = []
      }
    } else {
      tableData.value = []
    }
  },
  { immediate: true }
)

const getPathSrc = (arr) => {
    if (arr) {
      console.log(arr,"AAA")
        const tt = JSON.parse(arr)
        return tt
    } else {
        return '-'
    }
}
/**
 * 点击附件文件名
 * @param file 附件对象 { fileName, filePath }
 */
const handleFileClick = (file: { fileName: string; filePath: string }) => {
  // 此处实现具体逻辑，例如下载或预览
  console.log('点击了文件:', file)
  // 你可以在这里调用接口或 window.open(file.filePath) 等
}
</script>

<style scoped>
.file-tag {
  margin-right: 6px;
  cursor: pointer;
}
.file-tag:hover {
  background-color: #409eff;
  color: white;
}
</style>