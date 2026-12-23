<template>

  <div >

    <el-button @click="setCurrent()" type="primary" :icon="Search">
  获取 {{   formatDate(props.createTime) }} 数据
    </el-button>

  </div>
  <el-table 
  :data="tableData" 
  border 
  style="width: 100%"
  :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
  >
     <!-- 批号列：加载状态 + 防重复点击 -->
          <!-- @click.stop="handleLotClick(scope.row)">      -->
       <el-table-column prop="baseLotNo" width="200px"  label="批号" >
        <template #default="scope">
          <a 
          href="javascript:;" 
          :style="{
            cursor:dialogLoading ? 'not-allowed':'pointer',
            color:dialogLoading ? '#999' :'#409eff',
          pointerEvents:dialogLoading? 'none':'auto'}"
        
          @click="handleLotClick(scope.row)">
            <!--加载中图标-->
            <el-icon v-if="dialogLoading"><Loading /></el-icon>
          {{ scope.row.baseLotNo }}

          
          </a>
        </template>
       </el-table-column>       
          
    
       <el-table-column prop="batchUse" width="180px" label="批次用途" />
       <el-table-column prop="stayReason" width="180px" label="滞留原因" />
       <el-table-column prop="remark" width="180px" label="备注" />
       <el-table-column prop="moNo" width="150px"  label="工单号" />
       <el-table-column prop="chipMakingName" width="120px" label="流片负责人" />
       <el-table-column prop="statusText" label="状态" />
       <el-table-column prop="currentProcess" width="100px" label="当前工艺" />
       <el-table-column prop="currentNode"  width="120px" label="当前节点" />

       <el-table-column prop="lastestOperateTime" width="120px" label="最后操作时间" />
       <el-table-column prop="batchCreateTime" width="120px" label="批次建立时间" />
              <!-- <el-table-column prop="currentNode" label="最后操作时间" /> -->
       <!-- 今日过战数 今日过站总时长   ==》变为 过站数，过站总时长  api也变-->
       <el-table-column prop="countToday" label="过站数" />
       
       <el-table-column prop="totalMinutes" label="过站总时长" />

 
  </el-table>

    <!-- 弹窗：展示该批号下的作业站列表表格 -->
    <LotWorkstationDialog 
      v-model="dialogVisible"
      :lot-no="currentLotNo"  
      :workstation-list="lotWorkstationList"  
      @close="dialogVisible = false"
    />
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { Loading } from '@element-plus/icons-vue'; // 加载图标（Element UI Plus）
// 若用Element UI 2.x：import { Loading } from 'element-ui/lib/icons';
import {getMesBaseLotNoList,getMesJobByLotNo } from '/@/api/backend/taskManage/list'

import { ElMessage } from 'element-plus'
import LotWorkstationDialog from './LotWorkstationDialog.vue'
import { Search } from '@element-plus/icons-vue';
const baseURL = import.meta.env.VITE_BASE_API // api的base_url

const props = defineProps<{
  jsonData: string ,
  productNos :string,
  projectId :string,
  createTime:string,
}>()

const tableData = ref<any[]>([])

// // 弹窗&接口相关变量
// const dialogVisible = ref(false); // 弹窗显隐
// const currentLotNo = ref(''); // 当前点击的批号（用于弹窗标题）
// const lotWorkstationList = ref([]); // 接口返回的作业站列表
// const loadingLotNo = ref(''); // 当前加载中的批号（防重复点击）
// 核心状态（优化用户体验）
const dialogVisible = ref(false);    // 弹窗显隐
const currentLotNo = ref('');       // 当前点击的批号
const lotWorkstationList = ref([]); // 作业站列表
const loadingLotNo = ref('');       // 当前加载中的批号（防重复点击）
const dialogLoading = ref(false);   // 弹窗内加载状态
let abortController = null;        // 取消请求控制器（终止未完成的请求）

const formatDate =(dateStr :any) => dateStr ?dateStr.split(' ')[0] : ''   // 注意这里的分割字符串 空格
const setCurrent = async ()=>{  // row?:any
  // console.log(props.productNos ," 从prop 通信组件里面拿到参数 ！！！ ")
   if(props.productNos ===null || props.productNos ==="" || props.productNos ===undefined){
   ElMessage.error("该项目未设置MES产品名称,无法获取 ")
    return 
   }
    let params ={
        productNos : props.productNos ,
        projectId : props.projectId ,
            IsDetailDate : props.createTime ,
     }
  
    const strData= await getMesBaseLotNoList(params)
       console.log(params,strData.data ,"覆盖数据 ")
        tableData.value  = strData.data
    //  ElMessage.success("A 调用最新的批号 -- 今日过战数 --今日过站总时长 --替换现有表格数据 （不需要保存到工作汇报）")
    if(strData.code === 200)  ElMessage.success("获取实时MES数据成功")
   
}


// 点击批号：请求作业站列表接口 → 打开弹窗
const handleLotClick = async (row:any) => {
  // console.log(row.baseLotNo ,"列表批号也")
  if (!row.baseLotNo) {
    ElMessage.warning('批号不能为空');
    return;
  }

  try {

    // 1. 标记加载状态
    loadingLotNo.value = row.baseLotNo;
    currentLotNo.value = row.baseLotNo; // 记录当前批号（用于弹窗标题）


       // 1. 初始化状态：标记加载 + 记录当前批号
    // loadingLotNo.value = lotNo;
    // currentLotNo.value = lotNo;
    dialogLoading.value = true; // 弹窗加载状态置为true
    
    // 2. 取消上一次未完成的请求（避免多个请求同时返回）
    if (abortController) abortController.abort();
    abortController = new AbortController();


      const te_Response= await getMesJobByLotNo({
        LOTNO :row.baseLotNo,
          IsDetailDate : props.createTime ,
      })
    // 3. 校验接口返回
    if (te_Response.code !== 200) {
      ElMessage.error(`获取批号作业站详情失败`);
      return;
    }

    
    // 4. 赋值详情数据 + 打开弹窗
    lotWorkstationList.value = te_Response.data || [];

    dialogVisible.value = true; // 提前打开弹窗（关键：避免接口返回后才弹框）
    // dialogVisible.value = true;
    ElMessage.success("获取MES-批号-作业站数据成功")
     dialogLoading.value = false



    // 空数据友好提示
    if (lotWorkstationList.value.length === 0) {
      ElMessage.info(`批号【${row.lotNo}】暂无作业站数据`);
    }
  } catch (error) {
    console.error('获取作业站数据异常：', error);
    ElMessage.error('获取作业站数据失败，请重试');
    lotWorkstationList.value = [];

     dialogLoading.value = false
  } finally {
  

       // 6. 重置状态：无论成功/失败，取消加载标记
    loadingLotNo.value = '';
    dialogLoading.value = false; // 弹窗加载状态置为false
    abortController = null;
  }
};



// // 点击批号：请求接口 → 打开弹窗
// const handleLotClick_Test = async (row:any) => {
//   if (!row.baseLotNo) {
//     ElMessage.warning('批号不能为空');
//     return;
//   }

//   try {
//     // 1. 标记加载状态（禁用当前批号超链接+显示加载动画）
//     loadingLotNo.value = row.baseLotNo;

//     // // 2. 调用后端接口获取批号详情（替换为你的真实接口）
//     // const res = await axios.get(`/api/lot/detail`, {
//     //   params: { lotNo } // 传参：批号
//     // });

//     // let params ={
//     //     productNos : props.productNos ,
//     //     projectId : props.projectId ,
//     //         IsDetailDate : props.createTime ,
//     // }
  
//     const te_Response= await getMesJobByLotNo({LOTNO :row.baseLotNo})
//     // 3. 校验接口返回
//     if (te_Response.code !== 200) {
//       ElMessage.error(`获取批号作业站详情失败`);
//       return;
//     }

//     ElMessage.success("获取MES-批号-作业站数据成功")
//     // 4. 赋值详情数据 + 打开弹窗
//     lotWorkstationList.value = te_Response.data;
//     console.log(te_Response.data,"输出了嘛书局 ")
//     dialogVisible.value = true;
//   } catch (error) {
//     console.error('获取批号详情异常：', error);
//     ElMessage.error('获取批号详情失败，请重试');
//   } finally {
//     // 5. 无论成功/失败，取消加载状态
//     loadingLotNo.value = '';
//   }
// };

// 监听父组件传入的 JSON 字符串
watch(
  () => props.jsonData,
  (val) => {
  
    if (val) {
      try {

        // const testData =JSON.parse(val)[0].fileList
   
        tableData.value = JSON.parse(val)

        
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



.lot-link {
  color: #409EFF;
  text-decoration: none;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  gap: 4px;
}

.lot-link:hover {
  color: #66b1ff;
  text-decoration: underline;
}

/* 禁用状态样式 */
.lot-link.disabled {
  color: #999;
  cursor: not-allowed;
  text-decoration: none;
}
.disabled {
  color: #999;
  cursor: not-allowed !important;
  text-decoration: none;
}
</style>