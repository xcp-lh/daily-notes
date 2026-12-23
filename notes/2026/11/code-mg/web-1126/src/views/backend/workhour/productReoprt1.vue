<template>
  <div class="product-dashboard-container">
    <!-- 顶部基础信息行  -->
    <div class="top-row">
        <div>
          <el-button type="primary"  @click="handleSave">
              <el-icon><Refresh /></el-icon>保存
          </el-button>
        </div>
        <div class="cell cell-label">项目名称：</div>
         <div class="cell cell-input">  
                     <el-select
                            v-model="fullData.selectedNewProject"
                            filterable
                            clearable
                            style="width: 260px"
                            placeholder="请选择项目"
              
                              @change="handleProjectChange"
                      
                        >
                            <el-option v-for="item in fullData.projectOptions" :key="item.value" :label="item.label" :value="item.value" />
                        </el-select>
      </div>   
      <div class="cell cell-label">产品名称：</div>
      <div class="cell cell-input">  
        

                     <el-select
                            v-model="fullData.selectedProject"
                            disabled="true"
                            clearable
                            style="width: 260px"
                            placeholder="请选择产品名称"
                            
                              @change="handleProductChange"
                      
                        >
                            <el-option v-for="item in fullData.productOptions" :key="item.value" :label="item.label" :value="item.value" />
                        </el-select>
      </div>   
      <div class="cell cell-label">产品型号：</div>
      <div class="cell cell-input">
         <div>{{ fullData.originData.productno  }}</div>
                          
      </div>
          <div class="cell cell-label">产品版本：</div>
      <div class="cell cell-input">
         <div>{{ fullData.originData.productversion }}</div>
                           
      </div>
      <div class="cell cell-label">项目指标：</div>
      <div class="cell cell-input" style="flex: 3">
        <el-input  type="text" autocomplete="off" />
      </div>
    </div>

    <div class="top-row">
      <div class="cell cell-label">样件时间要求：    </div>
      <div class="cell cell-input">
        <el-form-item label=""   prop="createTime">
                    <el-date-picker 
                 
                      type="date"
                       placeholder="选择时间" 
                       value-format="YYYY-MM-DD"
                       
                       @change="handleCreateDateChange"
                       :size="size" />
                </el-form-item> 
      </div>
      <div class="cell cell-label">量产时间要求：</div>
      <div class="cell cell-input">
          <el-form-item label=""   prop="createTime">
                    <el-date-picker 
                 
                      type="date"
                       placeholder="选择时间" 
                       value-format="YYYY-MM-DD"
                       
                       @change="handleCreateDateChange"
                       :size="size" />
                </el-form-item> 
      </div>
      <div class="cell cell-label">是否车规：</div>
      <div class="cell cell-select">
        <el-select v-model="isAutomotive" placeholder="静态下拉" size="small" style="width: 100%">
          <el-option label="是" value="是" />
          <el-option label="否" value="否" />
        </el-select>
      </div>
    </div>

    <!-- 阶段标题行 -->
    <div class="stage-row">
      <div class="stage-cell" style="background: #ff9900;">所处阶段：</div>
      <div class="stage-cell" style="background: #ff9900;">一</div>
      <div class="stage-cell" style="background: #66cc33;">二</div>
      <div class="stage-cell" style="background: #0099ff;">三</div>
      <div class="stage-cell" style="background: #0099ff;">四</div>
    </div>

    <!-- 指标主表格 -->
    <div class="main-table-wrapper">
           <h3>指标</h3>
      <el-table
        :data="indicatorTableData"
        border
        style="width: 100%"
        size="small"
        :header-cell-style="{ background: '#ffff00', color: '#000' }"
      >
        <!-- 第一列：产品达成率 -->
        <el-table-column label="产品达成率" align="center" width="300">
          <el-table-column prop="productItem" label="项目" width="220" align="left" />
          <el-table-column prop="productValue" label="数值" width="180" align="center" />
        </el-table-column>

        <!-- 第二列：流片情况 -->
        <el-table-column label="流片情况" align="center" width="300">
          <el-table-column prop="flowItem" label="项目" width="220" align="left" />
          <el-table-column prop="flowValue" label="数值" width="80" align="center" />
        </el-table-column>

        <!-- 第三列：返工率 -->
        <el-table-column label="返工率" align="center" width="320">
          <el-table-column prop="reworkItem" label="项目" width="220" align="left" />
          <el-table-column prop="reworkValue" label="数值" width="180" align="center" />
        </el-table-column>
      </el-table>

      <!-- 下方三列布局：批号表 / 折线图 / 异常列表 -->
      <div class="bottom-section">
        <!-- 左：产品达成率下方 → 批号3×3表格 -->
        <div class="bottom-col" style="width: 300px;">
          <el-table
            :data="batchSubTableData"
            border
            size="mini"
            style="width: 100%"
          >
            <el-table-column prop="batchNo" label="批号" width="100" align="center" />
            <el-table-column prop="cpReport" label="CP测试报告" width="100" align="center">
              <template #default>
                <el-button type="text" size="small" @click="viewReport">报告展示</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="ftReport" label="FT测试报告" width="100" align="center">
              <template #default>
                <el-button type="text" size="small" @click="viewReport">报告展示</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>

        <!-- 中：流片情况下方 → 折线图区域（预留ECharts容器） -->
        <div class="bottom-col chart-col" style="width: 300px;">
          <!-- 平均批次有效步数(月) + 空白单元格 -->
          <div class="chart-title-row">
            <span>平均批次有效步数（月）：</span>
            <div class="empty-cell"></div> <!-- 空白单元格（仅样式） -->
          </div>
          <!-- 月度折线图（大号ECharts容器） -->
          <div id="monthlyChart" class="chart-container"></div>

          <!-- 平均批次有效步数(周) + 空白单元格 -->
          <div class="chart-title-row">
            <span>平均批次有效步数（周）：</span>
            <div class="empty-cell"></div> <!-- 空白单元格（仅样式） -->
          </div>
          <!-- 周折线图（大号ECharts容器） -->
          <div id="weeklyChart" class="chart-container"></div>

          <!-- 平均批次有效步数(日) + 空白单元格 -->
          <div class="chart-title-row">
            <span>平均批次有效步数（日）：</span>
            <div class="empty-cell"></div> <!-- 空白单元格（仅样式） -->
          </div>
          <!-- 日折线图（大号ECharts容器） -->
          <div id="dailyChart" class="chart-container"></div>
        </div>

        <!-- 右：返工率下方 → 异常列表 -->
        <div class="bottom-col" style="width: 320px;">
          <el-table
            :data="exceptionListData"
            border
            size="mini"
            style="width: 100%"
          >
            <el-table-column prop="exceptionNo" label="异常单号" width="100" align="center" />
            <el-table-column prop="category" label="分类" width="100" align="center" />
            <el-table-column prop="report" label="报告" width="120" align="center">
              <template #default="scope">
                <el-button
                  v-if="scope.row.category === '需要报告'"
                  type="text"
                  size="small"
                  @click="viewReport"
                >
                  报告展示
                </el-button>
                <span v-else>-</span>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>

    <!-- 工艺试验项目表格 -->
    <div class="table-section" style="margin-top: 20px">
      <h3>工艺试验项目</h3>
      <el-table
        :data="processTestData"
        border
        style="width: 100%"
        size="small"
      >
        <el-table-column prop="testItem" label="工艺试验项目" width="150" align="center" />
              <el-table-column prop="testItem" label="" width="150" align="center" />

                     <el-table-column prop="testItem" label="" width="150" align="center" />
                     <el-table-column prop="testItem" label="" width="150" align="center" />
                     <el-table-column prop="testItem" label="" width="150" align="center" />
                     <el-table-column prop="testItem" label="" width="150" align="center" />
        <el-table-column prop="report" label="报告" width="120" align="center">
          <template #default>
            <el-button type="text" size="small" @click="viewReport">报告展示</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="isEnd" label="是否结束" width="150" align="center">
          <template #default>
            <el-select v-model="testEndStatus" placeholder="是/否" size="small" style="width: 80px">
              <el-option label="是" value="是" />
              <el-option label="否" value="否" />
            </el-select>
          </template>
        </el-table-column>
      </el-table>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
// 引入ECharts（需先安装：npm install echarts）
import * as echarts from 'echarts'
import { getMesProductBasisList } from '/@/api/backend/user/group'

import { useRoute } from 'vue-router'
const route = useRoute()
// saveProductReport 保存接口 （项目维度 扩展的数据逻辑）
import { getPersonHome,getProjectList,saveProductReport } from '/@/api/backend/taskManage/list'




// 基础信息
const isAutomotive = ref('')
const testEndStatus = ref('')

const fullData = reactive({

 
    selectedProject: '', //产品名称 R1M1000170
    selectedNewProject: '', 
    selectedNo: '', //产品编号 R1M1000170
    productVersion :' ',

    originData: [],
    allProjectData: [],
    projectOptions: [],
    productOptions: [],
    allInitProDATA: [],
    currentTasks: [], // 存储当前项目的任务
})

// 核心指标表格数据
const indicatorTableData = reactive([
  {
    productItem: '芯片投入数量：',
    productValue: 0,
    flowItem: '流程总步数：',
    flowValue: '15',  //流程总步数的值在这里
    reworkItem: '生产周期要求：',
    reworkValue: '（自己填写）'
  },
  {
    productItem: '芯片产出数量：',
    productValue: 0,
    flowItem: '周均步数要求：',
    flowValue: 0,
    reworkItem: '日均步数要求：',
    reworkValue: 0
  },
  {
    productItem: '平均良率：',
    productValue: '0',
    flowItem: '总流片步数：',
    flowValue: 0,
    reworkItem: '返工步数/总步数：',
    reworkValue: 0
  },
  {
    productItem: '产出数量：',
    productValue: 0,
    flowItem: '平均批次有效步数（月）：',
    flowValue: '',
    reworkItem: '异常品步数/总步数：',
    reworkValue: 0
  },
  {
    productItem: '报告数量：',
    productValue: 0,
    flowItem: '',
    flowValue: '',
    reworkItem: '异常单数：',
    reworkValue: 0
  },
  {
    productItem: '良率报表： ',
    productValue: '（可滚动） [与下列的 CP测试报告分开]',
    flowItem: '月度折线图',
    flowValue: '',
    reworkItem: '异常列表：',
    reworkValue: '（可滚动）'
  }
])


// 批号3×3表格数据
const batchSubTableData = ref([
  { batchNo: '批号1', cpReport: '', ftReport: '' },
  { batchNo: '批号2', cpReport: '', ftReport: '' },
  { batchNo: '批号3', cpReport: '', ftReport: '' },
  { batchNo: '批号n', cpReport: '', ftReport: '' },
  { batchNo: '批号4', cpReport: '', ftReport: '' },
  { batchNo: '批号5', cpReport: '', ftReport: '' },
  { batchNo: '批号6', cpReport: '', ftReport: '' },
  { batchNo: '批号n', cpReport: '', ftReport: '' }
])

// 异常列表数据
const exceptionListData = ref([
  { exceptionNo: '异常单号1', category: '需要报告', report: '' },
  { exceptionNo: '异常单号2', category: '常规', report: '' },
  { exceptionNo: '异常单号3', category: '常规', report: '' },
  { exceptionNo: '异常单号4', category: '常规', report: '' },
  { exceptionNo: '异常单号5', category: '常规', report: '' },
  { exceptionNo: '异常单号6', category: '需要报告', report: '' },
  { exceptionNo: '异常单号7', category: '需要报告', report: '' },
  { exceptionNo: '异常单号8', category: '需要报告', report: '' }
])

// 工艺试验项目数据
const processTestData = ref([
  { testItem: '试验1', report: '', isEnd: '' },
  { testItem: '试验2', report: '', isEnd: '' },
  { testItem: '试验n', report: '', isEnd: '' }
])

const handleSave = async () => {
    ElMessage.success("操作成功")
}

//初始化方法
const initProductData = async () => { 

   const responseProject = await getProjectList({ 
    page : 1,
    orgId:localStorage.getItem('loginOrgId')?.toString(),
    limit:365 
  })
  // console.log(responseProject.data,"AAA")

            // 更新项目选项，只显示项目名称
        fullData.projectOptions = responseProject.data.map((item) => ({
            value: item.id,  // 
            label: item.taskName, //
        }))


        fullData.allProjectData = responseProject.data
    const response = await getMesProductBasisList({ page : 1,limit:800 })
   
          // 更新项目选项，只显示项目名称
        fullData.productOptions = response.data.map((project) => ({
            value: project.productno,  // 隐士值的产品编号
            label: project.productname, //显示的是产品名称
        }))
    
        fullData.allInitProDATA = response.data

        ElMessage.success("初始化成功")
            fullData.selectedProject = route.query?.productNames  ||  fullData.productOptions[0].value//fullData.projectOptions[0].value
            fullData.productVersion =response.data[0].productversion
            fullData.originData = response.data[0]

            console.log(fullData.originData,"originData")
   
}


// 初始化ECharts折线图
const initCharts = () => {
  // 月度折线图
  const monthlyChartDom = document.getElementById('monthlyChart')
  const monthlyChart = echarts.init(monthlyChartDom)
  monthlyChart.setOption({
    title: { text: '月度平均批次有效步数' },
    xAxis: { type: 'category', data: ['1月', '2月', '3月', '4月', '5月', '6月'] },
    yAxis: { type: 'value' },
    series: [{ name: '有效步数', type: 'line', data: [120, 200, 150, 80, 70, 110] }],
    tooltip: { trigger: 'axis' }
  })

  // 周折线图
  const weeklyChartDom = document.getElementById('weeklyChart')
  const weeklyChart = echarts.init(weeklyChartDom)
  weeklyChart.setOption({
    title: { text: '周平均批次有效步数' },
    xAxis: { type: 'category', data: ['第1周', '第2周', '第3周', '第4周'] },
    yAxis: { type: 'value' },
    series: [{ name: '有效步数', type: 'line', data: [30, 45, 38, 42] }],
    tooltip: { trigger: 'axis' }
  })

  // 日折线图
  const dailyChartDom = document.getElementById('dailyChart')
  const dailyChart = echarts.init(dailyChartDom)
  dailyChart.setOption({
    title: { text: '日平均批次有效步数' },
    xAxis: { type: 'category', data: ['周一', '周二', '周三', '周四', '周五'] },
    yAxis: { type: 'value' },
    series: [{ name: '有效步数', type: 'line', data: [8, 10, 7, 9, 11] }],
    tooltip: { trigger: 'axis' }
  })

  // 自适应窗口大小
  window.addEventListener('resize', () => {
    monthlyChart.resize()
    weeklyChart.resize()
    dailyChart.resize()
  })
}

const handleProjectChange = (value) => {
    console.log(fullData.allProjectData,value,"changes ")
    ElMessage.success("切换项目成功")
  

     const getOne = fullData.allProjectData.find( item=> item.id = value)
    fullData.selectedProject= getOne.productNames 


        fullData.originData = getOne
        fullData.originData.productno = "111"
        fullData.originData.productversion = "2222"
    console.log(getOne ,"AAA")
    // initProDashboard()
  
}
// 
const handleProductChange = (value) => {
    console.log(value,"changes ")
    // ElMessage.success("切换产品名称成功")
  
     const getOne = fullData.allInitProDATA.find( item=> item.productno = value)
    //  console.log(getOne ,"get it ?")
    initProDashboard()
  
}

// 组件挂载后初始化图表
onMounted(() => {
  initCharts()
  initProductData()
  initProDashboard()
    // await initProductData()
        
        
})

const initProDashboard = () =>{
    getPersonHome({productNos:fullData.selectedProject}).then((res) =>{
              console.log(res ,"vvv测试测试 ")

            if(res.code === 200){
              //  chipInputQuantity.value = toDayResponse.data.chipInputQuantity
              // 
            indicatorTableData[0].productValue =   res.data.chipInputQuantity
            indicatorTableData[0].flowValue =   res.data.totalProcessSteps //流程总步数

            indicatorTableData[1].productValue =   res.data.chipOutputQuantity

            // 周均  || 日均 步数 都更总流片步数一样的？
            indicatorTableData[1].flowValue =   res.data.totalTapeoutSteps
            indicatorTableData[1].reworkValue =   res.data.totalTapeoutSteps

            
            indicatorTableData[2].flowValue =   res.data.totalTapeoutSteps          // 总流片步数 TotalTapeoutSteps
            indicatorTableData[4].reworkValue = res.data.abnomalSingular  //异常单数
          
            }
            else{
              indicatorTableData[0].productValue =  0
              indicatorTableData[0].flowValue =  0
              indicatorTableData[1].productValue =  0
              indicatorTableData[1].flowValue =   0
              indicatorTableData[1].reworkValue =   0
              indicatorTableData[2].flowValue =   0
              indicatorTableData[4].reworkValue = 0
              ElMessage.error(res.message)
            }
            })
            .catch((err =>{
               indicatorTableData[0].productValue =  0
              indicatorTableData[0].flowValue =  0
              indicatorTableData[1].productValue =  0
              indicatorTableData[1].flowValue =   0
              indicatorTableData[1].reworkValue =   0
              indicatorTableData[2].flowValue =   0
              indicatorTableData[4].reworkValue = 0
                 
              console.log(err,"enter catch ")
            }))
          }

// 查看报告方法
const viewReport = () => {
  ElMessage.info('报告展示功能待实现')
}
</script>

<style scoped>
.product-dashboard-container {
  padding: 20px;
  background: #fff;
}

/* 顶部基础信息行样式 */
.top-row {
  display: flex;
  margin-bottom: 4px;
}

.cell {
  border: 1px solid #dcdfe6;
  padding: 8px;
  display: flex;
  align-items: center;
}

.cell-label {
  background: #f0f0f0;
  font-weight: bold;
  width: 120px;
  flex-shrink: 0;
}

.cell-input {
  flex: 1;
  background: #fff;
}

.cell-select {
  flex: 1;
  background: #fff;
}

/* 阶段标题行样式 */
.stage-row {
  display: flex;
  margin: 10px 0;
}

.stage-cell {
  flex: 1;
  padding: 8px;
  text-align: center;
  font-weight: bold;
  color: #fff;
  border: 1px solid #dcdfe6;
}

/* 主表格 + 下方三列布局 */
.main-table-wrapper {
  background: #f9f9f9;
  padding: 15px;
  border-radius: 4px;
}

.bottom-section {
  display: flex;
  margin-top: 10px;
  gap: 0; /* 三列无缝衔接，对齐主表格 */
}

.bottom-col {
  border: 1px solid #dcdfe6;
  border-top: none;
}

/* 流片情况-折线图区域样式 */
.chart-col {
  padding: 8px;
}

/* 标题+空白单元格行 */
.chart-title-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 4px 0;
  border-bottom: 1px solid #e6e6e6;
}

/* 空白单元格（仅样式占位） */
.empty-cell {
  width: 80px;
  height: 24px;
  border: 1px solid #e6e6e6;
  background: #fff;
}

/* ECharts图表容器（大号） */
.chart-container {
  width: 100%;
  height: 200px; /* 大号图表高度，可按需调整 */
  margin: 10px 0;
}

.table-section {
  background: #f9f9f9;
  padding: 15px;
  border-radius: 4px;
}

.table-section h3 {
  margin: 0 0 10px 0;
  color: #333;
}

:deep(.el-table) {
  --el-table-header-text-color: #000;
  --el-table-row-hover-bg-color: #f8f9fa;
}

:deep(.el-table__cell) {
  padding: 4px 0;
}
</style>