<template>
  <div class="matrix-page">
    <h2 class="title">功率器件二维参数矩阵</h2>

    <!-- 详情抽屉 -->
    <el-drawer v-model="drawerVisible" title="器件完整参数" width="500px">
      <div class="detail-item">
        <label>产品系列：</label>
        <span>{{ detailInfo.product_type }}</span>
      </div>
      <div class="detail-item">
        <label>器件类型：</label>
        <span>{{ detailInfo.optype }}</span>
      </div>
      <div class="detail-item">
        <label>电压等级(Y轴)：</label>
        <span>{{ detailInfo.voltage_level }}</span>
      </div>
      <div class="detail-item">
        <label>电流等级等级(X轴)：</label>
        <span>{{ detailInfo.current_level }}</span>
      </div>
      <div class="detail-item">
        <label>完整项目名称：</label>
        <span class="full-name-text">{{ detailInfo.opname }}</span>
      </div>
      <template #footer>
        <el-button @click="drawerVisible = false">关闭</el-button>
      </template>
    </el-drawer>

    
        <el-dialog
            v-model="personDialogVisible"
            width="90%"
            top="2vh"
            destroy-on-close
            class="person-dialog"
            :close-on-click-modal="false"
            @closed="handlePersonDialogClosed"
        >
            <template #header>
                <div class="person-dialog-title">
                    <span class="person-dialog-name">
                        {{ selectedOwner?.name || '负责人详情' }}
                        <!-- <span class="person-dialog-jobno" v-if="selectedOwnerJobNo"> AAA{{ selectedOwnerJobNo }}</span> -->
                    </span>
                </div>
            </template>
            <div class="person-dialog-body">
                <Suspense v-if="personDialogVisible && selectedOwner">
                    <template #default>
                        <div class="person-dialog-scroll">
                            <DeviceDetail :job-no="selectedOwnerJobNo" class="person-dialog-content" />
                        </div>
                    </template>
                    <template #fallback>
                        <div class="person-dialog-skeleton">
                            <el-skeleton :rows="10" animated />
                        </div>
                    </template>
                </Suspense>
                <!-- <div v-else class="person-dialog-empty">请选择负责人查看详情</div> -->
            </div>
        </el-dialog>

    <!-- HDR + HVC 左右平分 -->
    <div class="flex-row">
      <div class="flex-col">
        <el-card class="card" header="HDR 系列"  >
          <div class="block-title">MOS 管</div>
          <div class="table-wrapper">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th class="corner">电压\电流等级</th>
                  <th v-for="r in resistanceList" :key="r">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis">{{ volt }}</td>
                  <td v-for="r in resistanceList" :key="r">
                    <el-tooltip
                      v-if="hdrDiode[volt]?.[r]"
                      effect="dark"
                      placement="top"
                      :content="hdrDiode[volt][r].opname"
                    >
                      <span 
                        class="tag click-tag"
                        :class="{ red: hdrDiode[volt][r].taskcountforuser <= 0 }"
                        @click="handleCellClick(hdrDiode[volt][r])"
                      >
                     {{ hdrDiode[volt][r].taskcountforuser }}  怕AAA {{ hdrDiode[volt][r].opname }}
                      </span>
                    </el-tooltip>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="block-title mt-2">二极管</div>
          <div class="table-wrapper">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th class="corner">电压\电流等级</th>
                  <th v-for="r in resistanceList" :key="r">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis">{{ volt }}</td>
                  <td v-for="r in resistanceList" :key="r">
                    <el-tooltip
                      v-if="hdrDiode[volt]?.[r]"
                      effect="dark"
                      placement="top"
                      :content="hdrDiode[volt][r]"
                    >
                      <span 
                        class="tag click-tag"
                          :class="{ red: hdrDiode[volt][r].taskcountforuser <= 0 }"
                        @click="handleCellClick('HDR', '二极管', volt, r, hdrDiode[volt][r])"
                      >
                        {{ hdrDiode[volt][r] }}
                      </span>
                    </el-tooltip>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div>

      <div class="flex-col">
        <el-card class="card" header="HVC 系列">
          <div class="block-title">MOS 管</div>
          <div class="table-wrapper">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th class="corner">电压\电流等级</th>
                  <th v-for="r in resistanceList" :key="r">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis">{{ volt }}</td>
                  <td v-for="r in resistanceList" :key="r">
                    <el-tooltip
                      v-if="hvcMos[volt]?.[r]"
                      effect="dark"
                      placement="top"
                      :content="hvcMos[volt][r]"
                    >
                      <span 
                        class="tag click-tag"
                        :class="{ red: hvcMos[volt][r].taskcountforuser <= 0 }"
                        @click="handleCellClick('HVC', 'MOS', volt, r, hvcMos[volt][r])"
                      >
                        {{ hvcMos[volt][r] }}
                      </span>
                    </el-tooltip>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="block-title mt-2">二极管</div>
          <div class="table-wrapper">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th class="corner">电压\电流等级</th>
                  <th v-for="r in resistanceList" :key="r">{{ r }}</th>
                </tr>
          
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis">{{ volt }}</td>
                  <td v-for="r in resistanceList" :key="r">
                    <el-tooltip
                      v-if="hvcDiode[volt]?.[r]"
                      effect="dark"
                      placement="top"
                      :content="hvcDiode[volt][r]"
                    >
                      <span 
                        class="tag click-tag"
                            :class="{ red: hvcDiode[volt][r].taskcountforuser <= 0 }"
                        @click="handleCellClick('HVC', '二极管', volt, r, hvcDiode[volt][r])"
                      >
                        {{ hvcDiode[volt][r] }}
                      </span>
                    </el-tooltip>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div>
    </div>

    <!-- SIF 单独一行 -->
    <div class="flex-row" style="margin-top:16px;">
      <div class="flex-col" style="max-width:50%;">
        <el-card class="card" header="SIF 系列">
          <div class="block-title">MOS 管</div>
          <div class="table-wrapper">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th class="corner">电压\电流等级</th>
                  <th v-for="r in resistanceList" :key="r">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis">{{ volt }}</td>
                  <td v-for="r in resistanceList" :key="r">
                     <el-tooltip
                      v-if="sifMos[volt]?.[r]"
                      effect="dark"
                      placement="top"
                      :content="sifMos[volt][r].opname"
                    >
                      <span 
                        class="tag click-tag"
                        :class="{ red: sifMos[volt][r].taskcountforuser <= 0 }"
                        @click="handleCellClick(sifMos[volt][r])"
                      >
                        {{ sifMos[volt][r].opname }}
                      </span>
                    </el-tooltip>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="block-title mt-2">二极管</div>
          <div class="table-wrapper">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th class="corner">电压\电流等级</th>
                  <th v-for="r in resistanceList" :key="r">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis">{{ volt }}</td>
                  <td v-for="r in resistanceList" :key="r">
                    <el-tooltip
                      v-if="sifDiode[volt]?.[r]"
                      effect="dark"
                      placement="top"
                      :content="sifDiode[volt][r]"
                    >
                      <span 
                        class="tag click-tag"
                                :class="{ red: sifDiode[volt][r].taskcountforuser <= 0 }"
                        @click="handleCellClick('SIF', '二极管', volt, r, sifDiode[volt][r])"
                      >
                        {{ sifDiode[volt][r] }}
                      </span>
                    </el-tooltip>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted ,defineAsyncComponent ,computed} from 'vue'
// import axios from 'axios'
import * as taskMains from '/@/api/backend/taskManage/taskMains'
const DeviceDetail = defineAsyncComponent(() => import('./detail.vue'))

// ===================== 1. 固定坐标轴（前端写死，不依赖接口） =====================\
// 750  800 950 1200 1400 1700 2000 2500 3300 4500 6500 10KV
const voltageList = ref([
  '750V', '800V', '950V', '1200V',
  '1400V','1700V',  '2000V', '2500V','3300V', '4500V',  '6500V',  '10kV'
])
const resistanceList = ref([
  '10mΩ', '16mΩ', '20mΩ', '25mΩ',
  '30mΩ', '50mΩ', '60mΩ', '100mΩ'
])


const selectedOwnerJobNo = computed(() => selectedOwner.value?.no || '')
// ===================== 2. 页面渲染用二维矩阵变量 =====================
const hdrMos = ref({})
const hdrDiode = ref({})
const hvcMos = ref({})
const hvcDiode = ref({})
const sifMos = ref({})
const sifDiode = ref({})

// ===================== 3. 模拟后端接口返回扁平数组（字段已全部修改） =====================
// 字段映射：
// series → product_type
// deviceType → optype
// voltage → voltage_level
// resistance → current_level
// productName → opname
const mockApiFlatData = [
  { product_type: 'HDR', optype: 'MOS', voltage_level: '750V', current_level: '10mΩ', opname: '碳化硅MOSFET G2M040065N' },
  { product_type: 'HDR', optype: 'MOS', voltage_level: '750V', current_level: '20mΩ', opname: '碳化硅2号' },
  { product_type: 'HDR', optype: 'MOS', voltage_level: '1200V', current_level: '16mΩ', opname: '第三代碳化硅MOSFET 1200V16mΩ降本项目' },
  { product_type: 'HDR', optype: 'MOS', voltage_level: '1200V', current_level: '25mΩ', opname: '碳化硅3号' },
  { product_type: 'HDR', optype: 'MOS', voltage_level: '1200V', current_level: '50mΩ', opname: '碳化硅4号' },
  { product_type: 'HDR', optype: 'MOS', voltage_level: '2500V', current_level: '100mΩ', opname: '高压碳化硅A' },
  { product_type: 'HDR', optype: '二极管', voltage_level: '800V', current_level: '16mΩ', opname: '快恢复A1' },
  { product_type: 'HDR', optype: '二极管', voltage_level: '800V', current_level: '30mΩ', opname: '快恢复A2超长型号名称测试案例' },
  { product_type: 'HDR', optype: '二极管', voltage_level: '1500V', current_level: '60mΩ', opname: '超快恢复B' },

  { product_type: 'HVC', optype: 'MOS', voltage_level: '950V', current_level: '10mΩ', opname: 'HVC-MOS-01' },
  { product_type: 'HVC', optype: 'MOS', voltage_level: '950V', current_level: '30mΩ', opname: 'HVC-MOS-02' },
  { product_type: 'HVC', optype: 'MOS', voltage_level: '10kV', current_level: '100mΩ', opname: 'HVC超高压碳化硅功率MOSFET长名称' },
  { product_type: 'HVC', optype: '二极管', voltage_level: '1200V', current_level: '25mΩ', opname: 'HVC-二极管-1' },
  { product_type: 'HVC', optype: '二极管', voltage_level: '1200V', current_level: '50mΩ', opname: 'HVC车规级高压整流二极管项目' },

  { product_type: 'SIF', optype: 'MOS', voltage_level: '750V', current_level: '16mΩ', opname: 'SIF-MOS-1' },
  { product_type: 'SIF', optype: 'MOS', voltage_level: '2000V', current_level: '60mΩ', opname: 'SIF-MOS-高压版长型号命名' },
  { product_type: 'SIF', optype: '二极管', voltage_level: '800V', current_level: '20mΩ', opname: 'SIF-肖特基-1' },
  { product_type: 'SIF', optype: '二极管', voltage_level: '2500V', current_level: '100mΩ', opname: 'SIF-2500V高压碳化硅二极管批量项目' }
]

// ===================== 4. 转换函数（同步修改字段取值） =====================
// const formatFlatToMatrix = (flatList) => {

//     console.log(flatList,"没有进入吗")
//   const result = {
//     HDR: { MOS: {}, 二极管: {} },
//     HVC: { MOS: {}, 二极管: {} },
//     SIF: { MOS: {}, 二极管: {} }
//   }

//   flatList.forEach(item => {
//     // 全部使用新字段名读取
//     const { product_type, optype, voltage_level, current_level, opname,opno } = item
//     if (!result[product_type][optype][voltage_level]) {
//       result[product_type][optype][voltage_level] = {}
//     }
//     // 存储整个对象
//     result[product_type][optype][voltage_level][current_level] = item
//   })

//   console.log(result,"CCC")
//   return result
// }
const formatFlatToMatrix = (flatList) => {
  const result = {
    HDR: { MOS: {}, 二极管: {} },
    HVC: { MOS: {}, 二极管: {} },
    SIF: { MOS: {}, 二极管: {} }
  }

  flatList.forEach(item => {
    const { product_type, optype, voltage_level, current_level } = item
    if (!result[product_type][optype][voltage_level]) {
      result[product_type][optype][voltage_level] = {}
    }
    // 存储整个对象
    result[product_type][optype][voltage_level][current_level] = item
  })
  return result
}

// ===================== 5. 加载数据函数 =====================
const loadDeviceData = async () => {
  // 真实API替换区域
  // const res = await axios.get('/api/device/list')
  // if (res.data.code === 200) {
  //   const flatList = res.data.data
  // }
        const response = await taskMains.LoadEquipmentOwnerList(
            {
                departmentType:2 ,
                orgId : localStorage.getItem("loginOrgId")?.toString()

            })

    console.log(response.result,"AA")

//   const flatList = mockApiFlatData
    const flatList = response.result
  const matrixData = formatFlatToMatrix(flatList)

//   console.log(matrixData ,"为什么页面不现实那")
  hdrMos.value = matrixData.HDR.MOS
  hdrDiode.value = matrixData.HDR.二极管
  hvcMos.value = matrixData.HVC.MOS
  hvcDiode.value = matrixData.HVC.二极管
  sifMos.value = matrixData.SIF.MOS
  sifDiode.value = matrixData.SIF.二极管
}

// ===================== 6. 点击弹窗事件（同步新字段） =====================
const drawerVisible = ref(false)
const detailInfo = reactive({
  product_type: '',
  optype: '',
  voltage_level: '',
  current_level: '',
  opname: '',
  opno: '',
  taskcountforuser: ''
})

const handlePersonDialogClosed = () => {
    selectedOwner.value = null
}
// const handleCellClick = (product_type, optype, voltage_level, current_level, opname) => {
//   detailInfo.product_type = product_type
//   detailInfo.optype = optype
//   detailInfo.voltage_level = voltage_level
//   detailInfo.current_level = current_level
//   detailInfo.opname = opname
//   drawerVisible.value = true
// }

const personDialogVisible = ref(false)
const selectedOwner = ref(null)

const handleCellClick = (product_type, optype, voltage_level, current_level, opname) => {
    if (!opname) return

    console.log(opname,"ccc")
    selectedOwner.value = opname
    personDialogVisible.value = true

    // ElMessage.info('暂未实现')
}
onMounted(() => {
  loadDeviceData()
})
</script>

<style scoped>
.matrix-page {
  padding: 20px;
  width: 100%;
  box-sizing: border-box;
}
.flex-row {
  display: flex;
  gap: 16px;
  width: 100%;
}
.flex-col {
  flex: 1;
}

.title {
  text-align: center;
  margin-bottom: 16px;
}
.card {
  width: 100%;
  font-weight: bolder;
}
.block-title {
  font-weight: 600;
  color: #409eff;
  margin-bottom: 8px;
}
.mt-2 { margin-top: 12px; }

.table-wrapper {
  overflow-x: auto;
}
.matrix-table {
  width: 100%;
  border-collapse: collapse;
  background: #fff;
}
.matrix-table th,
.matrix-table td {
  border: 1px solid #ebeef5;
  padding: 8px 4px;
  text-align: center;
  font-size: 12px;
  min-width: 72px;
  vertical-align: middle;
}
.matrix-table th {
  background: #f5f7fa;
  font-weight: 600;
}
.corner {
  background: #e4e7ed !important;
  font-weight: bold;
}
.y-axis {
  background: #fafbfc;
  font-weight: 500;
}

/* 长名称标签优化 */
.tag {
  display: inline-block;
  padding: 3px 4px;
  background: #ecf5ff;
  color: #409eff;
  border-radius: 4px;
  font-size: 11px;
  line-height: 1.3;
  word-break: break-all;
  min-height: 24px;
}
.click-tag {
  cursor: pointer;
  transition: all 0.2s ease;
}
.click-tag:hover {
  background: #409eff;
  color: #fff;
}

/* 红色样式：taskcountforuser <=0 生效 */
.red {
  background: #fff2f0 !important;
  color: #f53f3f !important;
  font-weight: bold;
}


/* 抽屉详情 */
.detail-item {
  padding: 12px 0;
  border-bottom: 1px solid #eee;
}
.detail-item label {
  color: #666;
  width: 140px;
  display: inline-block;
}
.full-name-text {
  word-break: break-all;
  color: #303133;
  font-weight: 500;
}
</style>