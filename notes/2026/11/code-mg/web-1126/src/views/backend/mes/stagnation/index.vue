<template>
  <div class="grid-container">

  <div class="table-header">
      
            <el-input v-model="managerKeyWord" placeholder="批次负责人查询..." style="width: 200px; margin-left: 10px;" />
             <el-input v-model="lotNoKeyWord" placeholder="批号查询..." style="width: 200px; margin-left: 10px;" />
            <el-button type="primary"  @click="handleSearch">
                <el-icon><Search /></el-icon>查询
            </el-button>
        </div>
    <vxe-grid v-bind="gridOptions"  v-on="gridEvents">
      <template #edit_name="{ row }">
        <input 
        class="grid-edit-input"
        v-model="row.waitStay_Reason" 
        :disabled="loading"
        placeholder="请输入停滞原因"
        @blur="handleSaveName(row)"
        @keyup.enter="handleSaveName(row)"
        style="width: 100%"
        >
      </template>
  <template #edit2_name="{ row }">
        <!-- <input 
        class="grid-edit-input"
        v-model="row.waitStay_Time" 
        :disabled="loading"
        placeholder="请输入等待预计流动时间"
        @blur="handleSaveName(row)"
        @keyup.enter="handleSaveName(row)"
        style="width: 100%"
                placeholder="请输入等待预计流动时间"
                value-format="YYYY-MM-DD HH:mm:ss"
        > -->

           <el-date-picker
           class="grid-edit-input"
            v-model="row.waitStay_Time" 
            type="date"
            format="YYYY-MM-DD"
            value-format="YYYY-MM-DD"
       :disabled="loading"

        @blur="handleSaveName(row)"
        @keyup.enter="handleSaveName(row)"
        style="width: 100%"
             />
      </template>

    </vxe-grid>

    <!--暂时没用 。。。 2026年3月24日11:42:10 -->
  <!-- 3. Backtop 组件：target 指向上面的 .grid-container -->
    <!-- visibility-height="50" 表示滚动 50px 就显示按钮 -->
    <el-backtop 
      target=".grid-container" 
      :right="40" 
      :bottom="40" 
      :visibility-height="50"
      style="z-index: 99"
    >
      <div style="background-color: #f2f5f6; box-shadow: 0 0 6px rgba(0,0,0,0.1); text-align: center; line-height: 40px; color: #1989fa; border-radius: 50%; width: 40px; height: 40px;">
        UP
      </div>
    </el-backtop>
  </div>
</template>

<script lang="ts" setup>
import type { VxeGridListeners, VxeGridProps } from 'vxe-table'
import { getWaitStayList ,updateWaitByLotNo} from '/@/api/backend/auth/group'
import { ref, onMounted ,reactive} from 'vue'
import { debounce } from 'xe-utils'
import { el, fa } from 'element-plus/es/locale/index.mjs'
import { ElMessage } from 'element-plus'
interface RowVO {
 batchManager: string
  lotNo: string
  curqty: string
  opNo: string
  stagnationDays: number
  stagnationHours: number
  stagnation_Time: string
  waitStay_Reason: string
  waitStay_Time: string
}

const managerKeyWord = ref<string>('')
const lotNoKeyWord = ref<string>('')

const gridOptions = reactive<VxeGridProps<RowVO>>({
  border: true,
  showOverflow: true,
  editConfig: {
    trigger: 'click',
    mode: 'row'
  },
  height:"800", //加了这个up这按钮 就没用了
  sortConfig:{
     multiple:true,
     chronological:true //
  },
  columns: [
    { type: 'seq', width: 70 },
      { field: 'waitStay_Reason', title: '停滞原因', minWidth: 300, editRender: { }, slots: { edit: 'edit_name' } }, //edit_name 这个名词与template中对应
      { field: 'waitStay_Time', title: '等待预计流动时间', minWidth: 300, editRender: { }, slots: { edit: 'edit2_name' } }, 
        { field: 'lotNo', title: '批号', minWidth: 180 },
       { field: 'opNo', title: '作业站编号', minWidth: 180 },
       { field: 'curqty', title: '片数', minWidth: 70},
       { field: 'batchManager', title: '批次负责人', minWidth: 100,sortable:true},
      { field: 'stagnationDays', title: '持续时间（天）', minWidth: 120,sortable:true},
      { field: 'stagnationHours', title: '持续时间（小时）', minWidth: 120},
      { field: 'stagnation_Time', title: '持续时间', minWidth: 180},
    // { field: 'num', title: '数字', width: 180, editRender: { }, slots: {  } },
    // { field: 'date', title: '日期', width: 180, editRender: { }, slots: {  } }
  ],
  data: [
    // { id: 10001, name: 'Test1', role: 'Develop', sex: 'Man', num: '', integer: '', float: '', date: '', time: '', year: '', quarter: '', month: '', week: '', datetime: '', address: 'test abc' },
    // { id: 10002, name: 'Test2', role: 'Test', sex: 'Women', num: '22', integer: '23', float: '22.35', date: '', time: '', year: '', quarter: '', month: '', week: '', datetime: '', address: 'Guangzhou' },
    // { id: 10003, name: 'Test3', role: 'PM', sex: 'Man', num: '32', integer: '', float: '', date: '2024-06-06', time: '10:30:45', year: '2024', quarter: '2024-01-01', month: '2024-06', week: '2024-06-03', datetime: '2024-06-06 10:30:45', address: 'Shanghai' }
  ]
})

const isLoading = ref(false)

const handleSearch = async() =>{

  
  await filterTableData()
}


const gridEvents :VxeGridListeners<RowVO> ={
  sortChange({sortList}){
    console.info(sortList.map((item) => `${item.field},${item.order}`).join(':'))
  }
}

const filterTableData = async()=>{
  // if(!managerKeyWord.value.trim()){

  //   // 无关键词回复原始数据
  //   // gridOptions.data = [...org]
  //   return 
  // }

    isLoading.value = true
    const res = await getWaitStayList(
      { 
        pageNum: 1, 
        pageSize: 100 ,
        lotNoKeyWord: lotNoKeyWord.value.trim(),
        batchManagerStr : managerKeyWord.value.trim()
      } )
    console.log( res.result.data ,"str")

    gridOptions.data = res.result.data
    isLoading.value = false
        ElMessage.success("加载成功")
}
const loading = ref<boolean>(false) //请求加载状态 ，防止重复提交

const debounceSaveName = debounce(async(row:RowVO) =>{

  //控制校验

  if(!row.waitStay_Reason.trim()){
    // ElMessage.warning("停滞原因不能为空")
    // return 
    
  }

  try{
    loading.value = true
    ElMessage.success("操作成功")
   

     const params = {
      LOTNO : row.lotNo ,
      WAITSTAY_REASON:row.waitStay_Reason,
      WAITSTAY_TIME:row.waitStay_Time
      }
    const response = await updateWaitByLotNo(params) 
    console.log(response,"是否编辑成功")
     loading.value = false
  }
  catch(error){

  }
  finally{
       loading.value = false
  }
},300)

//  ============ 触发保存的函数
const handleSaveName = (row:RowVO) =>{
 debounceSaveName(row)
}

// 初始化列表（如需分页，仅需拼接page参数）
onMounted(async () => {

    await handleSearch()
})
</script>


<style scoped>

.grid-container {
  width: 100%;
  padding: 10px;
  /* 关键点：设置容器高度为屏幕高度减去顶部间距（假设顶部占了60px） */
  height: calc(100vh - 20px); 
  overflow-y: auto; /* 允许内部滚动 */
  box-sizing: border-box;
  background-color: #fff; /* 防止看到下面的灰色底色 */
}

.table-header {
  margin-bottom: 10px;
}

:deep(.grid-edit-input){
  width: 100%;
  padding: 6px 12px;
  border:1px solid #dcdfe6;
  border-radius: 6px;
  font-size: 14px;
  line-height: 22px;
  box-sizing: border-box;
  outline: none;
  transition: all 0.2s ease;
}

:deep(.grid-edit-input:hover){
  border-color: #c0c4cc;
}

:deep(.grid-edit-input:focus){
  border-color: #409eff;
  box-shadow: 0 0 0 2px rgba(64, 158, 255, 0.2);
}

:deep(.grid-edit-input:disabled){
  background-color: #f5f7fa;
  border-color: #e4e7ed;
  cursor: not-allowed;
  color: #909399;
}


</style>