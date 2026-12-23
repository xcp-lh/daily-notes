<template>
  <el-dialog
    v-model="localVisible"
    :title="`APQP 文件 `"
    width="96%"
    destroy-on-close
    :close-on-click-modal="false"
    @close="handleClose"
  >
  <!-- stripe 去掉条纹-->
    <el-table
      :data="tableData"
      border
      style="width: 100%"
         :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
      v-loading="tableLoading"
            :row-class-name="getRowClassName"
    >

    <el-table-column label="工作内容附件" width="290">
      <template #default="scope" >
    
        
        

                      <template v-for="item in getPathSrc(scope.row.filePath)" :key="item.erfNo">
                              
                                        <!-- 用以下组件替换之前的EL-LINK -->
                                         <AttachmentList   
                                            :file-names="item.fileName"
                                            :file-paths="item.filePath"
                                            :base-url="baseURL"
                                            :enable-builtin-preview="true" />
                                </template>
          </template>
    
    </el-table-column>
      <!-- 固定字段列 -->
      <el-table-column prop="topTaskName" label="项目名称" />
      <el-table-column prop="taskName" label="任务名称"  />
      <el-table-column prop="ownerNames" label="任务负责人"/>
      <el-table-column prop="createTime" label="创建时间"  />

     
  
    </el-table>
  </el-dialog>
</template>

<script setup lang="ts">
import { defineProps, defineEmits, onMounted, ref ,watch} from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {updatePlmFileByErfNo,cancelPlmFileByErfNo} from '/@/api/backend/taskManage/list'
import AttachmentList from '/@/components/AttachmentList/index.vue'

import { useAdminInfo } from '/@/stores/adminInfo'

const adminInfo = useAdminInfo()
// 定义Props（接收父组件传递的数据）
const props = defineProps({
  modelValue: { // v-model绑定的显隐状态
    type: Boolean,
    default: false
  },
  tableData: { // 表格数据
    type: Array,
    default: () => []
  },
  tableLoading: { // 加载状态
    type: Boolean,
    default: false
  }
})


const baseURL = import.meta.env.VITE_BASE_API // api的base_url

// 定义Emits（向父组件传递事件）
const emit = defineEmits(['update:modelValue', 'editRow','refresh-table-data'])


const uploadUrl = import.meta.env.VITE_AXIOS_BASE_URL + 'api/Files/Upload' 
 const tokenHeader = { 'Authorization': window.localStorage.getItem('token') } 

const localVisible = ref(props.modelValue)

const chipName = ref('')

const isHide = ref(false)

onMounted(() =>{
   isHide.value = adminInfo.isDepartmentLeader
  //  console.log(adminInfo.isDepartmentLeader ," boolean")
})

// 监听父组件传递的modelValue变化，同步到本地变量
watch(()=>props.modelValue ,(newVal) =>{
 
  // emit('update:modelValue',newVal)
  localVisible.value = newVal
  if(props.tableData && props.tableData.length > 0) {
      chipName.value = props.tableData[0].creator
  }

})

// 关闭弹窗（通知父组件更新显隐状态）
const handleClose = () => {
  emit('update:modelValue', false)
}

const getPathSrc = (arr:any) => {
    if (arr) {
        const tt = JSON.parse(arr)
        return tt
    } else {
        return '-'
    }
}

// 编辑行（通知父组件处理编辑逻辑） || 回调父页面组件事件
const handleEdit = (row:any) => {
  ElMessageBox.prompt('修改处置说明', '编辑', {
    inputValue: row.disposalDesc,
    inputType: 'textarea',
    confirmButtonText: '保存',
    cancelButtonText: '取消'
  }).then(({ value }) => {
    // 通知父组件更新数据（也可直接在子组件修改，根据业务选择）
    emit('editRow', { ...row, disposalDesc: value })
    ElMessage.success('编辑成功')
  })
}

const endPLM_File = ref([])

// 自定义按钮的点击逻辑（不会触发上传)
const handleNoNeedToUploadClick = async ( erfNo : any) =>{
     try {
        await ElMessageBox.confirm('确定要操作吗', '提示', {
            type: 'warning',
        })

        const apiRes = await updatePlmFileByErfNo({
              erfNo: erfNo,
              plmFile : '',
              plmStatus :'1'
          })

          if(apiRes.code === 200)       
          {
            ElMessage.success("操作成功")
            emit('refresh-table-data')
          }
          else   {
            ElMessage.error("操作失败")
    }
    } catch {
        // Cancel
    }
      
}

const handleCancalClick = async ( erfNo : any) =>{

       try {
        await ElMessageBox.confirm('确定取消免除上传操作吗', '提示', {
            type: 'warning',
        })

      const apiRes = await cancelPlmFileByErfNo({
        erfNo: erfNo,
        plmFile : '',
        plmStatus :''
    })

      if(apiRes.code === 200)       
      {
        ElMessage.success("操作成功")
        emit('refresh-table-data')
      }
      else   {
        ElMessage.error("操作失败")
      }
    
    } catch {
        // Cancel
    }

}

/** 上传成功 */
const handleUploadSuccess = async (res:any, file:any, fileList:any, row:any) => {
  console.log(fileList ,row.erfNo,"查看当前fileList")
  // const flieName =fileList[0].name
  // const response =fileList[0].response
   
  endPLM_File.value = [] //每次进来置空 ，因为这个fileList每次都有多个（包含前面的所有）
  /***多个文件逻辑处理 */
  fileList.forEach((item:any) => {
    const flieName =item.name
    const response =item.response

    const filePath = response.result[0].filePath
     const itemFile = 
      {
      fileName : flieName,
      filePath :filePath
    }
  
    endPLM_File.value.push(itemFile)
  //这里又要有多个的逻辑

    // console.log(JSON.stringify(endPLM_File.value), "Test_filePath")
  });

  // if(response.code === 200){ //文件上传接口是否成功
    const apiRes =await updatePlmFileByErfNo({
      erfNo: row.erfNo,
      plmFile :JSON.stringify(endPLM_File.value)
    })

    console.log(apiRes,"是否上传成功")
    if(apiRes.code === 200) {
      ElMessage.success("上传成功")
    }else{
            ElMessage.success("上传失败")
    }
  // }

}

/** 删除文件 */
const handleFileRemove = (fileList:any, rowIndex:any) => {
  // const newData = [...props.modelValue];
  // newData[rowIndex].fileList = fileList;

  // // 同步删除 files 中的数据
  // newData[rowIndex].files = fileList
  //   .map(f => (f.response ? f.response[0] : null))
  //   .filter(f => !!f);

  // emit("update:modelValue", newData);
}


// 核心方法：根据行数据生成自定义类名
const getRowClassName = ({row }) => {
  // row.isRedHideNeedButton = false    Maximum recursive updates exceed .(这里汇报这个错：响应式数据的死循环更新)
  //优先级最高  【Highest priority .】 如果是 创建时间2.10日之前的显示绿色

  // console.log(1111111)
   const flag = isTimeBeforeSpecifiedate(row.createdate , 2026 ,2,10)
   if(flag) return     'green-row'


      //  console.log(row,"没进入？")
  // console.log(row.createdate,"创建时间")  // 2025-11-18 22:17:21
  if (row.plmStatus == "2" ) {
    // console.log(row,"罗工要求新加")
    return 'green-row'
  }

  // if(row.projectId =='projectId'){ //JFET产品开发
 
  //   // row.plmStatus = ""
  // }

  if (row.plmStatus == "3" ) {
    // console.log(row,"XXX")
    if(row.plmFile != null && row.plmFile != undefined)  return    'yellow-row'


    // console.log("1红色状态的不现实")
    row.isRedHideNeedButton = true
    return 'red-row'  // 大多数情况是红色
  }
  else{
     if (row.plmFile === null) {
    
      if(row.plmStatus =="1") return  'green-row'

      if(row.plmStatus !="1" && row.plmStatus !="3")

      //  console.log("2红色状态的不现实")
        row.isRedHideNeedButton = true
      return 'red-row'
     }
     else
     {

      if(row.plmFile !=""){ //补足逻辑：2026年3月17日16:10:42 ，优先级高 A  （文件不为空是绿色的）
        return  'green-row'
      }

      if(row.plmStatus !="1") {
                  row.isRedHideNeedButton = true
       
 
        return  'red-row'
      }
   
  
    }
  }
 
}


// 定义工具函数：判断时间字符串是否在指定日期之前。
const isTimeBeforeSpecifiedate = ( 
  timeStr : string,
  targetYear : number,
  targetMonth : number,
  targetDay :number,// 注意 这里传的是真是月份
):boolean =>{
    // 1.解析待判断的时间
  const targetTime = new Date(timeStr)
  if(isNaN(targetTime.getTime())){
    console.error("时间字符串格式错误，无法解析",timeStr)
    return false
  }

  const specifiedDate = new Date(targetYear , targetMonth - 1,targetDay)

  specifiedDate.setHours(0,0,0)

  // 3.比较时间戳(毫秒数)
  return targetTime.getTime() < specifiedDate.getTime()
}
</script>


<style>
/* 基础行色：覆盖默认样式 */
.el-table .el-table__row.green-row {
  background-color: #d4edda !important;
  color: #155724 !important;
}
.el-table .el-table__row.yellow-row {
  background-color: rgba(255, 255, 0, 0.507) !important;
  color: #856404 !important;
}
.el-table .el-table__row.red-row {
  background-color: #f8d7da !important;
  color: #721c24 !important;
}




.el-table .el-table__row.green-row.el-table__row--striped {
  background-color: #c3e6cb !important;
}
.el-table .el-table__row.yellow-row.el-table__row--striped {
  background-color: #ffeeba !important;
}
.el-table .el-table__row.red-row.el-table__row--striped {
  background-color: #f1c1c7 !important;
}

/* 核心：禁用鼠标悬浮变色 */
.el-table .el-table__row:hover > td {
  background-color: inherit !important; /* 继承原有行色，不改变 */
  color: inherit !important;
}
/* 兼容斑马纹行的hover */
.el-table .el-table__row--striped:hover > td {
  background-color: inherit !important;
}
</style>

<style scoped>
/* 弹窗样式适配 
:deep(.el-dialog) {
  .el-dialog__header {
    border-bottom: 1px solid #ebeef5;
    padding-bottom: 8px;
  }
  .el-dialog__title {
    font-size: 15px;
    color: #303133;
    font-weight: 600;
  }
  .el-table {
    --el-table-row-hover-bg-color: #f8f9fa;
    --el-table-header-text-color: #303133;
    --el-table-text-color: #606266;
    font-size: 12px;

   & .el-table__row{
     &.green-row {
      background-color: #d4edda !important;
    }
    &.yellow-row {
      background-color: #fff3cd !important;
    }
    &.red-row {
      background-color: #db0c1d !important;
    }

  
    &.green-row:nth-child(2n) {
      background-color: #c3e6cb !important;
    }
    &.yellow-row:nth-child(2n) {
      background-color: #ffeeba !important;
    }
    &.red-row:nth-child(2n) {
      background-color: #f1c1c7 !important;
    }
   }
  }
}*/
</style>