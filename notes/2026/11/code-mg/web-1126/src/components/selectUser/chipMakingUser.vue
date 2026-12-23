<template>
    <el-dialog v-model="dialogVisible" title="选择流片用户" width="800px">
        <!-- 查询 -->
        <el-form :inline="true" :model="tableData" class="demo-form-inline">
            <el-form-item label="用户名：">
                <el-input v-model="pagaOptions.key" placeholder="请输入用户名"></el-input>
            </el-form-item>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">查询</el-button>
            </el-form-item>
        </el-form>
        <!--用户选择-->
        <div class="hasSelected" v-if="tableData.selectNames != null ">
            已选择：
            <!-- <div >当前负责人：{{ currentOwner }}</div> -->
            <template v-for="(item, index) in tableData.selectNames" :key="item">
                <el-tag
                    style="margin-right: 4px; margin-bottom: 4px"
                    v-if="item"
                    closable
                    @close="removeSelected(item, index)"
                >
                    <el-icon style="margin-right: 4px">
                        <User />
                    </el-icon>
                    {{ item }}
                </el-tag>
            </template>
        </div>
        <el-table
            class="flex-item"
            ref="multipleTable"
            :data="tableData.datas"
            tooltip-effect="dark"
            border
            stripe
            :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
            v-loading="tableData.loading"
            @select="handleSelectionUser"
            @select-all="handleSelectionUser"
        >
            <el-table-column align="center" type="selection" width="55"></el-table-column>

            <el-table-column align="center" min-width="80px" :label="'姓名'">
                <template #default="scope">
                    <span>{{ scope.row.name }}</span>
                </template>
            </el-table-column>

            <el-table-column align="center" min-width="80px" :label="'账号'">
                <template #default="scope">
                    <span class="link-type">{{ scope.row.account }}</span>
                </template>
            </el-table-column>

            <el-table-column align="center" :label="'所属部门'">
                <template #default="scope">
                    <span>{{ scope.row.organizations }}</span>
                </template>
            </el-table-column>

            <el-table-column align="center" class-name="status-col" :label="'状态'" width="100">
                <template #default="scope">
                    <el-tag :type="scope.row.status == '0' ? 'success' : 'danger'">
                        {{ scope.row.status ? '异常' : '正常' }}
                    </el-tag>
                </template>
            </el-table-column>
        </el-table>
        <!-- 分页 -->
        <div class="pagination-container">
            <el-pagination
                v-model:current-page="pagaOptions.page"
                v-model:page-size="pagaOptions.limit"
                :total="pagaOptions.total"
                :page-sizes="[10, 20, 50, 100]"
                layout="total, sizes, prev, pager, next"
                @size-change="handleSizeChange"
                @current-change="handleCurrentChange"
            />
        </div>
        <template #footer>
            <div class="dialog-footer">
                <el-button @click="dialogVisible = false"> 取消 </el-button>
                <el-button type="primary" @click="onSubmitUser"> 确定 </el-button>
            </div>
        </template>
    </el-dialog>
</template>
<script setup>
import { reactive, ref, watch, nextTick ,onMounted} from 'vue'

import { ElMessage, ElMessageBox } from 'element-plus'
import { User } from '@element-plus/icons-vue'

import { loadAllUser } from '/@/api/backend/user/group'


const props = defineProps({
    users: {
        type: Array,
        default: () => [],
    },
    names: {
        type: Array,
        default: () => [],
    },
    pageText :{
        type : String,
        default: ''
    },
    currentOwner: { //为了更好的选中的用户数据排序在前
        type: String,
        default: ''
     }
})

const emit = defineEmits(['update:users', 'update:names'])

const multipleTable = ref(null)
const dialogVisible = ref(false)
const pagaOptions = reactive({
    page: 1,
    limit: 20,
    orgId: '',
    key: '',
    isSelectSort : props.currentOwner,// ID ：LY
    total: 0,
})
const tableData = reactive({
    loading: false,
    datas: [],
    selectIds: [],
    // selectMixData:[],
    selectNames: [],
})

// 删除选择的用户
const removeSelected = (item,index) => {
//   console.log(index)
//   console.log(item) // item 是包含 id 和 name 的对象

  // 1. 移除上面的标签
  tableData.selectNames.splice(index, 1)

  // 2. 在 tableData.datas 中找到完整行对象
  const targetRow = tableData.datas.find(row => row.name === item)

  // 3. 如果找到，取消勾选
  if (targetRow) {
    multipleTable.value.toggleRowSelection(targetRow, false)
  }

//   multipleTable.value.clearSelection() 清楚所有选中复选框
//   ElMessage.success('删除成功：' + item.name)

}


// 回显勾选状态
const setSelectTable = () => {
    nextTick(() => {

        if(props.pageText ==="管理负责人") return  // 这为什么要写死管理负责人呢?

        console.log(tableData.selectIds ,props.pageText,"回显勾选状态")
        // if(tableData.selectId != null){
               
        // }
        const selectionMap = new Map(tableData.selectIds.map((id) => [id, true]))
                console.log(selectionMap,"成功")
                tableData.datas.forEach((row) => {
                    if (selectionMap.has(row.id)) {
                        // console.log(row ,"回显勾选状态")
                        multipleTable.value.toggleRowSelection(row, true)
                    }
                })
    })
}

// 排序函数
const sortTableData = () => {
  if(props.pageText ==="管理负责人") return
    // if(tableData.selectIds ==null)  return 

  const selectionMap = new Map(tableData.selectIds.map((id, index) => [id, index])) 
//   console.log(selectionMap,"没有反应吗")
  tableData.datas.sort((a, b) => {
    const aIndex = selectionMap.has(a.id) ? selectionMap.get(a.id) : Infinity
    const bIndex = selectionMap.has(b.id) ? selectionMap.get(b.id) : Infinity
    return aIndex - bIndex
  })
}
watch(
    () => props.users,
    (newVal) => {
      //  console.log("什么时候会监听到这里")
        if (typeof newVal === 'string') {
            tableData.selectIds = newVal.indexOf(',') > -1 ? newVal.split(',') : newVal == '' ? [] : [newVal]
            tableData.selectNames = newVal.indexOf(',') > -1 ? props.names.split(',') : props.names == '' ? [] : [props.names]
        } else {
            tableData.selectIds = newVal
            tableData.selectNames = props.names
        }
        nextTick(setSelectTable)
    },
    {
        immediate: true,
    }
)


onMounted(async () => {  // new 2025年9月9日19:10:47
    console.log(props.pageText,"测试")
    
})

const handleSizeChange = (val) => {
    pagaOptions.limit = val
    initUser()
}

const handleCurrentChange = (val) => {
    pagaOptions.page = val
    initUser()
    nextTick(setSelectTable)
}
const onSubmit = () => {
    initUser()
}

const handleSelectionUser = (selection) => { // 处理选择用户
    if(props.pageText  ==="管理负责人"){
           console.log("复选框 checkbox data change ===>" , selection)
    }
 
    const selectedIds = selection.map((item) => item.id)
    console.log(selectedIds ,"取到选择的IDS")

    // console.log(selection.map((item) => item.name).concat(props.names) ,"这是单纯的数组") // 这里有null的数据 要过滤掉

     let selectedNames = []
    if(props.names === null){
         selectedNames  = selection.map((item) => item.name) // 把 const 变量
    }else{
        selectedNames  = selection.map((item) => item.name).concat(props.names)
    }
 

    if(selectedIds.length ===0){ //补足逻辑
        console.log("补足逻辑 ==》IDS-map数组长度为0")
        // selectedNames =[];  //不能把它完全置空 ，因为这里存在分页数据,
    }

    console.log(selectedNames,"取到选择的用户名称")
    // 获取当前页所有ID
    const currentPageIds = tableData.datas.map((item) => item.id)

    const currentPageNames = tableData.datas.map((item) => item.name)


    if(tableData.selectIds === null) {
        tableData.selectIds =[]
        tableData.selectNames =[]
    } 


    
    // 筛选出需要移除的ID
    console.log(tableData.selectIds ,"这里又报错了") //null
        console.log(currentPageIds ,"B这里又报错了") //当前这一页的数据

        
    const removedIds = tableData.selectIds.filter((id) => currentPageIds.includes(id) && !selectedIds.includes(id))

    const removeNames = tableData.selectNames.filter((name) => currentPageNames.includes(name) && !selectedNames.includes(name))
    // 筛选出新增的ID
    const newIds = selectedIds.filter((id) => currentPageIds.includes(id) && !tableData.selectIds.includes(id))

    const newNames = selectedNames.filter((name) => currentPageNames.includes(name) && !tableData.selectNames.includes(name))
    // 更新选中列表
    


    tableData.selectIds = [...tableData.selectIds.filter((id) => !removedIds.includes(id)), ...newIds]
 
    tableData.selectNames = [...tableData.selectNames.filter((name) => !removeNames.includes(name)), ...newNames]
    if(selectedIds.length ===0){ //补足逻辑
        console.log("更新补足逻辑 ")
        // tableData.selectIds =[]; //不能把它完全置空 ，因为这里存在分页数据,
        // tableData.selectNames =[];
    }
       console.log( tableData.selectIds ,"更新选中列表" )
      console.log( tableData.selectNames ,"更新选中列表")
}

const onSubmitUser = () => {
    console.log(tableData ,"流片负责人组件")
    emit('update:users', tableData.selectIds)
    emit('update:names', tableData.selectNames)
    dialogVisible.value = false  //弹窗组件关闭
    pagaOptions.key ='' // 点击确定要选中用户查询的数据 置空
}

//初始化方法
const initUser = async () => { 
    const tt = await loadAllUser({ ...pagaOptions })
    tableData.datas = tt.data
    pagaOptions.total = tt.count
    setSelectTable()
    sortTableData()
}

watch(
    () => dialogVisible.value,
    (newVal) => {
        pagaOptions.page = 1
        newVal && initUser()
    }
)

const showUserDialog = () => {
    dialogVisible.value = true
}

defineExpose({ showUserDialog })
</script>
<style lang="scss" scoped>
.pagination-container {
    margin-top: 8px;
    text-align: right;
    display: flex;
    justify-content: flex-end;
    :deep(.el-pagination) {
        margin-left: auto;
    }
    .hasSelected {
        margin-bottom: 8px;
    }
}
</style>
