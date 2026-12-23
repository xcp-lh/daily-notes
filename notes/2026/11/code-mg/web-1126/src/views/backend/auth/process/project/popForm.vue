<template> 
    <el-dialog
        :title="ruleForm.isCopy == 1 ? '新增项目' : ruleForm.isCopy == 2 ? '编辑项目' : '复制项目'"
        :width="'60%'"
        v-model="dialogVisible"
        @close="handleClose"
    >
        <el-form ref="ruleFormRef" class="task-form" :model="ruleForm" status-icon :rules="rules" label-width="120px">
            <div class="form-grid">
                <el-form-item label="项目全称" prop="taskName">
                    <el-input v-model="ruleForm.taskName" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目简称" prop="projectSubName">
                    <el-input v-model="ruleForm.projectInfo.projectSubName" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="项目编号" prop="projectNo">
                    <el-input v-model="ruleForm.projectInfo.projectNo" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="负责人" prop="ownerNames">
                    <el-input v-model="ruleForm.ownerNames" readonly @click="handleOwner" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="管理负责人" prop="managerNames">
                    <el-input v-model="ruleForm.managerNames" readonly @click="handleManagerOwner" type="text" autocomplete="off" />
                </el-form-item>
                <!--2026年2月4日16:03:44  变更为 chipMakingNames-->
                <el-form-item label="流片负责人" prop="chipMakingNames">
                    <el-input v-model="ruleForm.chipMakingNames" readonly @click="handleChipMakingManagerOwner" type="text" autocomplete="off" />
                </el-form-item>
                <el-form-item label="计划开始时间" prop="planStartTime">
                    <el-date-picker v-model="ruleForm.planStartTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="计划结束时间" prop="planEndTime" v-if="ruleForm.isCopy != 3">
                    <el-date-picker v-model="ruleForm.planEndTime" type="date" placeholder="选择时间" :size="size" />
                </el-form-item>
                <el-form-item label="项目类型" prop="taskLabel">
                    <el-select v-model="ruleForm.taskLabel" placeholder="请选择项目类型">
                        <el-option v-for="item in projectTypeList" :key="item.value" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="细分类型" prop="typeDetail">
                    <el-select v-model="ruleForm.projectInfo.typeDetail" placeholder="请选择项目类型">
                        <el-option v-for="item in projectTypeList1" :key="item.value" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="MES产品名称" prop="productNames">
                    <el-input v-model="ruleForm.productNames" readonly placeholder="请选择MES产品名称" @click="handleMesProduct" type="text" autocomplete="off" />
                </el-form-item>
            </div>
            <el-form-item label="项目情况说明" prop="projectRemark">
                <el-input v-model="ruleForm.projectInfo.projectRemark" type="textarea"     :autosize="{minRows:5,maxRows:25}"  autocomplete="off" />
            </el-form-item>
            <!-- <el-form-item label="项目备注" prop="remark" class="full-width">
                <el-input v-model="ruleForm.taskContent" type="textarea" :rows="3" autocomplete="off" />
            </el-form-item> -->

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
    // { label: '二极管研发项目', value: '二极管研发项目' },
    // { label: '封装研发项目', value: '封装研发项目' },
    // { label: 'MOS研发项目', value: 'MOS研发项目' },
    // { label: '芯片其他研发项目', value: '芯片其他研发项目' },
    // { label: '设备导入项目', value: '设备导入项目' },
     { label: '工艺实验项目', value: '工艺实验项目' },
    { label: '工艺开发项目', value: '工艺开发项目' },
    // { label: '电源研发项目', value: '电源研发项目' },
]
const projectTypeList1 = [
    { label: '电网高压产品', value: '电网高压产品' },
    { label: '车规产品', value: '车规产品' },
    { label: '工规产品', value: '工规产品' },
    { label: '代工产品', value: '代工产品' },
    { label: '其他产品', value: '其他产品' },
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
    taskName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
    ownerNames: [{ required: true, message: '请选择负责人', trigger: 'blur' }],
    managerNames: [{ required: true, message: '请选择管理负责人', trigger: 'blur' }],
     chipMakingNames: [{ required: false, message: '请选流片理负责人', trigger: 'blur' }],
    productNames: [{ required: false, message: '请选择MES产品名称', trigger: 'blur' }],
    taskStatus: [{ required: true, message: '请选择装填', trigger: 'blur' }],
    planStartTime: [{ required: true, message: '请选择计划开始时间', trigger: 'blur' }],
    planEndTime: [{ required: true, message: '请选择计划结束时间', trigger: 'blur' }],
    taskLabel: [{ required: true, message: '请输入项目类型', trigger: 'blur' }],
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


console.log(ruleForm,"add")

const handleMesProduct = () => {
  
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
</style>
