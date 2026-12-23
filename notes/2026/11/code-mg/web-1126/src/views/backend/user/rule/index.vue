<template>
  <div>
    <p>
      <!-- <vxe-button @click="expandEvent1">AAA切换第二行展开</vxe-button> -->
       <vxe-button @click="refreshTree">刷新</vxe-button>
      <!-- <vxe-button @click="expandEvent2">设置第二、四行展开</vxe-button> -->
      <!-- <vxe-button @click="expandEvent3">展开所有</vxe-button> -->
      <vxe-button @click="expandEvent4">关闭所有</vxe-button>
    </p>

    <vxe-grid ref="gridRef" v-bind="gridOptions" >
      <!-- 行操作按钮 -->
      <template #action="{ row }">
        <!-- <vxe-button status="primary" icon="ele-Edit"  mode="text" @click="editRow(row)">编辑</vxe-button> -->
           <el-button type="primary" size="small"  plain :icon="Tickets" @click="handleEdit(row,'edit')" >编辑</el-button>
        <!-- <vxe-button status="info" mode="text" @click="initialize(row)">详情</vxe-button> -->
          <el-button type="primary" size="small"  plain :icon="Tickets" @click="initialize(row)" >详情</el-button>
        <!-- <vxe-button status="success" mode="text" @click="addRow(row)">项目分解</vxe-button> -->
             <el-button
                    type="primary"
                    size="small"
                    plain
                    :icon="Tickets"
               @click="handleEdit(row, 'cutOff')"  
                    >
                    项目分解
                    </el-button>

         <el-button type="danger" size="small"  plain
           :icon="Delete"
                  @click="handleDelete(row)" 
           >删除</el-button>
      </template>
    </vxe-grid>


      <popupForm v-model:visible="formVisible" :form-data="formData" @submit="handleFormSubmit" />

            <taskDetails ref="taskDetailRef" :detailData="detailData" />
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive , onMounted} from 'vue'
import { ElMessage , ElMessageBox} from 'element-plus'
// import popupForm from './popupForm.vue'
import taskDetails from '/@/components/taskDetail/index.vue'
import popupForm from '/@/views/backend/security/dataRecycleLog/popupForm.vue'
import { VxeGridInstance, VxeGridProps } from 'vxe-table'
import { Tickets, SetUp, Search, Edit, Delete } from '@element-plus/icons-vue'
import {  getTaskEditorList,phaseLoadChildren, getPhaseDivisionList } from '/@/api/backend/taskManage/list'
import dayjs from 'dayjs'
import { decompositionProject, getNewTree,loadChildrenApi ,mainUpdateTask,deleteTask, taskDetail } from '/@/api/backend/taskManage/list'

interface RowVO {
  id: string  // number
  parentId: string | null
  taskName: string
   taskLevel: number
//   type: string
//   size: number
//   date: string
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

onMounted(async() =>{
 
    const rootList = await fetchChildListApi(null,0)
    gridOptions.loading = false
    gridOptions.data = rootList
})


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
        limit : 30,
        parentId :parentId
        // taskName: searchQuery.value, //
    }

    const res = await getTaskEditorList(params) 
 


    return res.data   as RowVO[]

}

// 新增任务 || 项目分解
const addTask = async (formData: any) => {

    const parent = addParentRow.value
 
    const res = await decompositionProject(formData)

    if(res.code != 200) {
        ElMessage.error('项目分解操作失败')
        return 
    }
    
   
    // 1.新增节点创建必要字段
    const newNode ={
        ...formData,
        id : res.result, // Date.now(), // 真实项目用后端返回，这里用时间戳
        parentId : parent.id,
        taskLevel : parent.taskLevel  + 1,
        hasChild : false // 默认无子节点
    }
 console.log(parent,newNode," 项目分解的父节点。")
    // 2.插入到 data 数组(flat数据)
    // gridOptions.data.push(newNode)  //改用insert

    //  const record ={
    //     id:id,
    //     parentId :'95dca91f-c445-4bdf-95fd-4ca89f0e1269' ,//极光1030   //2025年11月20日14:39:44  再不行我就用这个方法
    //     taskName:"测试1"+id,
    //     taskLevel:2
    // }

    gridRef.value.insert(newNode)  // 静态数据测试成功 2025年11月18日18:51:10 

    // // 3.如果父节点原来没子节点，要设置为 hasChild = true
    // parent.hasChild =true

    // 3.重新获取父节点的全部子节点
    // const children = await  fetchChildListApi(parent.id , parent.taskLevel)


    // // 4. 用 vxe 官方 API 刷新父节点子节点
    // //
    // gridRef.value.reloadTreeExpand(parent) // node 
    // // console.log(node ,"新增的节点")
    // //  console.log(parent ,"parent")
    // console.log(gridOptions.data ,"所有节点")


    // // // 4.展开父节点
    // gridRef.value.setTreeExpand(parent, true)

    // // // // 5.刷新UI
    // // // gridRef.value.updateData()

    //  gridRef.value.setCurrentRow(node)


}



const gridOptions = reactive<VxeGridProps<RowVO> & { data: RowVO[] }>({
  border: true,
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
      console.log("异步加载")
      return fetchChildListApi(row.id , row.taskLevel)
    }
  },
  columns: [
    { type: 'seq', width: 70 },
    { field: 'taskName', title: '项目名称', width: 360, treeNode: true },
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

const handleEdit = async (row: any, type: string) => {
    const t = await taskDetail({ id: row.id })
    currentRow.value = row
    if(type !="edit"){
        addParentRow.value = row //点击哪个节点下新增 ，就记住它
    }
    const { filePath, taskName } = t.result
    formVisible.value = true // 打开弹窗组件
    formData.value = {
        ...t.result,
        taskName,
        filePath: filePath
            ? JSON.parse(filePath).map((item) => {
                  return { name: item.fileName || item.name, url: item.filePath || item.url }
              })
            : [],
        type: type,
    }
    rowId.value = { ...row }

   
}

//弹窗返回结果后的处理
const handleFormSubmit = async (formData: any, visible: boolean) => {  
    // 这里添加提交表单的逻辑
    if (rowId.value) {
        const api = formData.type === 'edit' ? mainUpdateTask : addTask  // addTask 其实就是项目分解
        // console.log(111111)
        let params ={
            ...formData,
            planStartTime: dayjs(formData.planStartTime).format('YYYY-MM-DD HH:mm:ss'),
            planEndTime: dayjs(formData.planEndTime).format('YYYY-MM-DD HH:mm:ss'),
            id: rowId.value?.id,
            projectId: rowId.value.projectId,
            ownerList: typeof formData.ownerList === 'string' ? formData.ownerList : formData.ownerList.join(),
            filePath: typeof formData.filePath === 'string' ? formData.filePath : JSON.stringify(formData.filePath),
        };
        await api(params)

         // VXE-Table 更新行数据 
        //  const $grid =gridRef.value
        if(formData.type === 'edit'){
            Object.assign(currentRow.value,params)

            gridRef.value.updateData()  //这种方式可以
        }else{ //add 

        }
     
         ElMessage.success('操作成功：'+formData.type)
         
    }else{
         ElMessage.error('操作失败')
    }
   
   
    formVisible.value = visible  //关闭页面
}



const initialize = async (row: any) => {
   
    const t = await taskDetail({ id: row.id })
    detailData.value = t.result
    taskDetailRef.value.showDialog()
 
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
//   const parentRow = gridOptions.data[0]
//   if(!parentRow){
//     ElMessage.info("没有可用的父节点")
//     return
//   }
  
  // 1.调用接口创建新节点
//   const newNode =await addNodeApi(parentRow.id)

  // 2.如果该父节点没有展开 先展开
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
