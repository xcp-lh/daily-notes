<template>
    <el-dialog v-model="dialogVisible" title="选择MES产品名称" width="800px"  @close="handleClose">
        <!-- 查询 -->
        <el-form :inline="true" :model="tableData" class="demo-form-inline">
            <el-form-item label="产品名称：">
                <el-input v-model="pagaOptions.key" placeholder="请输入产品名称"></el-input>
            </el-form-item>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">查询</el-button>
            </el-form-item>
        </el-form>
     
        <div class="hasSelected" v-if="tableData.selectNames.length > 0">
            已选择产品名称：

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
         <div class="hasSelected" v-if="tableData.selectIds.length > 0">
            对应的产品编号：

            <template v-for="(item, index) in tableData.selectIds" :key="item">
                <el-tag
                    style="margin-right: 4px; margin-bottom: 4px"
                    v-if="item"
                          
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
         <!-- 表格中的 复选框-->
            <el-table-column align="center" type="selection" width="55"></el-table-column>

            <el-table-column align="center" min-width="150px" :label="'产品名称'">
                <template #default="scope">
                    <span>{{ scope.row.productname }}</span>
                </template>
            </el-table-column>
            <el-table-column align="center" min-width="80px" :label="'产品版本'">
                <template #default="scope">
                    <span>{{ scope.row.productversion }}</span>
                </template>
            </el-table-column>

            <el-table-column align="center" min-width="80px" :label="'产品编号'">
                <template #default="scope">
                    <span class="link-type">{{ scope.row.productno }}</span>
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
                <!-- <el-button @click="dialogVisible = false"> 取消 </el-button> -->
                           <el-button @click="onCancel"> 取消 </el-button>
                <el-button type="primary" @click="onSubmitOption"> 确定 </el-button>
            </div>
        </template>
    </el-dialog>
</template>
<script setup>
import { reactive, ref, watch, nextTick ,onMounted} from 'vue'

import { ElMessage, ElMessageBox } from 'element-plus'
import { User } from '@element-plus/icons-vue'

import { getMesProductBasisList } from '/@/api/backend/user/group'

const props = defineProps({
    productNos: {
        type: Array,
        default: () => [],
    },
    productNames: { 
        type: Array,
        default: () => [],
    }
})

const emit = defineEmits(['update:productNos', 'update:productNames'])

const multipleTable = ref(null)
const dialogVisible = ref(false)
const pagaOptions = reactive({
    page: 1,
    limit: 10,
    orgId: '',
    key: '',
    total: 0,
})
const tableData = reactive({
    loading: false,
    datas: [],
    selectIds: [],
    selectNames: [],
})

// 删除选择的产品名称
const removeSelected = (item,index) => {
  console.log(index)
  console.log(item) // item 是包含 id 和 name 的对象

  // 1. 移除上面的标签
  tableData.selectNames.splice(index, 1)

  // 2. 在 tableData.datas 中找到完整行对象
  const targetRow = tableData.datas.find(row => row.productname === item)

  // 3. 如果找到，取消勾选
  if (targetRow) {
    multipleTable.value.toggleRowSelection(targetRow, false)
  }

  console.log(tableData.selectNames.length ,"产品名称的长度")
  if(tableData.selectNames.length ===0){ //当前产品名称的长度为0时 对应ID为空数组
    tableData.selectIds = []  //防止后端查询Mes Infomation表格出现数据不对的情况
  }
//   multipleTable.value.clearSelection() 清楚所有选中复选框
//   ElMessage.success('删除成功：' + item.name)

}


const onCancel = () => {
        console.log("进入取消按钮事件")
    dialogVisible.value =false
    //把选中的所有数据清空
    tableData.selectIds = []
    pagaOptions.key = ''
     tableData.selectNames = []
}

const handleClose = () => { //我点击确定 怎么还进入这里
    console.log("进入弹窗右上角X")  // 这是框架的设计，不是BUG 
    // dialogVisible.value =false
    // //把选中的所有数据清空
     pagaOptions.key = ''
    // tableData.selectIds = []
    // tableData.selectNames = []
}



// 回显勾选状态
const setSelectTable = () => {
    nextTick(() => {

      
        if(tableData.selectIds != undefined){
            //   console.log(tableData.selectIds ,"这里为什么报错那 ")
                const selectionMap = new Map(tableData.selectIds.map((productno) => [productno, true]))
                // console.log(selectionMap,"1")
                tableData.datas.forEach((row) => {
                    if (selectionMap.has(row.productno)) {
                        // console.log(row ,"回显勾选状态")
                        multipleTable.value.toggleRowSelection(row, true)
                    }
                })
        }else{
            tableData.selectIds =[]
            tableData.selectNames =[]
        }

    })
}


watch(
    // () => props.users,
  () => props.productNos,
    
    (newVal) => {
  
        if (typeof newVal === 'string') {
            tableData.selectIds = newVal.indexOf(',') > -1 ? newVal.split(',') : newVal == '' ? [] : [newVal]
            // tableData.selectNames = newVal.indexOf(',') > -1 ? props.names.split(',') : props.names == '' ? [] : [props.names]
              tableData.selectNames = newVal.indexOf(',') > -1 ? props.productNames.split(',') : props.productNames == '' ? [] : [props.productNames]
        } else {
            tableData.selectIds = newVal
            tableData.selectNames = props.productNames
        }
        nextTick(setSelectTable)
    },
    {
        immediate: true,
    }
)


onMounted(async () => { 
    // console.log(props,"进入选中用户 挂载方法")
    
})

const handleSizeChange = (val) => {
    pagaOptions.limit = val
   // initUser()
      initOptionData()
}

const handleCurrentChange = (val) => {
    pagaOptions.page = val
    initOptionData()
    nextTick(setSelectTable)
}
const onSubmit = () => {
    initOptionData()
}

const handleSelectionUser = (selection) => { // 处理选择用户
    console.log("复选框 checkbox data change ===>" , selection)

    // if(selection.length > 1){
    //     return 
    // }
    const selectedIds = selection.map((item) => item.productno)
    // console.log(selectedIds ,"取到选择的IDS")

    console.log(props.names ," 这是干什么的")
    let selectedNames = selection.map((item) => item.productname).concat(props.names) // 把 const 变量

    if(selectedIds.length ===0){ //补足逻辑
        console.log("补足逻辑 ==》IDS-map数组长度为0")
        // selectedNames =[];  //不能把它完全置空 ，因为这里存在分页数据,
    }

    // console.log(selectedNames,"取到选择的用户名称")
    // 获取当前页所有ID
    const currentPageIds = tableData.datas.map((item) => item.productno)
    console.log(currentPageIds ,"获取当前页所有ID ")
    const currentPageNames = tableData.datas.map((item) => item.productname)

    // 筛选出需要移除的ID
    const removedIds = tableData.selectIds.filter((productno) => currentPageIds.includes(productno) && !selectedIds.includes(productno))

    const removeNames = tableData.selectNames.filter((productname) => currentPageNames.includes(productname) && !selectedNames.includes(productname))
    // 筛选出新增的ID
    const newIds = selectedIds.filter((productno) => currentPageIds.includes(productno) && !tableData.selectIds.includes(productno))

    const newNames = selectedNames.filter((productname) => currentPageNames.includes(productname) && !tableData.selectNames.includes(productname))
    // 更新选中列表
    


    tableData.selectIds = [...tableData.selectIds.filter((productno) => !removedIds.includes(productno)), ...newIds]
 
    tableData.selectNames = [...tableData.selectNames.filter((productname) => !removeNames.includes(productname)), ...newNames]
    if(selectedIds.length ===0){ //补足逻辑
        console.log("更新补足逻辑 ")
        // tableData.selectIds =[]; //不能把它完全置空 ，因为这里存在分页数据,
        // tableData.selectNames =[];
    }
       console.log( tableData.selectIds ,"更新选中列表" )
      console.log( tableData.selectNames ,"更新选中列表")
}

const onSubmitOption = () => {
    emit('update:productNos', tableData.selectIds)
    emit('update:productNames', tableData.selectNames)
    dialogVisible.value = false  //弹窗组件关闭
    pagaOptions.key ='' // 点击确定要选中用户查询的数据 置空
}

//初始化方法
const initOptionData = async () => { 
    const tt = await getMesProductBasisList({ ...pagaOptions })
    //    console.log(tableData,"vvvvvvvvvvv 这里进入")
    tableData.datas = tt.data
    pagaOptions.total = tt.count
    setSelectTable() // 回显勾选状态
    // sortTableData() //暂时不用排序
}

watch(
    () => dialogVisible.value,
    (newVal) => {
        pagaOptions.page = 1
        newVal && initOptionData()
    }
)

const showUserDialog = () => {
    dialogVisible.value = true
}

defineExpose({ showUserDialog })  //对外暴露出这个方法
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
