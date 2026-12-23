<template>
  <el-table :data="modelValue" border style="width: 100%">

   <el-table-column label="部门" width="110">
      <template #default="scope">
      <el-input readonly v-model="scope.row.deptName" type="text" autocomplete="off" />
      </template>
    </el-table-column>
   <el-table-column label="人员" width="110">
      <template #default="scope">
      <el-input  readonly v-model="scope.row.userName" type="text" autocomplete="off" />
      </template>
    </el-table-column>

   <el-table-column label="工作内容" width="390">
      <template #default="scope">
      <el-input  v-model="scope.row.workContent" type="textarea"     
       @keydown="handleKeyDown"   placeholder="请输入工作内容" autocomplete="off" />
      </template>
    </el-table-column>

  
    <el-table-column label="工作时长" width="180">
      <template #default="scope">
      <!-- <el-input  v-model="scope.row.workHours"  type="number" autocomplete="off" /> -->

              <el-input-number
                    v-model="scope.row.workHours"
                    :min="0"
                    style="width: 130px"
                    />
      </template>
    </el-table-column>

    <el-table-column label="备注" width="200">
      <template #default="scope">
        <!-- <el-input
          v-model="scope.row.content"
          type="textarea"
          placeholder="请输入备注"
          :rows="3"
          resize="none"
        /> -->
         <el-input  v-model="scope.row.content" type="textarea"        placeholder="请输入备注" autocomplete="off" />
      </template>
    </el-table-column>

    <!-- 附件列 -->
    <el-table-column label="附件" width="200">
      <template #default="scope">
        <el-upload
          class="upload-demo"
          :headers="tokenHeader"
          :action="uploadUrl"
          multiple
          name="files"
          :limit="3"
          :auto-upload="true" 
          :file-list="scope.row.fileList"
          :on-success="(res, file, fileList) => handleUploadSuccess(res, file, fileList, scope.$index)"
          :on-remove="(file, fileList) => handleFileRemove(fileList, scope.$index)"
        >
          <el-button size="small" type="primary">上传附件</el-button>
        </el-upload>
      </template>
    </el-table-column>

    <!-- 操作列 -->
    <el-table-column label="操作" width="120" align="center">
      <template #default="scope">
        <el-button type="success" size="small" @click="addRow(scope.$index)">+</el-button>
        <el-button
          type="danger"
          size="small"
          @click="removeRow(scope.$index)"
          :disabled="modelValue.length === 1"
        >-</el-button>
      </template>
    </el-table-column>
  </el-table>
</template>

<script setup>
import { ref,onMounted ,computed ,nextTick} from "vue";
import { useAdminInfo } from '/@/stores/adminInfo'


const adminInfo = useAdminInfo()


const props = defineProps({
  modelValue: {  //当前表格 部门 ，人员，工作内容 ，工作时长，附件
    type: Array,
    default: () => [
      { 
        deptName: "", 
        userName: "",// "不能在props里面赋值，因为它是只读的", //adminInfo.username, 
        workContent: "", //工作内容
        workHours: 0, 
        content: "", // 备注 || 内容
        files: [], 
        fileList: [] 
      }
      //  , { 
      //   deptName: "", 
      //   userName: "",// "不能在props里面赋值，因为它是只读的", //adminInfo.username, 
      //   workContent: "", //工作内容
      //   workHours: 0, 
      //   content: "", // 备注 || 内容
      //   files: [], 
      //   fileList: [] 
      // } 
    ]
  },
  uploadUrl: {
    type: String,
    required: true
  },
  tokenHeader: {
    type: Object,
    default: () => ({})
  }
});

const emit = defineEmits(["update:modelValue"]); //这个老早就写了的

// const localModel = computed({
//   get:() => props.modelValue,
//   set:(val)  => emit('update:modelValue',val)
// })

onMounted(async()=>{

  // console.log(props,"CCC")
  // console.log(props.modelValue[0],"为什么 ")
  // props.modelValue[0].userName = adminInfo.username
  // console.log(  props.modelValue[0].userName   ,"怎么页面上的表 格 没有数  据那 2") 
  // props.modelValue[0].deptName = adminInfo.orgName
  // props.modelValue[0].workContent = "测试写死数据"

//  localModel.value[0] ={
//   ...localModel.value[0],
//   userName :adminInfo.username,
//   deptName :adminInfo.orgName,
//   workContent : "测试写死数据 " 
//  }

  await nextTick() // 等待父组件数据初始化完成
 

  // 
})


const handleKeyDown =(e) =>{
     const newList = [...props.modelValue]
     if(newList.length <=1){
      const first = newList[0] || {}

      //合并默认更新行
      newList[0] ={
        ...first,
        userName :adminInfo.username,
      deptName : adminInfo.orgName
      }
      // 通知父组件更新
      console.log(newList,"AAA")
      emit("update:modelValue", newList) 
     }

}
//  props.modelValue[0].deptName =computed<any>(() => `23232`)



/** 添加行 */
const addRow = (index) => {
  // console.log(index,"1dsf")
  const newData = [...props.modelValue];
  newData.splice(index + 1, 0, 
    { 
          deptName: adminInfo.orgName, 
          userName: adminInfo.username, 
          workContent: "", 
          workHours: 0, 
          content: "", 
          files: [], 
          fileList: [] 
    }
  );
  emit("update:modelValue", newData);
};

/** 删除行 */
const removeRow = (index) => {
  const newData = [...props.modelValue];
  newData.splice(index, 1);
  emit("update:modelValue", newData);
};

/** 上传成功 */
const handleUploadSuccess = (res, file, fileList, rowIndex) => {
  const newData = [...props.modelValue];

  // res 就是后端返回的数组
  // 每次上传一个文件，返回的数组长度是 1
  const uploadedFile = res[0];

  // 更新 el-upload 的 fileList，用于前端展示
  newData[rowIndex].fileList = fileList;

  // files 存储后端返回的文件信息
  newData[rowIndex].files = fileList
    .map(f => (f.response ? f.response[0] : null))
    .filter(f => !!f); // 过滤掉 null

  emit("update:modelValue", newData);
};

/** 删除文件 */
const handleFileRemove = (fileList, rowIndex) => {
  const newData = [...props.modelValue];
  newData[rowIndex].fileList = fileList;

  // 同步删除 files 中的数据
  newData[rowIndex].files = fileList
    .map(f => (f.response ? f.response[0] : null))
    .filter(f => !!f);

  emit("update:modelValue", newData);
};
</script>

<style scoped>
.upload-demo {
  display: flex;
  flex-direction: column;
}
</style>
