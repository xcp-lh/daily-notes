<template>
    <el-dialog
        :title="ruleForm.isCopy == 1 ? '新增' : ruleForm.isCopy == 2 ? '编辑' : '复制'"
        :width="'65%'"
        v-model="dialogVisible"
        @close="handleClose"
    >
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="120px">
            <div class="form-grid">
                
                <el-form-item label="流片负责人" prop="chipMakingNames">
                    <el-input v-model="ruleForm.chipMakingNames" readonly @click="handleChipMakingManagerOwner" type="text" autocomplete="off" />
                </el-form-item>
        
                <el-form-item label="项目类型" prop="taskLabel">
                    <el-select v-model="ruleForm.taskLabel" placeholder="请选择项目类型">
                        <el-option v-for="item in projectTypeList" :key="item.value" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                </el-form-item>
         
                <el-form-item label="任务状态" prop="taskStatus">
                    <el-select v-model="ruleForm.taskStatus" placeholder="请选择">
                        <el-option v-for="item in task_TypeList" :key="item.value" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="MES产品名称" prop="productNames">
                    <el-input v-model="ruleForm.productNames" readonly placeholder="请选择MES产品名称" @click="handleMesProduct" type="text" autocomplete="off" />
                </el-form-item>

                <el-form-item label="非MES产品名称" prop="bak2">
                    <el-input v-model="ruleForm.bak2" type="text" autocomplete="off" placeholder="可输入非MES产品名称" />
                    <span class="tip-text">非MES产品名称与MES产品名称字段互斥,双方都值时优先取非MES产品名称字段</span>
                </el-form-item>
                <el-form-item label="产品类别" prop="product_type">
                    <el-select v-model="ruleForm.product_type" placeholder="请选择产品类别">
                        <el-option v-for="item in product_type" :key="item.value" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item label="电压等级" prop="voltage_level">
                    <el-select v-model="ruleForm.voltage_level" placeholder="请选择电压等级">
                        <el-option v-for="item in voltage_level" :key="item.value" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item label="电流\电压等级" prop="current_level">
                                 <el-input v-model="ruleForm.current_level" type="number" autocomplete="off" />
                </el-form-item>
            </div>
    
         

            <el-form-item class="form-footer">
                <div class="action-footer">
                    <el-button @click="resetForm(ruleFormRef)">取消</el-button>
                    <el-button type="primary" @click="submitForm(ruleFormRef)">提交</el-button>
                </div>
            </el-form-item>
        </el-form>

        <selectUser ref="selectUserRef" 
        v-model:users="ruleForm.ownerList" 
        v-model:names="ruleForm.ownerNames" 
        :current-owner="ruleForm.ownerList"
             v-model:pageText="strTwo" 
         />
        <!-- 选择管理负责人-->
        <managerUsers ref="selectManagerUserRef"
             v-model:users="ruleForm.managerList"
            v-model:names="ruleForm.managerNames"
            v-model:pageText="strOne"  />
        <!-- 选择流片负责人-->
        <chipMakingUser ref="selectChipMakingUserRef"
             v-model:users="ruleForm.chipMakingList"
            v-model:names="ruleForm.chipMakingNames"
            v-model:pageText="strThree"  />
        <!-- MES产品基本-->
        <ProductBasis 
                ref="ProductBasisRef" 
                v-model:productNos="ruleForm.productNos" 
                v-model:productNames="ruleForm.productNames" />
    </el-dialog>
</template>

<script setup>
import { ref, computed } from 'vue'

import selectUser from '/@/components/selectUser/users.vue'

import managerUsers from '/@/components/selectUser/managerUsers.vue'

import chipMakingUser from '/@/components/selectUser/chipMakingUser.vue'

import ProductBasis from '/@/components/MesProduct/ProductBasis.vue'

const projectTypeList = [
    { label: '二极管研发项目', value: '二极管研发项目' },
    { label: 'MOS研发项目', value: 'MOS研发项目' },

]

const task_TypeList = [
    { label: '已完成历史项目', value: '已完成历史项目' },
    { label: '未立项项目', value: '未立项项目' },

]
const projectTypeList1 = [
    { label: '电网高压产品', value: '电网高压产品' },
    { label: '车规产品', value: '车规产品' },
    { label: '工规产品', value: '工规产品' },
    { label: '代工产品', value: '代工产品' },
    { label: '其他产品', value: '其他产品' },
]
const product_type = [
    { label: 'HDR', value: 'HDR' },
    { label: 'HVC', value: 'HVC' },
    { label: 'SIF', value: 'SIF' },
    { label: '模块', value: '模块' },
]

const voltage_level = [
      { label: '650V', value: '650V' },
    { label: '750V', value: '750V' },
    { label: '800V', value: '800V' },
    { label: '850V', value: '850V' },
    { label: '950V', value: '950V' },
     { label: '1200V', value: '1200V' },
    { label: '1400V', value: '1400V' },
      { label: '1500V', value: '1500V' },
     { label: '1700V', value: '1700V' },
     { label: '2000V', value: '2000V' },
    { label: '2200V', value: '2200V' },
    { label: '2500V', value: '2500V' },
 { label: '3300V', value: '3300V' },
  { label: '4500V', value: '4500V' },
{ label: '6500V', value: '6500V' },
{ label: '10KV', value: '10KV' },

]

const selectUserRef = ref(null)
const strOne ="管理负责人"
const strTwo ="负责人"
const strThree ="流片负责人"  // 2025年11月25日11:30:31 
const selectManagerUserRef = ref(null)
const selectChipMakingUserRef = ref(null)
const ProductBasisRef = ref(null)

const props = defineProps({
    visible: Boolean,
    formData: {
        type: Object,
        default: () => ({}),
    },
})

const emit = defineEmits(['update:visible', 'submit'])

const ruleFormRef = ref(null)
const dialogVisible = computed(() => props.visible)


const rules = {
     chipMakingNames: [{ required: false, message: '请选择流片负责人', trigger: 'blur' }],
    productNames: [{ required: false, message: '请选择MES产品名称', trigger: 'blur' }],
    taskLabel: [{ required: true, message: '请输入项目类型', trigger: 'blur' }],
  product_type: [{ required: true, message: '请输入产品类型', trigger: 'blur' }],
    bak2: [{ required: false, message: '非MES产品名称', trigger: 'blur' }],
  voltage_level: [{ required: true, message: '请输入电压等级', trigger: 'blur' }],
  current_level: [{ required: true, message: '请输入电流等级', trigger: 'blur' }],
    // ... 其他验证规则
}

// watch(
//     () => props.formData,
//     (newVal) => {
//         console.log(123123)
//         ruleForm.value = newVal.projectInfo ? { ...newVal } : { ...newVal, projectInfo: { typeDetail: '' } }
//     },
//     { deep: true }
// )
const ruleForm = computed(() => props.formData  )



const handleMesProduct = () => {
    console.log("handleMesProduct")
    ProductBasisRef.value.showUserDialog()
}


const handleManagerOwner = () => {
    selectManagerUserRef.value.showUserDialog()
}

// 流片负责人
const handleChipMakingManagerOwner = () => {
    selectChipMakingUserRef.value.showUserDialog()
}

const handleOwner = () => {
    // console.log("选中用户负责人弹窗页面")
    selectUserRef.value.showUserDialog()
}

const handleClose = () => {
    emit('update:visible', false)
}

const resetForm = () => {
    emit('update:visible', false)
}

const submitForm = async () => {
    await ruleFormRef.value.validate()
    console.log(ruleForm.value,"新增项目或者编辑项目后触发.vue")
    emit('submit', ruleForm.value)  //暂时先不触发
}
</script>
<style scoped lang="scss">
.task-form {
    padding: 20px;

    .form-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
        gap: 20px;
    }

    .full-width {
        grid-column: 1 / -1;
    }

    .form-footer {
        margin-top: 24px;
    }
}

.action-footer {
    width: 100%;
    display: flex;
    justify-content: flex-end;
    gap: 12px;
}

:deep(.el-form-item__content) {
    width: 100%;
}

:deep(.el-input, .el-date-picker) {
    width: 100%;
}
.input-tip-box{
    display: flex;
    align-items: center;
    gap: 10px;
}
.tip-text{
    font-size: 12px;
    color: #909399;
    // white-space: nowrap;
}
</style>
