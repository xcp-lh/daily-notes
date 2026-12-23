<template>
  <div class="custom-grid">
    <!-- 第1列：指标（跨行11行）- 适配新增的折线图/键值对行 -->
    <div class="cell header" style="grid-row: 1 / span 11">指标</div>

    <!-- 第1行：三大模块的表头（各跨2列） -->
    <div class="cell header" style="grid-column: 2 / span 2">产品达成率</div>
    <div class="cell header" style="grid-column: 4 / span 2">流片情况</div>
    <div class="cell header" style="grid-column: 6 / span 2">返工率</div>

    <!-- 第2行：键值对 -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key">芯片投入数量（个人）：</span>
      <span class="value">{{ chipInputQuantity }}</span>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key">流程总步数：</span>
      <span class="value">0</span>
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key">生产周期要求：</span>
      <span class="value">0</span>
    </div>

    <!-- 第3行：键值对 -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key">芯片产出数量（个人）：</span>
      <span class="value">0</span>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key">周均步数要求：</span>
      <span class="value">6</span>
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key">日均步数要求：</span>
      <span class="value">8</span>
    </div>

    <!-- 第4行：键值对 -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key">平均良率（个人）：</span>
      <span class="value">0</span>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key">总流片步数（个人）：</span>
      <span class="value">0</span>
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key">返工步数/总步数：</span>
      <span class="value">0</span>
    </div>

    <!-- 第5行：键值对 -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key">产出数量（个人）：</span>
      <span class="value">0</span>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key">总批次有效步数（个人-月）：</span>
      <span class="value">0</span>
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key">异常品步数/总步数：</span>
      <span class="value">0</span>
    </div>

    <!-- 第6行：键值对 -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key">报告数量：</span>
      <span class="value">0</span>
    </div>
    <!-- 流片情况：月度折线图（占整行高度） -->
    <div class="cell kv chart-placeholder" style="grid-row: 6 / span 1; grid-column: 4 / span 2">
      月度折线图
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <div class="multi-kv">
        <div class="kv-item">
          <span class="key">异常单数：</span>
          <span class="value">0</span>
        </div>
        <div class="kv-item">
          <span class="key">报告数量：</span>
          <span class="value">0</span>
        </div>
      </div>
    </div>

    <!-- 第7行：流片情况新增 - 平均批次有效步数（个人-周） -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key">良率报表：</span>
      <span class="value"></span>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key">平均批次有效步数（个人-周）：</span>
      <span class="value"></span>
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key">异常列表：</span>
      <span class="value"></span>
    </div>

    <!-- 第8行：流片情况新增 - 周折线图（大空间） -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>
    <div class="cell kv chart-placeholder" style="grid-row: 8 / span 1; grid-column: 4 / span 2">
      周折线图
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>

    <!-- 第9行：流片情况新增 - 平均批次有效步数（个人-日） -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key">平均批次有效步数（个人-日）：</span>
      <span class="value"></span>
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>

    <!-- 第10行：流片情况新增 - 日折线图（大空间） -->
    <div class="cell kv" style="grid-column: 2 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>
    <div class="cell kv chart-placeholder" style="grid-row: 10 / span 1; grid-column: 4 / span 2">
      日折线图
    </div>
    <div class="cell kv" style="grid-column: 6 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>

    <!-- 第11行：动态数据行 -->
    <div class="cell" style="grid-column: 2 / span 2">
      <!-- 产品达成率：3列N行动态表格 -->
      <div class="dynamic-table">
        <table>
          <thead>
            <tr>
              <th>批号</th>
              <th>CP测试报告</th>
              <th>FT测试报告</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(item, index) in productTableData" :key="index">
              <td>{{ item.batchNo }}</td>
              <td>{{ item.cpReport }}</td>
              <td>{{ item.ftReport }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
    <div class="cell kv" style="grid-column: 4 / span 2">
      <span class="key"></span>
      <span class="value"></span>
    </div>
    <div class="cell" style="grid-column: 6 / span 2">
      <!-- 返工率：3列N行动态表格 -->
      <div class="dynamic-table">
        <table>
          <thead>
            <tr>
              <th>异常单号</th>
              <th>分类</th>
              <th>报告</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(item, index) in reworkTableData" :key="index">
              <td>{{ item.abnormalNo }}</td>
              <td>{{ item.category }}</td>
              <td>{{ item.report }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref,onMounted } from 'vue'

import { getPersonHome } from '/@/api/backend/taskManage/list'

import { getMesProductBasisList } from '/@/api/backend/user/group'


// 产品达成率动态表格静态数据（后期替换为API请求）
const productTableData = ref([
  { batchNo: 'B20260301', cpReport: '完成', ftReport: '待完成' },
  { batchNo: 'B20260302', cpReport: '待完成', ftReport: '待完成' },
  { batchNo: 'B20260303', cpReport: '完成', ftReport: '完成' }
])

// 流片情况静态数据（后期替换为API请求）
const tapeoutAvgData = ref('45.6')
const chipInputQuantity = ref(0)

// 返工率动态表格静态数据（后期替换为API请求）
const reworkTableData = ref([
  { abnormalNo: 'E20260301', category: '工艺问题', report: '异常报告01.pdf' },
  { abnormalNo: 'E20260302', category: '检测问题', report: '异常报告02.pdf' },
  { abnormalNo: 'E20260303', category: '物料问题', report: '异常报告03.pdf' }
])

onMounted(async()=>{

        // await initProductData()
        const toDayResponse = await getPersonHome({})
        console.log(toDayResponse ,"测试测试 ")

        if(toDayResponse.code === 200){
           chipInputQuantity.value = toDayResponse.data.chipInputQuantity
        }
        
})


//初始化方法
const initProductData = async () => { 
    const response = await getMesProductBasisList({ page : 1,limit:800 })
   
    console.log(response ," read Data ")
    tableData.datas = response.data
    pagaOptions.total = response.count
    // setSelectTable() // 回显勾选状态
   
}


// ECharts集成预留代码（支持月度/周/日三个折线图）
// import * as echarts from 'echarts'
// import { onMounted } from 'vue'
// const monthChartRef = ref(null)
// const weekChartRef = ref(null)
// const dayChartRef = ref(null)

// onMounted(() => {
//   // 初始化月度折线图
//   if (monthChartRef.value) {
//     const monthChart = echarts.init(monthChartRef.value)
//     monthChart.setOption({
//       xAxis: { type: 'category', data: ['1月', '2月', '3月'] },
//       yAxis: { type: 'value' },
//       series: [{ type: 'line', data: [320, 332, 301] }]
//     })
//   }
//   // 初始化周折线图
//   if (weekChartRef.value) {
//     const weekChart = echarts.init(weekChartRef.value)
//     weekChart.setOption({
//       xAxis: { type: 'category', data: ['第1周', '第2周', '第3周', '第4周'] },
//       yAxis: { type: 'value' },
//       series: [{ type: 'line', data: [42, 45, 48, 45.6] }]
//     })
//   }
//   // 初始化日折线图
//   if (dayChartRef.value) {
//     const dayChart = echarts.init(dayChartRef.value)
//     dayChart.setOption({
//       xAxis: { type: 'category', data: ['1日', '2日', '3日', '4日', '5日'] },
//       yAxis: { type: 'value' },
//       series: [{ type: 'line', data: [5, 6, 4, 7, 5.5] }]
//     })
//   }
//   // 自适应窗口大小
//   window.addEventListener('resize', () => {
//     monthChartRef.value && echarts.getInstanceByDom(monthChartRef.value).resize()
//     weekChartRef.value && echarts.getInstanceByDom(weekChartRef.value).resize()
//     dayChartRef.value && echarts.getInstanceByDom(dayChartRef.value).resize()
//   })
// })
</script>

<style scoped>
/* 核心网格布局：11行7列 - 适配新增的周/日折线图和键值对 */
.custom-grid {
  display: grid;
  grid-template-columns: 150px repeat(6, 1fr);
  /* 前10行80px（适配折线图），第11行200px（适配动态表格） */
  grid-template-rows: repeat(10, 80px) 200px;
  gap: 1px;
  border: 1px solid #e5e6eb;
  background-color: #e5e6eb;
  width: 100%;
  max-width: 1400px;
  margin: 20px auto;
}

/* 基础单元格样式 */
.cell {
  background-color: #fff;
  display: flex;
  align-items: center;
  padding: 0 12px;
  font-size: 14px;
  color: #333;
  box-sizing: border-box;
}

/* 表头样式 */
.cell.header {
  background-color: #f5f7fa;
  font-weight: bold;
  color: #606266;
  justify-content: center;
}

/* 键值对样式 */
.kv {
  justify-content: space-between;
}
.multi-kv {
  display: flex;
  justify-content: space-between;
  width: 100%;
  gap: 20px;
}
.kv-item {
  display: flex;
  align-items: center;
  gap: 4px;
}
.key {
  color: #666;
}
.value {
  color: #333;
  font-weight: 500;
}

/* 折线图占位样式（大空间，统一尺寸） */
.chart-placeholder {
  width: 100%;
  height: 100%;
  justify-content: center;
  align-items: center;
  color: #999;
  border: 1px dashed #ddd;
  /* 分别绑定ref：ref="monthChartRef" / ref="weekChartRef" / ref="dayChartRef" */
}

/* 动态表格样式 */
.dynamic-table {
  width: 100%;
  height: 100%;
  overflow-y: auto; /* 内容超出时滚动 */
}
.dynamic-table table {
  width: 100%;
  border-collapse: collapse;
  font-size: 13px;
}
.dynamic-table th,
.dynamic-table td {
  border: 1px solid #e5e6eb;
  padding: 6px 8px;
  text-align: center;
}
.dynamic-table th {
  background-color: #f8f9fa;
  font-weight: 500;
}
.dynamic-table tr:nth-child(even) {
  background-color: #fafafa;
}
</style>