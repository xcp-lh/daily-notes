<template> 
    <el-dialog
        :title="ruleForm.isCopy == 1 ? '团队维护' : ruleForm.isCopy == 2 ? '团队维护' : '团队维护'"
        :width="'60%'"
        v-model="dialogVisible"
        @close="handleClose"
    >
        <el-form 
            ref="ruleFormRef" 
            class="task-form" 
            :model="ruleForm" 
            status-icon 
            :rules="rules" 
            label-width="120px"
        >
            <div class="form-grid">
                <!-- 仅保留：项目全称 -->
                <!-- <el-form-item label="项目全称" prop="taskName">
                    <el-input v-model="ruleForm.taskName" type="text" autocomplete="off" placeholder="请输入项目全称" />
                </el-form-item> -->

                <!-- 新增：选择团队（多选下拉  文本内搜索 -->
                <el-form-item label="选择团队" prop="teamIds">
                    <el-select 
                        v-model="ruleForm.teamIds" 
                        placeholder="请选择团队（可多选）" 
                        multiple
                        filterable
                        collapse-tags 
                        style="width: 100%"
                    >
                        <el-option 
                            v-for="item in teamList" 
                            :key="item.id" 
                            :label="item.team_name" 
                            :value="item.id"
                        ></el-option>
                    </el-select>
                </el-form-item>
            </div>

            <el-form-item class="form-footer">
                <div class="action-footer">
                    <el-button @click="resetForm(ruleFormRef)">取消</el-button>
                    <el-button type="primary" @click="submitForm(ruleFormRef)">提交</el-button>
                </div>
            </el-form-item>
        </el-form>
    </el-dialog>
</template>

<script setup>
import { ref, computed } from 'vue'

const projectTypeList = [
    { label: '二极管研发项目', value: '二极管研发项目' },
    { label: '封装研发项目', value: '封装研发项目' },
    { label: 'MOS研发项目', value: 'MOS研发项目' },
    { label: '芯片其他研发项目', value: '芯片其他研发项目' },
    { label: '设备导入项目', value: '设备导入项目' },
   { label: '工艺实验项目', value: '工艺实验项目' },
    { label: '工艺开发项目', value: '工艺开发项目' },
    { label: '电源研发项目', value: '电源研发项目' },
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
     // 团队列表数据（父组件传递，也可在此处模拟接口获取）
    teamList: {
        type: Array,
        default: () => [
            // 模拟默认数据（若父组件未传递则使用此默认值）
            { id: 1, teamName: '研发一队' },
            { id: 2, teamName: '研发二队' },
            { id: 3, teamName: '测试团队' },
            { id: 4, teamName: '产品团队' },
            { id: 5, teamName: '运维团队' }
        ]
    },
})

const emit = defineEmits(['update:visible', 'submit'])

const ruleFormRef = ref(null)
const dialogVisible = computed(() => props.visible)


const rules = {
    taskName: [{ required: true, message: '请输入项目名称', trigger: 'blur' }],
    ownerNames: [{ required: true, message: '请选择负责人', trigger: 'blur' }],
    managerNames: [{ required: false, message: '请选择管理负责人', trigger: 'blur' }],
     chipMakingNames: [{ required: false, message: '请选流片理负责人', trigger: 'blur' }],
    productNames: [{ required: false, message: '请选择MES产品名称', trigger: 'blur' }],
    taskStatus: [{ required: true, message: '请选择装填', trigger: 'blur' }],
    planStartTime: [{ required: true, message: '请选择计划开始时间', trigger: 'blur' }],
    planEndTime: [{ required: true, message: '请选择计划结束时间', trigger: 'blur' }],
    taskLabel: [{ required: true, message: '请输入项目类型', trigger: 'blur' }],
    // ... 其他验证规则
}






const ruleForm = computed(() => props.formData  )


console.log(ruleForm,"add")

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
    // console.log(ruleForm.value,"新增项目或者编辑项目后触发.vue")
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
