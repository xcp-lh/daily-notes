<template>
    <div class="calendarTodo">
        <div class="header-title">甘特图-工作待办</div>
        <!-- 日历 -->
         <el-calendar v-model="currentNewDate">
      <template #date-cell="{ data }">
        <!-- 核心改造：水平左右分区（左50%状态，右50%操作） -->
        <div class="day-container">
          <!-- 左侧：原有√/X状态展示（占50%宽度） -->
           <!-- <h1>{{ data.day }}A</h1> -->
          <div class="cell-left"
            @click.stop="openTodoDialog(data.day)"
          >
            <div class="day-header">  
              <span> {{ data.day.split('-').slice(1).join('-') }}</span>  
            </div>
            <div class="day-content">
              <template v-for="item in filterTodoByData(data.day)" :key="item.id"> 
                <div class="todo-item" v-if="item.teStatus === 1" >
                  <div
                    :class="[
                      'todo-status',
                      item.progress >= 0 ? 'completed' : item.progress === 0 ? 'not-started' : 'in-progress',
                    ]"
                  ></div>
                  <div class="todo-info">
                    <div class="todo-title" style="color: green;font-weight: bold;" > {{ getDayMark(item) }}</div>
                  </div>
                </div>
                <div v-else class="todo-item-fail">
                  <div style="color: red;" > X </div>
                   <!-- <el-icon  style="color: red;" >
                    <Check />
                   </el-icon> -->
                </div>
              </template>
              <!-- 空数据兜底 -->
              <div v-if="filterTodoByData(data.day).length === 0" class="empty-todo">
                <!-- 暂无待办 -->
              </div>
            </div>
          </div>

          <!-- 右侧：操作Icon（触发弹窗，占50%宽度） v-if="filterNewTodoByData(data.day).length > 0" -->
          <div 
            class="cell-right" 
        
            >
            <el-icon 
              class="operate-icon" 
              @click.stop=" isRightCkickable(data.day) && openTodoRightDialog(data.day) "
              
            >
             
                 <!-- <span>C</span> -->
                <Cpu style="color: red;" v-if="isRightCkickable(data.day)" />
     
             <!--  <Edit /> 可替换为你需要的Icon（如View/Detail） -->
            </el-icon>
      
          </div>
        </div>
      </template>
    </el-calendar>
       
           

        <!--附件在线预览组件 -->
        <viewAnyFile :fileUrl="fileUrl" ref="viewAnyFileRef" />
        <!-- 待办任务管理---任务详情-->
        <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" />
        <!--工作汇报详情  多条数据版-->
        <!-- <workReportForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" /> -->
         <TaskReportDialog ref="reportDialog"   v-model:visible="dialogVisible"/>

        <!-- <ProductionExceptionDialog ref="productionExceptionDialog"   v-model:visible="dialogHoldVisible"/> -->

            <!-- 引入抽离的弹窗组件 -->
            <ProductionExceptionDialog
                v-model="tableDialogVisible"
                :table-data="tableData"
                :table-loading="tableLoading"
                @editRow="handleEditRow"
            />
    </div>
</template>


<script setup>
import { ref, watch ,reactive} from 'vue'
import { getProjectDailyProgress ,getProjectDailyDetail,getHoldDescriptionList } from '/@/api/backend/taskManage/list'
import dialogTimelIne from '/@/components/dialogTimelIne/index0928.vue'
// import dialogTimelIne from '/@/components/dialogTimelIne/index.vue'
import TaskReportDialog  from '/@/components/dialogTimelIne/index.vue'
import ProductionExceptionDialog  from '/@/components/dialogTimelIne/ProductionExceptionDialog.vue'
import viewAnyFile from '/@/components/viewAnyFile/index.vue'
import { ElMessage } from 'element-plus'
import {Cpu,Check} from '@element-plus/icons-vue'

const props = defineProps({
    projectId: {
        type: String,
        default: '',
    },
})

watch(
    () => props.projectId,
    (newVal) => {
       
        queryParms.projectId = newVal;
        //  console.log( queryParms.projectId, " 项目ID")
        initData(newVal)
    }
)

const formData = ref({})  
const dialogVisible  = ref(false) //是否打开日期 版本工作汇报详情
const fileUrl = ref('')
const viewAnyFileRef = ref(null)

const currentNewDate = ref(new Date()) //当前日期
const currentDate = ref('')  //old
const todoTableData = ref([]) //全部数据的待办任务表格数据
const detailData = ref([]) //new
// const todoNewTableData = ref([]) // 



const dialogTimelIneRef = ref(null) //new

const currentPage = ref(1)
// const pageSize = ref(100) //
// const total = ref(0)
const searchQuery = ref('')

const queryParms = reactive({
    month:"",
    newMonth : 0,
    year : 2025,
    projectId:""
})

const reportDialog = ref()    

// ---------------------- 弹窗相关逻辑（简化）  2025年12月10日15:39:39----------------------
const tableDialogVisible = ref(false)
const tableData = ref([])
const tableLoading = ref(false)

function viewReports(data) {

    reportDialog.value.openDialog(data)
}

// 判断右侧是否可以点击 1可
const isRightCkickable = (day) =>{
    const currentTodo = filterNewTodoByData(day)
    if(currentTodo.length === 0) return false
    const mesStatus = currentTodo[0].mesStatus
    // console.log(mesStatus ,"状态？")
    return mesStatus // 1表示有数据 ,true
}

// 打开日期单元的任务详情
const openTodoDialog = (date) => {

    // ElMessage.success('打开新的任务详情页C')
    currentDate.value = date
   
    dialogVisible.value =  true//旧的 先不打开  ,, 2025年9月28日15:21:05 还原
        currentPage.value = 1
    queryParms.month = date;
      const dyData = initDataTest(date)

}


const openTodoRightDialog = async (date) => {

    //  console.log(date,"A") //2025-12-10

    try {
        tableLoading.value = true
        // 调用API获取数据（替换为你的真实接口）
        var res =  await getHoldDescriptionList(
            {
                ProjectId : queryParms.projectId,
                StartTime: date,
                EndTime: date+" 23:59:59",
            })  //GetHoldDescriptionList

        // console.log(res.data,"AAA")
        if(res.code != 200) {
            ElMessage.error("获取MES数据失败")
            return 
        }

        ElMessage.success("获取MES生产异常数据成功")
        tableData.value = res.data || []
        tableDialogVisible.value = true
    } catch (err) {
        ElMessage.error('获取生产异常数据失败')
        console.error(err)
    } finally {
        tableLoading.value = false
    }

  
}

// const initDetail = async (row) => { //进入汇报记录页面
      
//     dialogTimelIneRef.value.showDialog()
//     const params = {
//         page: currentPage.value,
//         limit: pageSize.value,
//         TaskId:   row.taskId,
//         //  TaskId:   '4e1b9edd-5ff8-4007-8102-3bc90361d695', //这里可以 就是row.id不知道对不对
//         ProjectId: row.projectId,
//     }
//     // console.log(row.id,"taskId")
//     const t = await getTaskSubmitLo(params)
//     detailData.value = t.data
// }

watch(currentNewDate ,(newVal,oldVal) =>{
    // console.log("日历面板切换啦")
    // console.log("CCC新日期",newVal)
    const range = getMonthRange(newVal)

    console.log("当前月范围" ,range.start ,'至' ,range.end)
  
    initData(props.projectId)
   
   
})

function getMonthRange(date){
    const year = date.getFullYear()
    // console.log(year,"年")

    const month = date.getMonth() + 1
        queryParms.year = year;
     queryParms.newMonth = month;
    console.log(month,"月")
    const start = new Date(year , month, 1) // 月初

    const end = new Date(year, month+1 , 0) // 月末

    return {
        start : start.toISOString().split('T')[0],
        end: end.toISOString().split('T')[0]
    }
}

const initData = async (ProjectId) => {
    const params = {
        ProjectId: ProjectId,
        StartTime: '',
        EndTime: '',
        page: 1,
        limit: 199,
        year : queryParms.year,
        newMonth : queryParms.newMonth , // NEW 2025年9月25日14:09:18 
        key: '',
    }
    const t = await getProjectDailyProgress(params)
    if (t.data.length) {

        todoTableData.value = t.data

        //  t.data.forEach(element => {
        //    console.log(element.mesStatus,"生产异常描述") 
        // });
    }
}





const initDataTest =  (date) => { //点击具体日期只查当天的
    const params = {
        ProjectId: queryParms.projectId,
        StartTime: date,
        EndTime: date+" 23:59:59",
        page: currentPage.value,
        departmentType :1,
        limit: 199,//pageSize.value,
        key: searchQuery.value,
    }
    // queryParms.projectId =  props.projectId;
     queryParms.month =  params.StartTime;
     let returnData = []
    // console.log(params,"请求详细信息参数")
    // 现有的逻辑是 随着日历组件渲染出来 ，就把接口查询的所有数据绑定上。未来可能要根据具体日期查询具体的待办事项管理
     getProjectDailyDetail(params).then(res =>{

        console.log("接口返回结果:" ,res.data)
        // returnData = res.data
          viewReports(res.data)
     }).catch(err =>{

        console.log("获取数据失败" ,err)
     })
    
    return returnData
}


// 返回日期标记：
const getDayMark = (item) =>{
    if(item.teStatus ===1){
    // console.log(item,"多少个√") // 30条数据30个
    return '√'
    }

     return '   '

}

// 根据当前日历格子的日期，筛选当天任务
const filterTodoByData = (day) =>{
    // console.log(day ,"HH")
    const testData = todoTableData.value.filter(item =>item.workDate === day)

    return testData
}

const filterNewTodoByData = (day) =>{
    const testData = todoTableData.value.filter(item =>item.workDate === day)
    return testData
}

const isHaveItem = (item, date) => {
    // if (item.createTime.includes(date)) {

    //     // date表示当前日期单元格的日期 09-24 
    //     // 那这后端不太好做呀 ，因为需要拿到每年的月份 日期，比方说9月有天 10月有31天 
    //     console.log(item.createTime ,date ,"看看哦")
    //     item.teStatus = 1
    //     return true
    // }

    if (item.workDate.includes(date)) {
        // console.log(item.workDate ,date ,"BBB")
        // item.teStatus = 1
        return true
    }

   
    return false
}


</script>



<style lang="scss" scoped>
.calendarTodo {
  .header-title {
    font-size: 16px;
    font-weight: bold;
    color: #303133;
    margin: 0 10px;
    padding-left: 10px;
    padding-top: 8px;
    position: relative;
    border-bottom: 1px solid #ebeef5;
    padding-bottom: 8px;

    &:before {
      content: '';
      position: absolute;
      left: 0;
      top: 50%;
      transform: translateY(-50%);
      width: 4px;
      height: 16px;
      background-color: #409eff;
    }
  }
}

// 核心修改：day-container改为水平布局，拆分左右分区
.day-container {
  height: 100%;
  padding: 4px;
  display: flex; // 新增：水平布局
  flex-direction: row; // 新增：左右排列
  gap: 2px; // 新增：左右分区间距（可选）

  // 左侧分区：独占50%宽度
  .cell-left {
    flex: 1; // 等分宽度
    height: 100%;
    padding: 0 2px;
    border-right: 1px solid #eee; // 分割线（可选）
    cursor: pointer;
    transition: all 0.3s; // 新增：hover过渡

    // 左侧hover仅生效自身
    &:hover {
      background: #6ec2bb; // 和todo-item原有背景一致
      border-radius: 4px; // 可选：圆角
    }

    .day-header {
      text-align: center;
      font-size: 14px;
      margin-bottom: 4px;
    }
  }

  // 右侧分区：独占50%宽度
  .cell-right {
    flex: 1; // 等分宽度
    height: 100%;
    padding: 0 2px;
    display: flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
    transition: all 0.3s; // 新增：hover过渡

    // 右侧hover仅生效自身
    &:hover {
      background:  #6fabeb; // 和左侧hover样式一致
      border-radius: 4px; // 可选：圆角
    }

    .right-placeholder {
      color: #666;
      font-size: 12px;
    }
  }

  // 原有day-content样式完全保留
  .day-content {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-between;
    overflow-y: auto;
    height: 54px;

    .todo-item {
      height: 24px;
      width: 49%;
      display: flex;
      align-items: center;
      padding: 4px;
      margin-bottom: 4px;
      border-radius: 4px;
      background: #f8f9fa;
      transition: all 0.3s;

      .more-text {
        font-size: 11px;
        margin-left: 4px;
        color: #303133;
        font-weight: 700;
      }

      &:hover {
        background: #f0f2f5;
      }

      .todo-status {
        width: 8px;
        height: 8px;
        border-radius: 50%;
        margin-right: 8px;

        &.completed {
          background: #71ea35;
        }

        &.in-progress {
          background: #f3ef03;
        }

        &.not-started {
          background: #d4d4d4;
        }
      }

      .todo-info {
        width: 30px;
        flex: 1;

        .todo-title {
          font-size: 12px;
          color: #303133;
          margin-bottom: 2px;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }

        .todo-time {
          font-size: 11px;
          color: #909399;
        }
      }
    }

    .done-item {
      background: #f0f0f0;
      color: #999;
      cursor: not-allowed; // 鼠标不可点击
      pointer-events: none; // 禁止所有交互 包括点击
    }

    &::-webkit-scrollbar {
      width: 4px;
    }

    &::-webkit-scrollbar-thumb {
      background: #dcdfe6;
      border-radius: 2px;
    }
  }

  // 空数据提示（保留）
  .empty-todo {
    color: #999;
    font-size: 12px;
    text-align: center;
  }
}

// 禁用日期样式：分区不可点击，无hover效果
:deep(.el-calendar-table td.is-disabled) {
  .cell-left,
  .cell-right {
    cursor: not-allowed;
    color: #ccc;
    background: transparent !important; // 禁用hover背景
    pointer-events: none; // 禁用点击
  }
}


.operate-icon {
  font-size: 22px;
  color: #409EFF;
  cursor: pointer;
  transition: all 0.2s;
}

</style>