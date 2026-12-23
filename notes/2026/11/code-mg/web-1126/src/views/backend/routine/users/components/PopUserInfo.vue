<template>
    <el-dialog v-model="popVisible" title="用户信息" width="600px">
        <div class="pop-user-info">
            <el-form
                :model="userInfo"
                ref="userFormRef"
                :rules="userFormRules"
                label-position="right"
                label-width="100px"
                :before-close="handleClose"
            >
                <el-form-item label="姓名" prop="name">
                    <el-input v-model="userInfo.name" />
                </el-form-item>
                <el-form-item label="工号" prop="jobNo">
                    <el-input v-model="userInfo.jobNo" @change="jobNoChange" />
                </el-form-item>
                <el-form-item label="账号" prop="account">
                    <el-input v-model="userInfo.account" disabled placeholder="默认工号" />
                </el-form-item>
                <el-form-item label="密码" prop="password">
                    <el-input type="password" v-model="userInfo.password" placeholder="如果为空则默认为：123456" />
                </el-form-item>
                <el-form-item label="状态" prop="status">
                    <el-radio-group v-model="userInfo.status">
                        <el-radio label="启用" :value="0" />
                        <el-radio label="禁用" :value="1" />
                    </el-radio-group>
                </el-form-item>
                <el-form-item label="所属部门" prop="organizationIds">
                    <dept-select-tree v-model:dept-value="userInfo.organizationIds" />
                </el-form-item>
                <el-form-item label="直接上级" prop="parentId">
                    <el-input v-model="userInfo.parentName" readonly @click="userVisible = true" />
                    <user-select-table
                        :selectedUserIds="userInfo.parentId"
                        v-model:visible="userVisible"
                        :parent-name="userInfo.parentName"
                        @confirm="selectUserTable"
                    />
                </el-form-item>
                <el-form-item label="工作时长" prop="workTime">
                    <el-radio-group v-model="userInfo.workTime">
                        <el-radio label="8小时" :value="8" />
                        <el-radio label="12小时" :value="12" />
                    </el-radio-group>
                </el-form-item>
                <el-form-item label="PIN" prop="pin">
                    <el-input v-model="userInfo.pin" />
                </el-form-item>
                <el-form-item label="描述" prop="description">
                    <el-input v-model="userInfo.description" type="textarea" :rows="4" />
                </el-form-item>
                <!-- 操作确定取消 -->
                <el-form-item>
                    <div class="flex justify-end">
                        <el-button @click="handleCancel(userFormRef)">取消</el-button>
                        <el-button type="primary" @click="onSubimit(userFormRef)">确定</el-button>
                    </div>
                </el-form-item>
            </el-form>
        </div>
    </el-dialog>
</template>

<script setup>
import { ref, computed, reactive } from 'vue'

import DeptSelectTree from '/@/components/DeptSelectTree/index.vue'
import UserSelectTable from '/@/components/UserSelectTable/index.vue'

const userFormRef = ref(null)
const userFormRules = reactive({
    name: [{ required: true, message: '请输入姓名', trigger: 'blur' }],
    jobNo: [
        {
            required: true,
            message: '工号不能为空',
            trigger: 'blur',
        },
        {
            pattern: /^[A-Za-z]{2}\d{6}$/,
            message: '工号必须为8个字符，前2位为字母，后6位为数字',
            trigger: 'blur',
        },
    ],
    parentId: [{ required: true, message: '请选择直接上级', trigger: 'blur' }],
    organizationIds: [{ required: true, message: '请选择部门', trigger: 'blur' }],
    pin: [{ required: true, message: '请输入pin码', trigger: 'blur' }],
})

const userVisible = ref(false)

const props = defineProps({
    popVisible: {
        type: Boolean,
        default: false,
    },
    userInfo: {
        type: Object,
        default: () => {
            return {
                name: '',
                account: '',
                jobNo: '',
                password: '',
                status: 0,
                organizationIds: [],
                parentId: [],
                parentName: [],
                workTime: 8,
                pin: '',
                description: '',
            }
        },
    },
})

const userInfo = computed(() => props.userInfo)

const emit = defineEmits(['update:popVisible', 'onSubimit', 'cancel'])

const popVisible = computed({
    get() {
        return props.popVisible
    },
    set(val) {
        emit('update:popVisible', val)
    },
})

const selectUserTable = (data) => {
    userInfo.value.parentId = data.map((item) => item.id)
    userInfo.value.parentName = data.map((item) => item.name)
}

const jobNoChange = (val) => {
    userInfo.value.account = val
}

// 确定
const onSubimit = async () => {
    try {
        await userFormRef.value.validate()
        emit('onSubimit', userInfo.value)
    } catch (error) {
        console.error('表单验证失败:', error)
    }
}

// 取消
const handleCancel = () => {
    emit('cancel')
    popVisible.value = false
}

// 关闭弹窗
const handleClose = (done) => {
    handleCancel()
    done()
}
</script>

<style lang="scss" scoped>
.pop-user-info {
    width: 90%;
    height: 100%;
    .flex {
        width: 100%;
        display: flex;
    }
    .justify-end {
        justify-content: flex-end;
    }
}
</style>
