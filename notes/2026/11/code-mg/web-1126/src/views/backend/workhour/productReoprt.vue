<template>
  <div class="product-dashboard-container">
    <!-- 顶部操作栏：新增保存按钮 -->
    <div class="top-operation-bar">
      <el-button size="small" type="primary" @click="saveFormData">保存</el-button>

      <el-button size="small" type="primary" @click="handleReload">刷新</el-button>
    </div>

    <!-- 顶部基础信息行 -->
    <div class="top-form-card">
      <div class="form-row">
        <div class="form-item">
          <label class="form-label">项目名称：</label> <!-- 新增项目名称下拉 -->
          <el-select
                            v-model="fullData.selectedNewProject"
                            filterable
                            clearable
                        size="small"
                            placeholder="请选择项目"
              
                              @change="handleProjectChange"
                      
                        >
                            <el-option v-for="item in fullData.projectOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
        </div>
        <div class="form-item">
          <label class="form-label">产品名称：</label>
          <!-- <el-select v-model="productName" placeholder="请选择产品名称" size="small" class="form-control">
            <el-option label="产品A" value="productA" />
            <el-option label="产品B" value="productB" />
            <el-option label="产品C" value="productC" />
            <el-option label="产品D" value="productD" />
          </el-select> -->
            <el-input 
            v-model="productName" 
            placeholder="产品名称" 
            size="small" 
            class="form-control"
            readonly
          />
        </div>
        <div class="form-item">
          <label class="form-label">产品型号：</label>
          <!-- <el-select v-model="productModel" placeholder="请选择产品型号" size="small" class="form-control">
            <el-option label="型号A-01" value="modelA01" />
            <el-option label="型号A-02" value="modelA02" />
            <el-option label="型号B-01" value="modelB01" />
            <el-option label="型号C-01" value="modelC01" />
          </el-select> -->
            <el-input 
            v-model="productModel" 
            placeholder="产品型号" 
            size="small" 
            class="form-control"
            readonly
          />
        </div>
        <div class="form-item"> <!-- 新增产品版本只读字段 -->
          <label class="form-label">产品版本：</label>
          <el-input 
            v-model="productVersion" 
            placeholder="产品版本" 
            size="small" 
            class="form-control"
            readonly
          />
        </div>
        <div class="form-item">
          <label class="form-label">项目指标：</label>
          <el-input 
            v-model="projectTarget" 
            placeholder="请输入项目指标" 
            size="small" 
            class="form-control"
          />
        </div>
      </div>
      <div class="form-row">
        <div class="form-item">
          <label class="form-label">样件时间要求：</label>
          <el-date-picker
            v-model="sampleTime"
            type="datetime"
            placeholder="请选择样件时间"
            size="small"
            class="form-control"
            value-format="YYYY-MM-DD HH:mm:ss"
          />
        </div>
        <div class="form-item">
          <label class="form-label">量产时间要求：</label>
          <el-date-picker
            v-model="massProdTime"
            type="datetime"
            placeholder="请选择量产时间"
            size="small"
            class="form-control"
            value-format="YYYY-MM-DD HH:mm:ss"
          />
        </div>
        <div class="form-item">
          <label class="form-label">是否车规：</label>
          <el-select v-model="IsAutomotiveStandard" placeholder="请选择" size="small" class="form-control">
            <el-option label="是" value="是" />
            <el-option label="否" value="否" />
          </el-select>
        </div>
      </div>
    </div>

    <!-- 阶段标题行 -->
    <div class="stage-card">
      <div class="stage-label">所处阶段：</div>
      <div class="stage-items">
        <div class="stage-item">一</div>
        <div class="stage-item">二</div>
        <div class="stage-item">三</div>
        <div class="stage-item">四</div>
      </div>
    </div>

    <!-- 指标主表格 -->
    <div class="main-card">
      <div class="card-header">
        <span class="card-title">核心指标</span>
        <!-- 测试按钮：演示动态修改指标数据 -->
        <!-- <el-button size="small" type="primary" @click="updateIndicatorData">修改指标数据</el-button> -->
      </div>
      <div class="card-body">
        <!-- 重构指标表格：响应式数据绑定 -->
        <div class="indicator-grid">
          <!-- 第一列：产品达成率 -->
          <div class="indicator-column">
            <div class="column-header">产品达成率</div>
            <div class="indicator-row" v-for="(item, index) in indicatorData.product" :key="index">
              <span class="indicator-label">{{ item.label }}</span>
              <span class="indicator-value">{{ item.value }}</span>
            </div>
          </div>

          <!-- 第二列：流片情况 -->
          <div class="indicator-column">
            <div class="column-header">流片情况</div>
            <div class="indicator-row" v-for="(item, index) in indicatorData.flow" :key="index">
              <span class="indicator-label">{{ item.label }}</span>
              <span class="indicator-value">{{ item.value }}</span>
            </div>
          </div>

        <!-- 第三列：返工率 -->
        <div class="indicator-column">
          <div class="column-header">返工率</div>
          <!-- ========== 新增：生产周期要求输入框 ========== -->
          <div class="indicator-row">
            <span class="indicator-label">生产周期要求（单位：周）</span>
            <el-input 
              v-model="productionCycle" 
              size="mini" 
              type="number"
              min ="0"
              placeholder="请输入生产周期要求"
              style="width:140px"
            />
          </div>
          <!-- 再循环渲染剩下 rework 数组 -->
          <div class="indicator-row" v-for="(item, index) in indicatorData.rework" :key="index">
            <span class="indicator-label">{{ item.label }}</span>
            <span class="indicator-value">{{ item.value }}</span>
          </div>
        </div>
        </div>


        <!-- 第一组子表格：良率报表 + 异常列表 -->
        <div class="sub-table-group first-group">
          <div class="sub-table-card">
            <div class="sub-card-header">
              <span class="sub-card-title">良率报表</span>
            </div>
            <el-table
              :data="batchTestData"
              border
              size="mini"
              class="sub-table"
              :header-cell-style="{ background: '#f8f9fa', color: '#495057' }"
            >
              <el-table-column prop="batchNo" label="批号" align="center" />
              <el-table-column prop="testName" label="良率" align="center" />
            </el-table>
          </div>
          <div class="sub-table-card">
            <div class="sub-card-header">
              <span class="sub-card-title">异常列表</span>
            </div>
            <el-table
              :data="exceptionListData.slice(0, 5)"
              border
              size="mini"
              class="sub-table"
              :header-cell-style="{ background: '#f8f9fa', color: '#495057' }"
            >
              <el-table-column prop="exceptionNo" label="异常单号" align="center" />
              <el-table-column prop="category" label="分类" align="center" />
              <el-table-column prop="report" label="报告" align="center">
                <template #default="scope">
                  <el-button
                    v-if="scope.row.category === '需要报告'"
                    type="primary"
                    size="small"
                    @click="viewReport"
                    plain
                  >
                    报告展示
                  </el-button>
                  <span v-else class="no-report">-</span>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </div>

        <!-- 第二组子表格：批号表 + 折线图 + 异常列表 -->
        <div class="sub-table-group second-group">
          <div class="sub-table-card batch-report-card">
            <div class="sub-card-header">
              <span class="sub-card-title">批号测试报告</span>
            </div>
            <el-table
              :data="batchSubTableData"
              border
              size="mini"
              class="sub-table"
              :header-cell-style="{ background: '#f8f9fa', color: '#495057' }"
            >
              <el-table-column prop="batchNo" label="批号" align="center" />
              <el-table-column prop="cpReport" label="CP测试报告" align="center">
                <template #default>
                  <el-button type="primary" size="small" @click="viewReport" plain>报告展示</el-button>
                </template>
              </el-table-column>
              <el-table-column prop="ftReport" label="FT测试报告" align="center">
                <template #default>
                  <el-button type="primary" size="small" @click="viewReport" plain>报告展示</el-button>
                </template>
              </el-table-column>
            </el-table>
          </div>

          <div class="chart-card-container">
            <!-- 平均批次有效步数(月) -->
            <div class="chart-card">
              <div class="chart-title">平均批次有效步数（月）</div>
              <div id="monthlyChart" class="chart-container"></div>
            </div>
            <!-- 平均批次有效步数(周) -->
            <div class="chart-card">
              <div class="chart-title">平均批次有效步数（周）</div>
              <div id="weeklyChart" class="chart-container"></div>
            </div>
            <!-- 平均批次有效步数(日) -->
            <div class="chart-card">
              <div class="chart-title">平均批次有效步数（日）</div>
              <div id="dailyChart" class="chart-container"></div>
            </div>
          </div>

          <div class="sub-table-card exception-list-card">
            <div class="sub-card-header">
              <span class="sub-card-title">异常列表（详情）</span>
            </div>
            <el-table
              :data="exceptionListData"
              border
              size="mini"
              class="sub-table"
              :header-cell-style="{ background: '#f8f9fa', color: '#495057' }"
            >
              <el-table-column prop="exceptionNo" label="异常单号" align="center" />
              <el-table-column prop="category" label="分类" align="center" />
              <el-table-column prop="report" label="报告" align="center">
                <template #default="scope">
                  <el-button
                    v-if="scope.row.category === '需要报告'"
                    type="primary"
                    size="small"
                    @click="viewReport"
                    plain
                  >
                    报告展示
                  </el-button>
                  <span v-else class="no-report">-</span>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </div>
      </div>
    </div>

    <!-- 工艺试验项目表格 -->
    <div class="main-card">
      <div class="card-header">
        <span class="card-title">工艺试验项目</span>
      </div>
      <div class="card-body">
        <el-table
          :data="processTestData"
          border
          size="small"
          class="process-table"
          :header-cell-style="{ background: '#f8f9fa', color: '#495057', fontWeight: '600' }"
        >
          <el-table-column prop="testItem" label="工艺试验项目" align="center" min-width="180" />
          <el-table-column label="试验参数1" align="center" width="150" />
          <el-table-column label="试验参数2" align="center" width="150" />
          <el-table-column label="试验参数3" align="center" width="150" />
          <el-table-column label="试验参数4" align="center" width="150" />
          <el-table-column label="试验参数5" align="center" width="150" />
          <el-table-column prop="report" label="报告" align="center" width="120">
            <template #default>
              <el-button type="primary" size="small" @click="viewReport" plain>报告展示</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="isEnd" label="是否结束" align="center" width="120">
            <template #default>
              <el-select v-model="testEndStatus" placeholder="请选择" size="small" style="width: 100px">
                <el-option label="是" value="是" />
                <el-option label="否" value="否" />
              </el-select>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onUnmounted, nextTick, watch } from 'vue'
import { ElMessage } from 'element-plus'
import * as echarts from 'echarts'
import { getMesProductBasisList } from '/@/api/backend/user/group'
// saveProductReport 保存接口 （项目维度 扩展的数据逻辑）
import { getPersonHome,getProjectList,saveProductReport ,getProductReportById} from '/@/api/backend/taskManage/list'

import { useRoute } from 'vue-router'
const route = useRoute()

// 基础信息 - 表单字段
const projectName = ref('') // 新增：项目名称
const projectId = ref('') 
const productName = ref('') // 产品名称
const productModel = ref('') // 产品型号
const productVersion = ref('') // 新增：产品版本（只读）
const projectTarget = ref('') // 项目指标
const sampleTime = ref('') // 样件时间要求
const massProdTime = ref('') // 量产时间要求
const IsAutomotiveStandard = ref('') // 是否车规
const testEndStatus = ref('') // 试验是否结束

// 👉 新增变量 生产周期要求
const productionCycle = ref(0)
 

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

// 组件挂载后初始化图表
onMounted(() => {
  // initCharts()
  initProductData()
  // initProDashboard()

    // await initProductData()
                  console.log(indicatorData,"fffffHow to user?")
  })

const initProDashboard = () =>{
    getPersonHome({productNos:fullData.selectedProject}).then((res) =>{
              console.log(res ,"vvv测试测试 ")

            if(res.code === 200){
          
              console.log(indicatorData,"How to user?")
              console.log(indicatorData.product[0],"AAHow to user?")
                indicatorData.product[0].value = res.data.chipInputQuantity  //芯片投入数量： 
            indicatorData.product[1].value = res.data.chipOutputQuantity  //芯片产出数量

            // indicatorTableData[0].productValue =   
            indicatorData.flow[0].value =  res.data.totalProcessSteps //流程总步数


            indicatorData.flow[2].value =   res.data.totalTapeoutSteps

            // // 周均  || 日均 步数 都更总流片步数一样的？

            indicatorData.rework[1].value =res.data.totalTapeoutSteps  

            indicatorData.rework[4].value =res.data.abnomalSingular  //异常单数

          
            }
            else{
              // indicatorTableData[0].productValue =  0
              // indicatorTableData[0].flowValue =  0
              // indicatorTableData[1].productValue =  0
              // indicatorTableData[1].flowValue =   0
              // indicatorTableData[1].reworkValue =   0
              // indicatorTableData[2].flowValue =   0
              // indicatorTableData[4].reworkValue = 0
              ElMessage.error(res.message)
            }
            })
            .catch((err =>{
              //  indicatorTableData[0].productValue =  0
              // indicatorTableData[0].flowValue =  0
              // indicatorTableData[1].productValue =  0
              // indicatorTableData[1].flowValue =   0
              // indicatorTableData[1].reworkValue =   0
              // indicatorTableData[2].flowValue =   0
              // indicatorTableData[4].reworkValue = 0
                 
              console.log(err,"enter catch ")
            }))
          }
// 监听产品型号变化，自动设置对应版本（演示响应式设置数据）
watch(productModel, (newVal) => {
  switch(newVal) {
    case 'modelA01':
      productVersion.value = 'V1.0.0'
      break
    case 'modelA02':
      productVersion.value = 'V1.1.0'
      break
    case 'modelB01':
      productVersion.value = 'V2.0.1'
      break
    case 'modelC01':
      productVersion.value = 'V3.2.0'
      break
    default:
      productVersion.value = ''
  }
})

const handleProjectChange = async (value) => {
  
    console.log( value ,"changes ")
    ElMessage.success("切换项目成功")
  

    // console.log(fullData.allProjectData,"GGGGG")
    const getOne = fullData.allProjectData.find( item=> item.id == value)

    if(getOne.productNames == '' || getOne.productNames  == null){
        ElMessage.info("未配置MES产品型号")
        clearFormData()
    }
    else{
        projectId.value = value
          productName.value = getOne.productNames 
        productModel.value = getOne.productNos 
         const response = await getMesProductBasisList({ page : 1,limit:10,key:productName.value  })

         const lecture_Response = await getProductReportById({projectId : projectId.value})

         if(lecture_Response.code === 200){
          if(lecture_Response.data.length === 0){
                    clearFormData()
          }else{
             projectTarget.value = lecture_Response.data[0].projectGoal 
            sampleTime.value = lecture_Response.data[0].sampleTime 
              productionCycle.value = lecture_Response.data[0].productionCycle 
            massProdTime.value = lecture_Response.data[0].massProductionTime 
            IsAutomotiveStandard.value = lecture_Response.data[0].isAutomotiveStandard 
          }
         
         }
        console.log(lecture_Response ,"AAA")

        if(response.data.length > 0){
          productVersion.value = response.data[0].productversion
        }else{
           ElMessage.error("获取MES产品版本接口请求失败")
        }

       fullData.selectedProject = getOne.productNos 
      
        console.log(response.data[0].productversion ,"AAA")
        initProDashboard()
    }

  
}

const clearFormData = () =>{
          projectTarget.value  =''
        sampleTime.value  =''
        // projectId.value  =''
        productionCycle.value = 0
        massProdTime.value  =''
        IsAutomotiveStandard.value  =''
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
        // fullData.productOptions = response.data.map((project) => ({
        //     value: project.productno,  // 隐士值的产品编号
        //     label: project.productname, //显示的是产品名称
        // }))
    
        fullData.allInitProDATA = response.data

        ElMessage.success("初始化成功")
            fullData.selectedProject = route.query?.productNames  //||  fullData.productOptions[0].value
            // fullData.productVersion =response.data[0].productversion
            fullData.originData = response.data[0]

            console.log(fullData.originData,"originData")
   
}


// 新增：保存表单数据方法
const saveFormData = async () => {
  // 收集表单数据
  const formData = {
    projectId : projectId.value,
    // projectName: projectName.value,
    // productName: productName.value,
    // productModel: productModel.value,
    // productVersion: productVersion.value,
    
    projectGoal: projectTarget.value,//项目指标
    sampleTime: sampleTime.value,// SampleTime
    massProductionTime: massProdTime.value, // MassProductionTime
    isAutomotiveStandard: IsAutomotiveStandard.value ,

    productionCycle:productionCycle.value
  }
  
  // 简单校验
  if (!projectId.value) {
    return ElMessage.warning('请选择项目名称')
  }
  
  // 模拟接口提交

   const t = await saveProductReport(formData)
  // setTimeout(() => {
  if(t.code === 200){

  }
    ElMessage.success('保存成功！')
  //   console.log('保存的表单数据：', formData)
  // }, 500)
}

const handleReload = () => {
  
  ElMessage.success("刷新成功")
  initCharts()

}

// 核心指标数据：改为响应式数据，支持动态修改
const indicatorData = reactive({
  product: [
    { label: '芯片投入数量：', value: '0' },
    { label: '芯片产出数量：', value: '0' },
    { label: '平均良率：', value: '0%' },
    { label: '产出数量：', value: '0' },
    { label: '报告数量：', value: '0' }
  ],
  flow: [
    { label: '流程总步数：', value: '0' },
    { label: '周均步数要求：', value: '0' },
    { label: '总流片步数：', value: '0' },
    { label: '平均批次有效步数（月）：', value: '0' }
  ],
  rework: [
    // 原来 { label: '生产周期要求：', value: '0' }, 现在不再用这个value，改为独立input变量 productionCycle
    { label: '日均步数要求：', value: '0' },
    { label: '返工步数/总步数：', value: '0' },
    { label: '异常品步数/总步数：', value: '0' },
    { label: '异常单数：', value: '0' }
  ]
})

// 测试方法：演示动态修改响应式指标数据
const updateIndicatorData = () => {
  // 模拟从接口获取新数据后更新
  indicatorData.product[2].value = '98%' // 修改平均良率
  indicatorData.flow[0].value = '28'     // 修改流程总步数
  indicatorData.rework[4].value = '1'    // 修改异常单数
  ElMessage.success('核心指标数据已更新！')
}

// 批号表格数据
const batchTestData = ref([
  { batchNo: '批号1', testName: '95%' },
  { batchNo: '批号2', testName: '96%' },
  { batchNo: '批号3', testName: '97%' },
  { batchNo: '批号4', testName: '94%' },
  { batchNo: '批号5', testName: '98%' },
])

// 批号测试报告数据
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

// 存储图表实例，方便销毁
let charts = {
  monthlyChart: null,
  weeklyChart: null,
  dailyChart: null
}

// 初始化ECharts折线图
const initCharts = () => {
  // 月度折线图
  const monthlyChartDom = document.getElementById('monthlyChart')
  if (monthlyChartDom) {
    charts.monthlyChart = echarts.init(monthlyChartDom)
    charts.monthlyChart.setOption({
      title: { text: '', left: 'center' },
      grid: { top: 20, right: 10, bottom: 30, left: 30 },
      xAxis: { type: 'category', data: ['1月', '2月', '3月', '4月', '5月', '6月'] },
      yAxis: { type: 'value', name: '步数' },
      series: [{
        name: '有效步数',
        type: 'line',
        data: [120, 200, 150, 80, 70, 110],
        smooth: true,
        itemStyle: { color: '#409eff' },
        lineStyle: { width: 2 }
      }],
      tooltip: { trigger: 'axis' },
      legend: { show: false }
    })
  }

  // 周折线图
  const weeklyChartDom = document.getElementById('weeklyChart')
  if (weeklyChartDom) {
    charts.weeklyChart = echarts.init(weeklyChartDom)
    charts.weeklyChart.setOption({
      title: { text: '', left: 'center' },
      grid: { top: 20, right: 10, bottom: 30, left: 30 },
      xAxis: { type: 'category', data: ['第1周', '第2周', '第3周', '第4周'] },
      yAxis: { type: 'value', name: '步数' },
      series: [{
        name: '有效步数',
        type: 'line',
        data: [30, 45, 38, 42],
        smooth: true,
        itemStyle: { color: '#67c23a' },
        lineStyle: { width: 2 }
      }],
      tooltip: { trigger: 'axis' },
      legend: { show: false }
    })
  }

  // 日折线图
  const dailyChartDom = document.getElementById('dailyChart')
  if (dailyChartDom) {
    charts.dailyChart = echarts.init(dailyChartDom)
    charts.dailyChart.setOption({
      title: { text: '', left: 'center' },
      grid: { top: 20, right: 10, bottom: 30, left: 30 },
      xAxis: { type: 'category', data: ['周一', '周二', '周三', '周四', '周五'] },
      yAxis: { type: 'value', name: '步数' },
      series: [{
        name: '有效步数',
        type: 'line',
        data: [8, 10, 7, 9, 11],
        smooth: true,
        itemStyle: { color: '#e6a23c' },
        lineStyle: { width: 2 }
      }],
      tooltip: { trigger: 'axis' },
      legend: { show: false }
    })
  }

  // 自适应窗口大小
  const resizeHandler = () => {
    Object.values(charts).forEach(chart => chart && chart.resize())
  }
  window.addEventListener('resize', resizeHandler)

  // 组件卸载时移除监听
  onUnmounted(() => {
    window.removeEventListener('resize', resizeHandler)
    // 销毁图表实例
    Object.values(charts).forEach(chart => chart && chart.dispose())
  })
}

// 组件挂载后初始化图表
onMounted(() => {
  nextTick(() => {
    initCharts()
  })
})

// 查看报告方法
const viewReport = () => {
  ElMessage.info('报告展示功能待实现')
}
</script>

<style scoped>
.product-dashboard-container {
  padding: 24px;
  background: #f5f7fa;
  min-height: 100vh;
  gap: 16px;
  display: flex;
  flex-direction: column;
}

/* 新增：顶部操作栏样式 */
.top-operation-bar {
  display: flex;
  justify-content: flex-start;
  margin-bottom: 8px;
}

/* 顶部表单卡片 */
.top-form-card {
  background: #ffffff;
  border-radius: 8px;
  padding: 20px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
}

.form-row {
  display: flex;
  gap: 20px;
  margin-bottom: 16px;
  flex-wrap: wrap;
}

.form-row:last-child {
  margin-bottom: 0;
}

.form-item {
  display: flex;
  flex-direction: column;
  gap: 6px;
  flex: 1;
  min-width: 200px;
}

.form-label {
  font-size: 14px;
  color: #495057;
  font-weight: 600;
}

.form-control {
  width: 100%;
}

/* 阶段卡片 */
.stage-card {
  background: #ffffff;
  border-radius: 8px;
  padding: 16px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
  display: flex;
  align-items: center;
}

.stage-label {
  font-size: 14px;
  color: #495057;
  font-weight: 600;
  margin-right: 16px;
  min-width: 80px;
}

.stage-items {
  display: flex;
  gap: 8px;
  flex: 1;
}

.stage-item {
  flex: 1;
  text-align: center;
  padding: 12px 0;
  border-radius: 6px;
  color: #ffffff;
  font-weight: 600;
}

.stage-item:nth-child(1) { background: #ff9900; }
.stage-item:nth-child(2) { background: #66cc33; }
.stage-item:nth-child(3) { background: #0099ff; }
.stage-item:nth-child(4) { background: #9966cc; }

/* 主卡片样式 */
.main-card {
  background: #ffffff;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
  overflow: hidden;
}

.card-header {
  padding: 16px 20px;
  border-bottom: 1px solid #e9ecef;
  background: #f8f9fa;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-title {
  font-size: 16px;
  color: #333;
  font-weight: 600;
}

.card-body {
  padding: 20px;
}

/* 重构后的指标网格 */
.indicator-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
  margin-bottom: 24px;
}

.indicator-column {
  background: #f8f9fa;
  border-radius: 6px;
  padding: 16px;
}

.column-header {
  font-size: 15px;
  color: #333;
  font-weight: 600;
  padding-bottom: 12px;
  border-bottom: 1px solid #e9ecef;
  margin-bottom: 12px;
  text-align: center;
}

.indicator-row {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  border-bottom: 1px dashed #f0f0f0;
}

.indicator-row:last-child {
  border-bottom: none;
}

.indicator-label {
  color: #495057;
  font-size: 14px;
}

.indicator-value {
  color: #333;
  font-weight: 500;
}

/* 子表格组样式 */
.sub-table-group {
  display: flex;
  gap: 20px;
  margin-bottom: 24px;
  width: 100%;
}

.sub-table-group.first-group {
  flex-direction: row;
}

.sub-table-group.second-group {
  flex-direction: row;
  align-items: stretch;
}

.sub-table-card {
  flex: 1;
  background: #f8f9fa;
  border-radius: 6px;
  overflow: hidden;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
}

.sub-card-header {
  padding: 12px 16px;
  background: #e9ecef;
  border-bottom: 1px solid #dee2e6;
}

.sub-card-title {
  font-size: 14px;
  color: #495057;
  font-weight: 600;
}

.sub-table {
  width: 100%;
  height: 100%;
}

/* 图表容器样式 */
.chart-card-container {
  flex: 1.5;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.chart-card {
  flex: 1;
  background: #f8f9fa;
  border-radius: 6px;
  padding: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
  display: flex;
  flex-direction: column;
}

.chart-title {
  font-size: 14px;
  color: #495057;
  font-weight: 600;
  margin-bottom: 8px;
  text-align: center;
}

.chart-container {
  flex: 1;
  width: 100%;
  min-height: 160px;
}

/* 工艺试验表格 */
.process-table {
  width: 100%;
}

/* 自定义样式覆盖 */
:deep(.el-table) {
  --el-table-header-text-color: #495057;
  --el-table-row-hover-bg-color: #f8f9fa;
  --el-table-border-color: #e9ecef;
}

:deep(.el-table__cell) {
  padding: 8px 0;
}

:deep(.el-table th) {
  background: #f8f9fa !important;
}

:deep(.el-select) {
  --el-select-input-focus-border-color: #409eff;
}

:deep(.el-button--primary) {
  --el-button-text-color: #409eff;
  --el-button-bg-color: #ffffff;
  --el-button-border-color: #409eff;
}

:deep(.el-button--primary:hover) {
  --el-button-hover-text-color: #ffffff;
  --el-button-hover-bg-color: #409eff;
  --el-button-hover-border-color: #409eff;
}

/* 新增：只读输入框样式 */
:deep(.el-input.is-readonly) {
  --el-input-bg-color: #f5f7fa;
  --el-input-border-color: #e9ecef;
  color: #666;
}

.no-report {
  color: #999;
}

/* 响应式适配 */
@media (max-width: 1200px) {
  .indicator-grid {
    grid-template-columns: 1fr;
  }

  .sub-table-group {
    flex-direction: column;
  }

  .sub-table-group.second-group {
    flex-direction: column;
  }

  .chart-card-container {
    height: 500px;
  }
}

@media (max-width: 768px) {
  .form-row {
    flex-direction: column;
    gap: 16px;
  }

  .stage-items {
    flex-direction: column;
    gap: 8px;
  }
}
</style>