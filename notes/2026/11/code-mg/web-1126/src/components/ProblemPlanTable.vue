<template>
  <el-table :data="modelValue" border style="width: 100%">
    <!-- 内容列：textarea -->
    <el-table-column label="内容" width="300">
      <template #default="scope">
        <el-input
          v-model="scope.row.content"
          type="textarea"
          placeholder="请输入内容"
          :rows="3"
          resize="none"
        />
      </template>
    </el-table-column>

    <!-- 附件列 -->
    <el-table-column label="附件" width="300">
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
import { ref } from "vue";

const props = defineProps({
  modelValue: {
    type: Array,
    default: () => [
      { content: "", files: [], fileList: [] } // files 存URL, fileList 存el-upload展示用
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

const emit = defineEmits(["update:modelValue"]);

/** 添加行 */
const addRow = (index) => {
  const newData = [...props.modelValue];
  newData.splice(index + 1, 0, { content: "", files: [], fileList: [] });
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
