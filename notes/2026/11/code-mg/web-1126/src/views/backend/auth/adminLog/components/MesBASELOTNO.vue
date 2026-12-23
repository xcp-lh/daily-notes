<template>
  <el-table 
  :data="modelValue" border 
  style="width: 100%"
  :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
  >

   <el-table-column label="批号" width="260px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.baseLotNo" type="text" autocomplete="off" />
      </template>
    </el-table-column>

    <el-table-column label="批次用途" width="200px">
      <template #default="scope">
      <el-input  v-model="scope.row.batchUse" type="text" autocomplete="off" clearable="false"   @input="handleCellUpdate(scope.row)"/>
      </template>
    </el-table-column>

    <el-table-column label="滞留原因" width="200px">
      <template #default="scope">
      <el-input   v-model="scope.row.stayReason" type="text" autocomplete="off"   @input="handleCellUpdate(scope.row)"/>
      </template>
    </el-table-column>
   <el-table-column label="备注" width="200px">
      <template #default="scope">
      <el-input  v-model="scope.row.remark" type="text" autocomplete="off"   @input="handleCellUpdate(scope.row)"/>
      </template>
    </el-table-column>

    <el-table-column label="工单号" width="200px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.moNo" type="text" autocomplete="off" />
      </template>
    </el-table-column>

      <el-table-column label="流片负责人" width="120px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.chipMakingName" type="text" autocomplete="off" />
      </template>
    </el-table-column>

      <el-table-column label="状态" width="130px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.statusText" type="text" autocomplete="off" />
      </template>
    </el-table-column>


     <el-table-column label="当前工艺" width="100px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.currentProcess" type="text" autocomplete="off" />
      </template>
    </el-table-column>

     <el-table-column label="当前节点" width="200px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.currentNode" type="text" autocomplete="off" />
      </template>
    </el-table-column>

    <el-table-column label="最后操作时间" width="200px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.lastestOperateTime" type="text" autocomplete="off" />
      </template>
    </el-table-column>

    <el-table-column label="批次建立时间" width="200px">
      <template #default="scope">
      <el-input readonly v-model="scope.row.batchCreateTime" type="text" autocomplete="off" />
      </template>
    </el-table-column>

 

   <el-table-column label="过站数" width="100px">
      <template #default="scope">
      <el-input  readonly v-model="scope.row.countToday" type="text" autocomplete="off" />
      </template>
    </el-table-column>

    <el-table-column label="过站总时长" width="130px">
      <template #default="scope">
      <el-input  readonly v-model="scope.row.totalMinutes" type="text" autocomplete="off" />
      </template>
    </el-table-column>


 


  </el-table>
</template>

<script setup>
import { ref,onMounted ,defineEmits} from "vue";
import { useAdminInfo } from '/@/stores/adminInfo'

const adminInfo = useAdminInfo()

const props = defineProps({
  modelValue: {
    type: Array,
    default: () => [ // 默认空数组，避免 undefined 
      // {    //2025年11月27日18:18:09  注释先试试
      //   TOTALMINUTES: 0, 
      //   BASELOTNO: "", 
      //   COUNTTODAY: 0, // 今日过站数
      // } 
    ]
  }
});

//new 
// 向父组件回传更新后的表格数据 (v-model 双向绑定)
const emit = defineEmits(['update:modelValue'])

const handleCellUpdate = (row) =>{
  // 这里不需要修改数据, v-mode 已绑定 scope.row, 只需通知父组件数据更新
  // 传递的是 props.modelValue的副本 ，避免直接修改props
  console.log("这里进入了是吧")
  emit('update:modelValue' ,[...props.modelValue])
}
// onMounted(()=>{

// })




</script>

<style scoped>
.upload-demo {
  display: flex;
  flex-direction: column;
}
</style>
