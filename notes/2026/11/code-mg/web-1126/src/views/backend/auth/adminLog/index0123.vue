<template>
  <div>
    <p>
     
       <vxe-button @click="refreshTree">刷新</vxe-button>
     <vxe-button @click="expandEvent3">Open All</vxe-button>
      <vxe-button @click="expandEvent4">关闭所有</vxe-button>
    </p>

    <vxe-grid
     ref="gridRef" 
     v-bind="gridOptions"
         class="mygrid-style1" >
      <!-- 行操作按钮 -->
      <template #action="{ row }">
<!--   
           <el-button type="primary" size="small"  plain :icon="Tickets" @click="handleEdit(row,'edit')" >编辑</el-button>
   
          <el-button type="primary" size="small"  plain :icon="Tickets" @click="initialize(row)" >详情</el-button> -->
        <!-- <el-button type="primary" size="small" plain :icon="Tickets" @click="showDetail(row)">详情</el-button> -->
                                         <!--取消1,2级节点的工作汇报-->
                            <el-button
                              v-if="row.taskLevel > 0"
                             type="primary" size="small" plain :icon="Tickets" @click="initDetail(row)">汇报记录</el-button>
               
                            <el-button
                             v-if="row.taskLevel > 1"
                              type="success"
                              size="small"
                              plain 
                              :icon="SetUp"     
                              @click="handleEdit(row)">
                              工作汇报
                            </el-button>
            
      </template>
    </vxe-grid>


      <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />
        <dialogTimelIne ref="dialogTimelIneRef" :detailData="detailData" />
        <taskDetails ref="taskDetailRef" :detailData="detailData" />
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive , onMounted} from 'vue'
import { ElMessage , ElMessageBox} from 'element-plus'
import popupForm from './popupForm.vue'
import { workReport, getTaskSubmitLo } from '/@/api/backend/taskManage/taskMains'
import dialogTimelIne from '/@/components/dialogTimelIne/indexNew.vue'  //组件文件夹下 只允许有一个index.vue文件夹
import taskDetails from '/@/components/taskDetail/index.vue'
// import popupForm from '/@/views/backend/security/dataRecycleLog/popupForm.vue'
import { VxeGridInstance, VxeGridProps } from 'vxe-table'
import { Tickets, SetUp, Search, Edit, Delete } from '@element-plus/icons-vue'
import {  getTaskEditorList ,getWorkReportTaskByTeam } from '/@/api/backend/taskManage/list'
import dayjs from 'dayjs'
import { loadChildrenApi ,mainUpdateTask,deleteTask, taskDetail ,getMesBaseLotNoList} from '/@/api/backend/taskManage/list'

interface RowVO {
  id: string  // number
  parentId: string | null
  taskName: string
   taskLevel: number
  hasChild?: boolean  // 这个字段与原生的el-table中的字段不同，请不要搞混了
}

const gridRef = ref<VxeGridInstance<RowVO>>()

const formVisible = ref(false)

const formData = ref({})  

const currentRow = ref(null)

const addParentRow = ref(null)

const rowId = ref({ id: '', projectId: '' })

const detailData = ref([])

const taskDetailRef = ref(null)


const dialogTimelIneRef = ref(null)

onMounted(async() =>{
 
    const rootList = await fetchChildListApi(null,0)
    gridOptions.loading = false
    gridOptions.data = rootList
})

// 2026年1月28日16:24:22  用于
const onlyLoadChildren = async (parentId :string | null , taskLevel :number | 0) => {
   const params = {
        limit : 100,
        id :parentId, 
        taskLevel :taskLevel
    }

    // const res = await getTaskEditorList(params) 
    //    const res = await getWorkReportTaskByTeam(params) 
    const res = await loadChildrenApi(params) 
 
    return res.data   as RowVO[]
}

const refreshTree = async () =>{
    const $grid = gridRef.value
    if(!$grid ) return 

    // 关闭所有树节点
    $grid.clearTreeExpand()

    // 清空原数据 （防止就 children 残留)
    gridOptions.data = []

    // 调后台获取新的树根数据
    const newData = await fetchChildListApi(null,0)

    // 重新赋值
    gridOptions.data = newData

    // 重新加载到表格
    $grid.reloadData(newData)
    ElMessage.success('懒加载刷新成功')
}

// 模拟后台  这是子节点数据
const fetchChildListApi = async (parentId :string | null , taskLevel :number | 0) => {
   const params = {
        limit : 100,
        parentId :parentId,
                isSkip : 2,
        taskLevel :taskLevel
        // taskName: searchQuery.value, //
    }


       const res = await getWorkReportTaskByTeam(params) 
     ElMessage.success('Loading Successful！ ')
    return res.data   as RowVO[]
}

const addTask = async (formData: any) => {   //这里不需要新增节点
    // console.log(formData ,"这1是工作汇报接口传入参数")
 

    const str = JSON.stringify(formData.problemsAndPlansToBeMade)

    formData.problemsAndPlansToBeMade = str; //需要解决的问题和计划
    formData.mesInfomationList = JSON.stringify(formData.mesInfomationList)
    //  formData.mesInfomationList 
      formVisible.value = false
    const t = await workReport(formData)
}



const gridOptions = reactive<VxeGridProps<RowVO> & { data: RowVO[] }>({
  border: true,
    cellClassName ({ row, column }) {
    if (column.field === 'taskName'  ) { //不固定字段就是正行

      if (row.taskName !='') {
      //  console.log("col-red")
        // const currentDate = dayjs(); // 当前时间


        // if(row.isRedFlag){
            // return 'col-red'
            return ''
        // }
        // return ''
        
      } 

    }
    return null
  },
  stripe:true, //斑马条纹 
  loading :true,
  loadingConfig:{
    text:"正在拼命加载中"
  },
  showOverflow:true,
  showHeaderOverflow:true,
  showFooterOverflow:true,
  cellConfig :{
    height :50
  },
  columnConfig: { resizable: true },
  rowConfig: {
     keyField: 'id' ,
     isCurrent :true , isHover:true
    },
  treeConfig: {
    lazy: true,
    transform: true,  //
    rowField: 'id',
    parentField: 'parentId',
    hasChild: 'hasChild',
    async loadMethod ({ row }) {
      console.log(row,"异步加载")
    //   return fetchChildListApi(row.id , row.taskLevel)
      return onlyLoadChildren(row.id , row.taskLevel)
    }
  },
  columns: [
    { type: 'seq', width: 70 },
    { field: 'taskName', title: '项目名称', width: 360, treeNode: true },
    { field: 'ganttType', title: '任务类型', width: 100 },
    { field: 'progress', title: '项目进度', width: 100 },
    { field: 'taskStatus', title: '任务状态' , width: 75 },
    { field: 'planStartTime', title: '计划开始时间', width: 150 },
    { field: 'planEndTime', title: '计划结束时间' , width: 150},
    { field: 'startTime', title: '开始时间', width: 150 },
    { field: 'endTime', title: '结束时间' , width: 150},
    { field: 'ownerNames', title: '负责人'  , width: 75 },
    {
      title: '操作',
      width: 360,
      field: 'action',
      slots: { default: 'action' }
    }
  ],
  data: [
  ]
})

const handleDelete = async (row : any) => {
    try {
        await ElMessageBox.confirm('确定要删除'+row.taskName+'这条记录[包括子节点数据]吗？', '提示', {
            type: 'warning',
        })
        await deleteTask([row.id])

        removeNode(row);
        // 这里添加删除API调用
        ElMessage.success('删除成功')
        // init() // 重新加载数据
    } catch {
        // 用户取消删除
    }
}


// 获取 row 的所有子节点（返回 id 数组）
const getAllChildIds = (data : any, parentId : string) => {
  const result: number[] = []
  const loop = (id) => {
    data.forEach(item => {
      if (item.parentId === id) {
        result.push(item.id)
        loop(item.id)
      }
    })
  }
  loop(parentId)
  return result
}

const removeNode = async (row : any) => {
  const $grid = gridRef.value
  if (!$grid) return

  // 二次确认（可选）
//   const flag = confirm(`确定要删除节点 ${row.name} 及其所有子节点吗？`)
//   if (!flag) return

  // 获取 row 下所有子节点的 id
  const childIds = getAllChildIds(gridOptions.data, row.id)

  // 要删除的所有 id（包括自己）
  const needRemoveIds = [row.id, ...childIds]

  // 重新过滤数据
  gridOptions.data = gridOptions.data.filter(item => !needRemoveIds.includes(item.id))

  // 如果父节点没有其他子节点了，应设置 hasChild = false
  const parent = gridOptions.data.find(item => item.id === row.parentId)
  if (parent) {
    const stillHasChild = gridOptions.data.some(item => item.parentId === parent.id)
    parent.hasChild = stillHasChild
  }

  // 刷新 UI
  $grid.updateData()
}

const handleEdit = async (row: any) => { //工作汇报弹窗
    formVisible.value = true
    rowId.value = { ...row }  //备份列表行数据

    // 调用接口获取表格数据
    let mesInfomationList = []
    let params ={
        projectId : row.projectId,
        productNos : row.productNos //.split(',') ,
     }
  
    const strData= await getMesBaseLotNoList(params)

    mesInfomationList = strData.data || [];

    // 【关键】 给formData复制：明确拆分3个部分，不混合
    // console.log(row.rootProductNos ,"继承根节点的产品编号")
    // formData.value = { ...row ,mesInfomationList ,problemsAndPlansToBeMade}

    
    formData.value = { ...row ,mesInfomationList }

}


const handleFormSubmit = async (formData: any, visible: boolean) => {
    // 这里添加提交表单的逻辑
    if (rowId.value) {

        let wHNumber =0; //这里竟然还有一个 
        if(formData.workingHoursOfToday !="" && formData.workingHoursOfToday != undefined){
                 wHNumber = Number(formData.workingHoursOfToday);
        }
     
        let data = {  //改const 为let
            progress: formData.progress,
            taskId: rowId.value?.id,
            // createTime : formData.createTime,
            projectId: formData.projectId,
            taskContent: formData.taskContent,
            workingHoursOfToday: wHNumber, //今日工时
            productFlowState: formData.productFlowState,//制品流动状态
            problemsAndPlansToBeMade: formData.problemsAndPlansToBeMade,//需解决问题和计划
            mesInfomationList: formData.mesInfomationList,//
            todaySummary: formData.todaySummary,//当日工作内容小结
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
            otherDeptReportFile: typeof formData.otherDeptReportFile === 'string' ? formData.otherDeptReportFile : JSON.stringify(formData.otherDeptReportFile),
            reDeptReportFile: typeof formData.reDeptReportFile === 'string' ? formData.reDeptReportFile : JSON.stringify(formData.reDeptReportFile),
            personReportFile: typeof formData.personReportFile === 'string' ? formData.personReportFile : JSON.stringify(formData.personReportFile),
        }

        if(formData.createTime != null ){ 
            data.createTime = formData.createTime
        }
        console.log(data,"!!!!")
        // debugger;
        await addTask(data)

    }
    // await init() // 重新加载数据   工作汇报提交后 不刷新整个列表页（因为会它自动树形节点展开）
    ElMessage.success('操作成功')
   
    formVisible.value = visible
}





const showDetail = async (row: any) => {
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
}

const initDetail = async (row: any) => { //进入汇报记录页面
    dialogTimelIneRef.value.showDialog()
    const params = {
        page: 1,
        limit: 2,
        TaskId: row.id,
        ProjectId: row.projectId,
    }
    const t = await getTaskSubmitLo(params)
    detailData.value = t.data
}

const addRow = (row: RowVO) => {
  console.log('新增', row)
  

  const $grid =gridRef.value
  if(!$grid) return

  const id = Date.now().toString()
  const record ={
    id:id,
    parentId :'95dca91f-c445-4bdf-95fd-4ca89f0e1269' ,//极光1030   //2025年11月20日14:39:44  再不行我就用这个方法
    taskName:"测试1"+id,
    taskLevel:2
  }

  $grid.insert(record)  // 静态数据测试成功 2025年11月18日18:51:10 
  ElMessage.success("能否自动更新子节点的数据那："+record.taskName)

}


const deleteRow = (row: RowVO) => {
  console.log('删除：', row)
    ElMessage.success(row.id.toString())
}

// const expandEvent1 = () => gridRef.value?.toggleTreeExpand(gridOptions.data[1])

const expandEvent1 = (()=>{
     console.log(" gridRef.value?.getFullData()")
     gridRef.value?.getFullData()
})
const expandEvent2 = () => gridRef.value?.setTreeExpand([gridOptions.data[1], gridOptions.data[3]], true)
const expandEvent3 = () => gridRef.value?.setAllTreeExpand(true)
const expandEvent4 = () => gridRef.value?.clearTreeExpand()
</script>

<style lang="scss" scoped>
.mygrid-style1.vxe-grid .vxe-body--column.col-red {
  background-color: #ffcccc;
  color: black;
}</style>
