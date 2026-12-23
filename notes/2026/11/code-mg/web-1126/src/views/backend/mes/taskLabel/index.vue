<template>
  <div class="matrix-page">
    <h2 class="title">功率器件二维参数矩阵</h2>
<!-- 新增顶部切换标签栏 -->
    <div class="tab-switch-wrap mb-3">
      <el-radio-group v-model="activeTab" size="large">
        <el-radio-button label="HDR">HDR 技术应用系列</el-radio-button>
        <el-radio-button label="HVC">HVC 技术应用系列</el-radio-button>
        <el-radio-button label="SIF">SIF 技术应用系列</el-radio-button>
        <el-radio-button label="模块">模块 技术应用系列</el-radio-button>
        <!-- <button label="Refresh">Refresh</button> -->
         <el-button plain @click="open" > Ctrl - + = 缩放页面 , F11 全屏</el-button>
      </el-radio-group>
    </div>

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
                        {{ selectedOwner?.opname || '负责人详情' }}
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
          
            </div>
        </el-dialog>

    <!-- HDR  左右平分 -->
    <div class="flex-row" v-if="activeTab === 'HDR'">
      <div class="flex-col">
        <el-card class="card" header="HDR 技术应用系列"> 
           <div class="block-title">MOS 
            —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
            <span style="color:  rgb(0, 0, 146);">深蓝色：已完成历史项目</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span>
          </div>
          <div class="table-wrapper">
            <table class="matrix-table" v-if="mosCurrentList.length">
              <thead>
                <tr>
                  <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in mosCurrentList" :key="r" class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in HDR_voltageList" :key="volt">
                   <td class="y-axis sticky-left">{{ volt }}</td>
                   <td v-for="r in mosCurrentList" :key="r">
                    <template v-for="item in hdrMos[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" 
                      placement="top" :content="item.opname"  
                        
                      >
                        <span  v-if="item.taskCountForUser == 9999"
                          class="tag click-tag"
                            :class="{ green: true}"
                           @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }}
                          <!-- hdrMos[volt][r] __{{item.taskcountforuser  }} 变量的大小写要严格注意 -->
               
                        </span>
                        <span  v-else-if="item.taskCountForUser == 10000"
                          class="tag click-tag"
                            :class="{ deep_blue: true}"
                           @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }}
            
               
                        </span>
                        <span  v-else-if="item.taskCountForUser == 10001"
                          class="tag click-tag"
                            :class="{ yellow: true}"
                           @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }}
            
               
                        </span>
                        <span  v-else
                          class="tag click-tag"
                            :class="{ red: item.taskCountForUser <= 0 }"
                           @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }}
                      
               
                        </span>
                      </el-tooltip>
                    </template>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

        <div class="block-title mt-2">二极管

           —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span>
        </div>
          <div class="table-wrapper">
            <table class="matrix-table" v-if="diodeCurrentList.length">
              <thead>
                <tr>
                  <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in diodeCurrentList" :key="r" class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in HDR_voltageList" :key="volt">
                  <td class="y-axis sticky-left">{{ volt }}</td>
                  <td v-for="r in diodeCurrentList" :key="r">


                     <template v-for="item in hdrDiode[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" placement="top" :content="item.opname">

                        <span  v-if="item.taskCountForUser ==9999"
                          class="tag click-tag"
                          :class="{ green: true}"
                         @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }} 
                        </span>
                     <span  v-else-if="item.taskCountForUser == 10000"
                          class="tag click-tag"
                          :class="{ deep_blue: true}"
                         @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }} 
                        </span>
                     <span  v-else-if="item.taskCountForUser == 10001"
                          class="tag click-tag"
                          :class="{ yellow: true}"
                         @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }} 
                        </span>
                        <span  v-else
                          class="tag click-tag"
                          :class="{ red: item.taskCountForUser <= 0 }"
                         @click="A_handleCellClick(item)"
                        >
                          {{ item.opname }} 
                        </span>
                      </el-tooltip>
                    </template>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div>


    </div>

        <!--  HVC 单独一行 铺满 -->
    <div class="flex-row" v-if="activeTab === 'HVC' ">


     <div class="flex-col">
        <el-card class="card" header="HVC 技术应用系列">
          <div class="block-title">MOS 
            —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
             <span style="color:  rgb(0, 0, 146);">深蓝色：已完成历史项目</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span></div>
          <div class="table-wrapper">
            <table class="matrix-table" v-if="mosCurrentList.length">
              <thead>
                <tr>
                  <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in mosCurrentList" :key="r"  class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in HVC_voltageList" :key="volt">
                  <td class="y-axis  sticky-left" >{{ volt }}  </td>
                  <td v-for="r in mosCurrentList" :key="r">
              
                       <template v-for="item in hvcMos[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" placement="top" :content="item.opname">

                        <span v-if="item.taskCountForUser == 9999"
                          class="tag click-tag"
                          :class="{ green: true}"
                            @click="handleCellClick(hvcMos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      <span v-else-if="item.taskCountForUser == 10000"
                          class="tag click-tag"
                          :class="{ deep_blue: true}"
                            @click="handleCellClick(hvcMos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      <span v-else-if="item.taskCountForUser == 10001"
                          class="tag click-tag"
                          :class="{ yellow: true}"
                            @click="handleCellClick(hvcMos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else
                          class="tag click-tag"
                          :class="{ red: item.taskCountForUser <= 0 }"
                            @click="handleCellClick(hvcMos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      </el-tooltip>
                    </template>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="block-title mt-2">二极管 —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span></div>
          <div class="table-wrapper">
            <table class="matrix-table" v-if="diodeCurrentList.length">
              <thead>
                <tr>
                   <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in diodeCurrentList" :key="r"  class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in HVC_voltageList" :key="volt">
                  <td class="y-axis sticky-left">{{ volt }}</td>
                  <td v-for="r in diodeCurrentList" :key="r">

                     <template v-for="item in hvcDiode[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" placement="top" :content="item.opname">
                      <span v-if="item.taskCountForUser == 9999"
                          class="tag click-tag"
                          :class="{ green: true}"

                         @click="handleCellClick(hvcDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else-if="item.taskCountForUser == 10000"
                          class="tag click-tag"
                          :class="{ deep_blue: true}"

                         @click="handleCellClick(hvcDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else-if="item.taskCountForUser == 10001"
                          class="tag click-tag"
                          :class="{ yellow: true}"

                         @click="handleCellClick(hvcDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else
                          class="tag click-tag"
                          :class="{ red: item.taskCountForUser <= 0 }"
                         @click="handleCellClick(hvcDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      </el-tooltip>
                    </template>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div> 
    </div>

    <!-- SIF 单独一行 -->
    <div class="flex-row" v-if="activeTab === 'SIF' ">
      <div class="flex-col" >
        <el-card class="card" header="SIF 技术应用系列">
         

          <div class="block-title mt-2">二极管 —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span></div>
          <div class="table-wrapper">
                  <table class="matrix-table" v-if="diodeCurrentList.length">
              <thead>
                <tr>
                   <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in diodeCurrentList" :key="r"  class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis sticky-left">{{ volt }}</td>
                  <td v-for="r in diodeCurrentList" :key="r">
      
                       <template v-for="item in sifDiode[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" placement="top" :content="item.opname">

                      <span v-if="item.taskCountForUser ==9999"
                          class="tag click-tag"
                          :class="{ green: true}"
                               @click="handleCellClick(sifDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>

                          <span v-else-if="item.taskCountForUser ==10000"
                          class="tag click-tag"
                          :class="{ deep_blue: true}"
                               @click="handleCellClick(sifDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        
                          <span v-else-if="item.taskCountForUser ==10001"
                          class="tag click-tag"
                          :class="{ yellow: true}"
                               @click="handleCellClick(sifDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else
                          class="tag click-tag"
                          :class="{ red: item.taskCountForUser <= 0 }"
                               @click="handleCellClick(sifDiode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      </el-tooltip>
                    </template>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div>
    </div>

        <!-- 模块 单独一行 -->
    <div class="flex-row" v-if="activeTab === '模块' ">
      <div class="flex-col" >
        <el-card class="card" header="模块技术应用系列">
          <div class="block-title">MOS —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
             <span style="color:  rgb(0, 0, 146);">深蓝色：已完成历史项目</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span></div>
          <div class="table-wrapper">
           <table class="matrix-table" v-if="mosCurrentList.length">
              <thead>
                <tr>
                  <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in mosCurrentList" :key="r"  class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis sticky-left">{{ volt }}</td>
                  <td v-for="r in mosCurrentList" :key="r">

                      <template v-for="item in module_Mos[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" placement="top" :content="item.opname">
                      <span v-if="item.taskCountForUser ==9999"
                          class="tag click-tag"
                          :class="{ green: true}"
                        @click="handleCellClick(module_Mos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>

                      <span v-else-if="item.taskCountForUser ==10000"
                          class="tag click-tag"
                          :class="{ deep_blue: true}"
                        @click="handleCellClick(module_Mos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else-if="item.taskCountForUser ==10001"
                          class="tag click-tag"
                          :class="{ yellow: true}"
                        @click="handleCellClick(module_Mos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else
                          class="tag click-tag"
                          :class="{ red: item.taskCountForUser <= 0 }"
                        @click="handleCellClick(module_Mos[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      </el-tooltip>
                    </template>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="block-title mt-2">二极管 —————<span style="color: green;">绿色：有规划但未立项的产品</span> |
            <span style="color: #409eff;">
              蓝色：已经立项并有制品在流动的产品
            </span> |<span style="color: red;">  红色：已经立项但没有制品在流动的产品</span> |
            <span style="color: rgb(219, 219, 41)">黄色：有已完成但没有正在流转的制品</span></div>
          <div class="table-wrapper">
                  <table class="matrix-table" v-if="diodeCurrentList.length">
              <thead>
                <tr>
                  <th class="corner sticky-corner">电压\电流等级</th>
                  <th v-for="r in diodeCurrentList" :key="r"  class="sticky-top">{{ r }}</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="volt in voltageList" :key="volt">
                  <td class="y-axis sticky-left">{{ volt }}</td>
                  <td v-for="r in diodeCurrentList" :key="r">
      
                       <template v-for="item in module_Diode[volt]?.[r] || []" :key="item.opno">
                      <el-tooltip effect="dark" placement="top" :content="item.opname">

                      <span v-if="item.taskCountForUser ==9999"
                          class="tag click-tag"
                          :class="{ green: true}"
                               @click="handleCellClick(module_Diode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>

                          <span v-else-if="item.taskCountForUser ==10000"
                          class="tag click-tag"
                          :class="{ deep_blue: true}"
                               @click="handleCellClick(module_Diode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        
                          <span v-else-if="item.taskCountForUser ==10001"
                          class="tag click-tag"
                          :class="{ yellow: true}"
                               @click="handleCellClick(module_Diode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                        <span v-else
                          class="tag click-tag"
                          :class="{ red: item.taskCountForUser <= 0 }"
                               @click="handleCellClick(module_Diode[volt][r])"
                        >
                          {{ item.opname }}
                        </span>
                      </el-tooltip>
                    </template>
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
import { ref, reactive, onMounted ,defineAsyncComponent ,computed,watch} from 'vue'
import * as taskMains from '/@/api/backend/taskManage/taskMains'
import { ElMessage ,ElNotification} from 'element-plus'

const DeviceDetail = defineAsyncComponent(() => import('./detail.vue'))

// ===================== 1. 固定坐标轴 =====================
const voltageList = ref([
 '650V', '750V', '800V','850V',  '950V', '1200V',
  '1400V','1700V',  '2000V', '2500V','3300V', '4500V',  '6500V',  '10KV'  //10kV
])

const HVC_voltageList = ref([
 '2000V', '2500V','3300V', '4500V',  '6500V',  '10KV'  //10kV
])

const HDR_voltageList = ref([
 '650V', '750V', '800V','850V', '950V', '1200V',
  '1400V','1700V'
])
// const resistanceList = ref([
//   '10mΩ', '16mΩ', '20mΩ', '25mΩ',
//   '30mΩ', '50mΩ', '60mΩ', '100mΩ'
// ])


const activeTab = ref('HDR')
const indexTotal =  ref(0)
// 根据indexTotal自动设置默认激活tab
watch(indexTotal, (val) => {

  console.log(val," 100% chance ?")

  if (val === 1) activeTab.value = 'HDR'
  if (val === 2) activeTab.value = 'HVC'
  if (val === 3) activeTab.value = 'SIF'
  if (val === 4) activeTab.value = '模块'
}, { immediate: true })

// 分开两套X轴
const mosCurrentList = ref([])    // MOS：毫欧 mΩ
const diodeCurrentList = ref([]) // 二极管：安培 A
// 1. 获取MOS电阻档位接口
const mockGetMosCurrent = () => [
  '10mΩ', '16mΩ', '20mΩ', '25mΩ',
  '30mΩ', '50mΩ', '60mΩ', '100mΩ', '160mΩ'
]
// 2. 获取二极管电流安培档位接口
const mockGetDiodeCurrent = () => [
  '5A', '10A', '20A', '30A', '50A', '75A', '100A', '150A'
]

const personDialogVisible = ref(false)
const selectedOwner = ref(null)
const selectedOwnerJobNo = computed(() => selectedOwner.value?.opno || '')
// ===================== 2. 矩阵变量 =====================
const hdrMos = ref({})
const hdrDiode = ref({})
const hvcMos = ref({})
const hvcDiode = ref({})
const sifMos = ref({})
const sifDiode = ref({})

const module_Mos = ref({})
const module_Diode = ref({})

// ===================== 3. 模拟接口数据（增加 opno + taskcountforuser） =====================


// 3. 器件扁平数组（current_level自动匹配对应单位，同坐标多条）
const mockApiFlatData = [
  // HDR MOS 800V 10mΩ 两条测试

]

// ===================== 4. 转换函数 =====================
// const formatFlatToMatrix = (flatList) => {
//   const result = {
//     HDR: { MOS: {}, 二极管: {} },
//     HVC: { MOS: {}, 二极管: {} },
//     SIF: { MOS: {}, 二极管: {} }
//   }

//   flatList.forEach(item => {
//     const { product_type, optype, voltage_level, current_level } = item
//     if (!result[product_type][optype][voltage_level]) {
//       result[product_type][optype][voltage_level] = {}
//     }
//     // 存储整个对象
//     result[product_type][optype][voltage_level][current_level] = item
//   })
//   return result
// }

// 转换函数：同一电压+档位存入数组，支持多条项目
const formatFlatToMatrix = (flatList) => {
  const result = {
    HDR: { MOS: {}, 二极管: {} },
    HVC: { MOS: {}, 二极管: {} },
    SIF: { MOS: {}, 二极管: {} },
      模块: { MOS: {}, 二极管: {} }
  }
  flatList.forEach(item => {
    const { product_type, optype, voltage_level, current_level } = item
    if (!result[product_type][optype][voltage_level]) {
      result[product_type][optype][voltage_level] = {}
    }
    if (!result[product_type][optype][voltage_level][current_level]) {
      result[product_type][optype][voltage_level][current_level] = []
    }
    result[product_type][optype][voltage_level][current_level].push(item)
  })
  return result
}

const open = ()=>{
  ElNotification({
    title:"缩放页面",
    dangerouslyUseHTMLString :true,
    message:'<strong>Ctrl - + , F11 全屏</strong>'
  })
}

// ===================== 5. 加载数据 =====================
const loadDeviceData = async () => {

     const cu_res = await taskMains.getCurrentLevel()
     if(cu_res.result.length > 0){
         mosCurrentList.value = cu_res.result
     }else{
        ElMessage.error("请维护MOS数据")
     }

    const cuDiode_res = await taskMains.getDiodeCurrentLevel()
     if(cuDiode_res.result.length > 0){
         diodeCurrentList.value = cuDiode_res.result
     }else{
        ElMessage.error("请维护Diode数据")
     }

       // mock赋值
//   mosCurrentList.value = mockGetMosCurrent()
//   diodeCurrentList.value = mockGetDiodeCurrent()
    
    // console.log(    mosCurrentList.value ,"4fdg")
       const response = await taskMains.LoadEquipmentOwnerList(
            {
                departmentType:2 ,
                orgId : localStorage.getItem("loginOrgId")?.toString()

            })

    console.log(response.result,"AA")

//   const flatList = mockApiFlatData
    const flatList = response.result
  const matrixData = formatFlatToMatrix(flatList)
  hdrMos.value = matrixData.HDR.MOS
  hdrDiode.value = matrixData.HDR.二极管
  hvcMos.value = matrixData.HVC.MOS
  hvcDiode.value = matrixData.HVC.二极管
  sifMos.value = matrixData.SIF.MOS
  sifDiode.value = matrixData.SIF.二极管

  module_Mos.value = matrixData.模块.MOS
  module_Diode.value = matrixData.模块.二极管
}

// ===================== 6. 点击事件 =====================
const drawerVisible = ref(false)
const detailInfo = reactive({
  product_type: '',
  optype: '',
  voltage_level: '',
  current_level: '',
  opname: '',
  opno: '',
  taskCountForUser: ''
})

// const handleCellClick = (item) => {
//   Object.assign(detailInfo, item)
//   drawerVisible.value = true
// }



const A_handleCellClick = (item) => {  //2026年7月9日14:37:06  解决单元格内多个项目不同效果处理
     
    const this_opno = item.opno
    if (!this_opno) {
    
        ElMessage.success("Operation failed")//successful
        return
    }
   
    selectedOwner.value = item
 

    personDialogVisible.value = true
}
const handleCellClick = (item) => {
     
    const this_opno = item[0].opno
    if (!this_opno) {
          console.log(item[0].opno,"failed")
        ElMessage.success("Operation failed")//successful
        return
    }
   

    if(item.length >1){
           selectedOwner.value = item[1] //.opno
    }else{
        selectedOwner.value = item[0] 
    }
 
 
    console.log( selectedOwner.value,"no value ?")
    personDialogVisible.value = true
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
/* 新增切换栏样式 */
.tab-switch-wrap {
  width: 100%;
}
.mb-3 {
  margin-bottom: 16px;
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
  font-size: larger;
}

:deep(.el-card__body) {
  overflow: visible !important;
}

.table-wrapper {
  overflow-x: auto !important;
  overflow-y: auto !important;
  padding-bottom: 12px !important;
  /* max-height: 700px; */
   max-height: 800px;
}

/* 滚动条 */
.table-wrapper::-webkit-scrollbar {
  height: 14px !important;
  width: 14px !important;
  display: block !important;
}
.table-wrapper::-webkit-scrollbar-thumb {
  background-color: #409eff !important;
  border-radius: 7px !important;
  border: 2px solid #ffffff !important;
}
.table-wrapper::-webkit-scrollbar-thumb:hover {
  background-color: #1d8dff !important;
}
.table-wrapper::-webkit-scrollbar-track {
  background-color: #f1f3f5 !important;
  border-radius: 7px !important;
}

.block-title {
  color: #409eff;
  margin-bottom: 8px;
}
.mt-2 { margin-top: 12px; }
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

.green {
  background: #fff2f0 !important;
  color: green !important;
  font-weight: bold;
}

.yellow {
  background: #fff2f0 !important;
  color: rgb(219, 219, 41) !important;
  font-weight: bold;
}


.deep_blue {
  background: #fff2f0 !important;
  color: rgb(0, 0, 146) !important;
  font-weight: bold;
}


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

/* ========= Sticky 固定表头&固定左侧列 ========= */
:deep(.matrix-table th.sticky-top) {
  position: sticky;
  top: 0;
  z-index: 10;
  background: #f5f7fa !important;
}
:deep(.matrix-table td.sticky-left) {
  position: sticky;
  left: 0;
  z-index: 9;
  background: #fafbfc !important;
}
:deep(.matrix-table th.sticky-corner) {
  position: sticky;
  top: 0;
  left: 0;
  z-index: 11;
  background: #e4e7ed !important;
}
</style>

<style>
.matrix-page,
.matrix-page .flex-row,
.matrix-page .flex-col,
.matrix-page .card,
.matrix-page .el-card {
  max-width: 100% !important;
  width: 100% !important;
  box-sizing: border-box !important;
}

.matrix-page .el-card__body {
  max-width: 100% !important;
  /* 关键：不能写 overflow:hidden，会废掉sticky */
}

.matrix-page .table-wrapper {
  max-width: 100% !important;
  overflow-x: auto !important;
  overflow-y: auto !important;
  padding-bottom: 12px !important;
  display: block !important;
}
</style>