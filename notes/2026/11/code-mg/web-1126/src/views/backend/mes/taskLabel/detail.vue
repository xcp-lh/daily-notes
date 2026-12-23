<template>

    <div class="default-main ba-table-box">
   

      <div class="default-main ba-table-box">

        <!-- Table body -->
        <el-table
            stripe
            style="width: 100%; height: calc(100vh - 165px)"
        

            :data="tableData"
      
            :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
        >
        <!--1.序号列：单独声明 ，不参与循环，不需要prop !-->
        <el-table-column type="index" label="序号" width="60" />
            <el-table-column
                v-for="(item, index) in columns"
                :key="index"
                :prop="item.prop"
                :width="item.width"
                :label="item.label"
                :formatter="item.formatter"
                :sortable="item.sortable"
                :sort-method="item.sortMethod"
                :show-overflow-tooltip="item.showOverflowTooltip"
            >
              
                    <template #default="scope">
                        <!-- 项目名称点击 -->
                        <span
                        v-if="item.prop === 'lotno'"
                        class="click-text"
                        @click="openDrawer(scope.row)"
                        >
                        {{ scope.row[item.prop] }}
                        </span>
                        <!-- <span v-else-if=""></span> -->
                        <span v-else>
                        {{ item.formatter ? item.formatter(scope.row) : scope.row[item.prop] }} 
                        </span>
                    </template>
               
            </el-table-column>
        </el-table>

        <!-- 分页 -->
        <div class="pagination-container">
            <el-pagination
                v-model:current-page="currentPage"
                v-model:page-size="pageSize"
                :total="total"
                :page-sizes="[10, 20, 50, 100]"
                layout="total, sizes, prev, pager, next"
                @size-change="handleSizeChange"
                @current-change="handleCurrentChange"
            />
        </div>
   
        </div>
    </div>


      <!-- 标准抽屉：右侧弹出 → 右侧关闭 -->
  <el-drawer
    v-model="drawerVisible"
    title="作业明细"
    direction="rtl"     
    size="70%"
   
    append-to-body
    :close-on-click-modal="true"
    :close-on-press-escape="true"
    show-close
  >
    <!-- 子列表 -->
    <el-table     stripe 
    :data="drawerList"
     border 
      height="700px"
     style="width: 100%"
        :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
     >
      <el-table-column label="批号" prop="lotno" />
      <el-table-column label="作业站名称" prop="opname" />
      <el-table-column label="片数" prop="inputqty"  width="80"/>
      <el-table-column label="开始时间" prop="starttime" />
      <el-table-column label="结束时间" prop="endtime" />
      <el-table-column label="使用的设备" prop="equipmentno" />
    </el-table>

    <!-- 底部按钮（最友好） -->
    <template #footer>
      <div class="drawer-footer">
        <el-button type="primary" @click="drawerVisible = false">
          关闭
        </el-button>
      </div>
    </template>
  </el-drawer>

</template>





<script setup lang="ts">
import { ref ,onMounted } from 'vue'


import { Tickets, SetUp, Search, Edit, Delete } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'

import dayjs from 'dayjs'

import { decompositionProject, 
   getUserOpNameList,
    getUserOpDetailList,
    taskDetail } from '/@/api/backend/taskManage/list'





const props = defineProps({
    jobNo: {
        type: String,
        default: '',
    },
})



const taskDetailRef = ref(null)


const showTooltip = ref(false)
const detailData = ref([])





const tableData = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)




const columns = ref([
    // {
    //        type: 'index',
    //     label: '序号Z',
    
    // },
    {
        label: '批号',
        prop: 'lotno',
        width: '320px',
        showOverflowTooltip: true,
        sortable:true,
        sortMethod:(a,b) => a.lotno.localeCompare(b.name,"zh") // 自定义中文拼音排序
    },
    {
        label: '产品名称',
        prop: 'productname',
        width: '120px',
    },
    {
        label: '作业站名称',
        prop: 'opname',
    },
    {
        label: '工程',
        prop: 'bigshortname', 
        width: '160px',
                sortable:true,  //普通排序
        // sortMethod:(a,b) => a.lotno.localeCompare(b.bigshortname)
    },
    {
        label: '片数',
        prop: 'inputqty', 
        width: '160px',
    },
    {
        label: '流片负责人',
        prop: 'username', 
        width: '160px',
    },
    {
        label: '开批时间',
        prop: 'createdate',
        width: '160px',
        showOverflowTooltip: true,
        // formatter: (row: any) => {
        //     return row.endTime || '-'
        // },
    },

    {
        label: '目前状态',
        prop: 'status_desc',
    },
        {
        label: '已使用天数',
        prop: 'used_days',
    },
        {
        label: '剩余天数',
        prop: 'remaining_days',
    },

])

onMounted(() =>{
   

    // if(localStorage.getItem('isAdministrators') ==='false')   isShowDeleteButton.value  =false
    // else  isShowDeleteButton.value  =true

    console.log(props.jobNo,"CC111")
    init()

})



const drawerVisible = ref(false)
const drawerList = ref<any[]>([])

// 打开抽屉
const openDrawer = async(row: any) => {
  // 模拟数据
//   drawerList.value = [
//      { lotno: 'B20250615001', opname: '冲压作业站', quantity: 1200, startTime: '2025-06-15 08:30:00', endTime: '2025-06-15 10:20:00', equipment: '冲压机A-01' },
//     { lotno: 'B20250615002', opname: '焊接作业站', quantity: 950, startTime: '2025-06-15 10:30:00', endTime: '2025-06-15 12:10:00', equipment: '焊接机W-03' },
  
//     { lotno: 'B20250615001', opname: '冲压作业站', quantity: 1200, startTime: '2025-06-15 08:30:00', endTime: '2025-06-15 10:20:00', equipment: '冲压机A-01' },
//     { lotno: 'B20250615002', opname: '焊接作业站', quantity: 950, startTime: '2025-06-15 10:30:00', endTime: '2025-06-15 12:10:00', equipment: '焊接机W-03' },
//   ]

 
      const params = {
        lotNo :row.lotno,
        orgId: localStorage.getItem("loginOrgId")?.toString(),

    }

 
    const response = await getUserOpDetailList(params) 
 console.log(response.result.length,"open drawer ! ")
    drawerList.value =  response.result
  drawerVisible.value = true
}


const handleRefresh = async () => {
   
    tableData.value =[] //
        await init()

    ElMessage.success("刷新成功")
}

const init = async () => {
    const params = {
        projectId :props.jobNo,
         orgId: localStorage.getItem("loginOrgId")?.toString(),

    }

 
    const t = await getUserOpNameList(params) 
    if (t.result.length) {

        // const resSatistics = await getProjectSatistics({
        //         orgId:localStorage.getItem("loginOrgId")?.toString(),
        //         allDataFlag:"2",//研发项目
        //         owner:props.jobNo
        //   })  
       
          

        total.value = t.count
        tableData.value = t.result   


       
    }else{
        tableData.value = []
        total.value = 0
    }
}






const initialize = async (row: any) => {
   
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
 
}

const handleSearch = async () => {
    init()
}

const checkEllipsis = (event) => {
    const target = event.target
    showTooltip.value = target.scrollWidth > target.clientWidth
}

// 新增任务
const addTask = async (formData: any) => {
    const t = await decompositionProject(formData)

    console.log(t,"新增OK ?")
    if(t.code === 200){
        ElMessage.success("分解成功")
        // rowI
    }
}

const handleSizeChange = (val: number) => {
    pageSize.value = val
    init()
}

const handleCurrentChange = (val: number) => {
    currentPage.value = val
    init()
}

</script>

<style scoped lang="scss">
.ba-table-box {
    background-color: #fff;
    border-radius: 8px !important;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.08);
    overflow: hidden;
    padding: 16px;
}
.small-panel-box {
    margin-bottom: 16px;
}

.small-panel {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    border-radius: 12px;
    padding: 25px;
    margin-bottom: 8px;
    color: white;
    position: relative;
    overflow: hidden;
    transition: all 0.3s ease;

    &::before {
        content: '';
        position: absolute;
        top: 0;
        right: 0;
        width: 100px;
        height: 100px;
        background: rgba(255, 255, 255, 0.1);
        border-radius: 50%;
        transform: translate(30px, -30px);
    }

    &:hover {
        transform: translateY(-5px);
        box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
    }

    &.user-reg {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    }

    &.file {
        background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    }

    &.users {
        background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
    }

    &.addons {
        background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
    }

    .small-panel-title {
        color: rgba(255, 255, 255, 0.9);
        font-size: 16px;
        font-weight: 500;
        position: relative;
        z-index: 1;
    }

    .small-panel-content {
        display: flex;
        align-items: flex-end;
        margin-top: 20px;
        color: white;
        position: relative;
        z-index: 1;

        .content-left {
            display: flex;
            align-items: center;
            font-size: 28px;
            font-weight: bold;

            .icon {
                margin-right: 15px;
                opacity: 0.9;
            }
        }

        .content-right {
            font-size: 18px;
            margin-left: auto;
            background: rgba(255, 255, 255, 0.2);
            padding: 4px 12px;
            border-radius: 20px;
            font-weight: 500;
        }
    }
}

:deep(.is-ellipsis) {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    display: inline-block;
    width: 100%;
}
.display-center {
    display: flex;
    align-items: center;
}
.margin-r-4 {
    margin-right: 4px;
}
.table-header-operate {
    margin-left: 12px;
    margin-bottom: 10px;
}
.table-header {
    margin-bottom: 10px;
}
.table-header-operate-text {
    margin-left: 6px;
}
.ba-table-box {
    background-color: #fff;
    padding: 8px;
    border-radius: 4px !important;
    height: calc(100vh - 120px);
    overflow: hidden;
}
.pagination-container {
    margin-top: 8px;
    text-align: right;
    display: flex;
    justify-content: flex-end;
    :deep(.el-pagination) {
        margin-left: auto;
    }
}

.click-text {
  color: #409eff;
  cursor: pointer;
  text-decoration: underline;
}
.drawer-footer {
  text-align: center;
  margin-top: 20px;
}
</style>
