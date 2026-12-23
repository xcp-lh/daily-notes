<template>
    <div>
        <div class="switch-language">
            <el-dropdown size="large" :hide-timeout="50" placement="bottom-end" :hide-on-click="true">
                <Icon name="fa fa-globe" color="var(--el-text-color-secondary)" size="28" />
                <template #dropdown>
                    <el-dropdown-menu class="chang-lang">
                        <el-dropdown-item v-for="item in config.lang.langArray" :key="item.name" @click="editDefaultLang(item.name)">
                            {{ item.value }}
                        </el-dropdown-item>
                    </el-dropdown-menu>
                </template>
            </el-dropdown>
        </div>
        <div @contextmenu.stop="" id="bubble" class="bubble">
            <canvas id="bubble-canvas" class="bubble-canvas"></canvas>
        </div>
        <div class="login">
            <div class="login-box">
                <div class="head">
                      <!-- 已移除img，仅空容器做高度占位 -->
                    <h2 class="system-title">TK PLM 系统 </h2>
                    <!-- <img src="~assets/login-header.png" alt="" /> -->
                </div>
                <div class="form">
                  
                    <div class="content">
                        <el-form @keyup.enter="onSubmitPre()" ref="formRef" size="large" :rule="rules" :model="form">
                            <el-form-item prop="Account">
                                <el-input
                                    ref="usernameRef"
                                    type="text"
                                    clearable
                                    v-model="form.Account"
                                    @blur="handleAccountBlur"
                                    @clear="handleAccountClear"
                                    :placeholder="t('login.Please enter an account')"
                                >
                                    <template #prefix>
                                        <Icon name="fa fa-user" class="form-item-icon" size="16" color="var(--el-input-icon-color)" />
                                    </template>
                                </el-input>
                            </el-form-item>
                            <el-form-item prop="Password">
                                <el-input
                                    ref="passwordRef"
                                    v-model="form.Password"
                                    type="password"
                                    :placeholder="t('login.Please input a password')"
                                    show-password
                                >
                                    <template #prefix>
                                        <Icon name="fa fa-unlock-alt" class="form-item-icon" size="16" color="var(--el-input-icon-color)" />
                                    </template>
                                </el-input>
                            </el-form-item>


                                                  <!-- 新增：组织下拉选择框 -->
                            <el-form-item prop="OrgId">
                                <!-- <el-select
                                    v-model="form.OrgId"
                                    clearable
                                    :placeholder="t('login.Please select organization')"
                                >
                                    <template #prefix>
                                        <Icon name="fa fa-building" class="form-item-icon" size="16" color="var(--el-input-icon-color)" />
                                    </template>
                                    <el-option
                                        v-for="item in orgOptions"
                                        :key="item.value"
                                        :label="item.label"
                                        :value="item.value"
                                    />
                                </el-select> -->
                                 <el-select
                                    v-model="form.OrgId"
                                    clearable
                                    :placeholder="t('请先输入有效账号获取组织')"
                                >
                                    <template #prefix>
                                        <Icon name="fa fa-building" class="form-item-icon" size="16" color="var(--el-input-icon-color)" />
                                    </template>
                                <el-option
                                       v-if="!form.Account || orgOptions.length ===0"
                                       label ="请先输入有效账号获取组织"
                                       value=""
                                       disabled
                                    />
                                    <el-option
                                      v-else
                                        v-for="item in orgOptions"
                                        :key="item.value"
                                        :label="item.label"
                                        :value="item.value"
                                    />
                                </el-select>
                            </el-form-item>
                          
                            <el-form-item>
                                <el-button
                                    :loading="state.submitLoading"
                                    class="submit-button"
                                    round
                                    type="primary"
                                    size="large"
                                    @click="onSubmitPre()"
                                >
                                    {{ t('login.Sign in') }}
                                </el-button>
                            </el-form-item>
                        </el-form>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { onMounted, onBeforeUnmount, reactive, ref, nextTick, isRef } from 'vue'
import * as pageBubble from '/@/utils/pageBubble'
import type { FormInstance, InputInstance } from 'element-plus'
import { useI18n } from 'vue-i18n'
import { editDefaultLang } from '/@/lang/index'
import { useConfig } from '/@/stores/config'
import { useAdminInfo } from '/@/stores/adminInfo'
import { login ,LoginStart} from '/@/api/backend'

import { getUserRolesByAccount, getPhaseDivisionList,deleteTask, taskDetail } from '/@/api/backend/taskManage/list'
import { uuid } from '/@/utils/random'
// import { buildValidatorData } from '/@/utils/validate'
import router from '/@/router'
// import clickCaptcha from '/@/components/clickCaptcha'
import toggleDark from '/@/utils/useDark'
import { ElMessage, ElMessageBox } from 'element-plus'
// import { fullUrl } from '/@/utils/common'
import { adminBaseRoutePath } from '/@/router/static/adminBase'
import Cookies from 'js-cookie'
// import { debounce } from 'xe-utils'
let timer: number


// 定义组织选项类型
interface OrgOption {
  label: string // 显示文本
  value: string // 实际值
}

const config = useConfig()
const adminInfo = useAdminInfo()
toggleDark(config.layout.isDark)

const formRef = ref<FormInstance>()
const usernameRef = ref<InputInstance>()
const passwordRef = ref<InputInstance>()
const state = reactive({
    showCaptcha: false,
    submitLoading: false,
})
const form = reactive({
    Account: '',
    Password: '',
    OrgId: '' ,// 新增：组织ID默认空
    AppKey: 'openauth',
    keep: false,
    captchaId: uuid(),
    captchaInfo: '',
})

const { t } = useI18n()

// 组织下拉选项（LYTK和XRX）
// const orgOptions: OrgOption[] = [
// //   { label: 'LYTK', value: 'LYTK' },
// //   { label: 'XRX', value: 'XRX' }
// ]

const orgOptions = ref<OrgOption[]>([])

let debounceTimer:NodeJS.Timeout | null =null  //防抖计时器

// 表单验证规则
const rules = reactive({
    Account: [{ require: true, message: t('login.Please input a username'), trigger: 'blur' }],
    Password: [{ require: true, message: t('login.Please input a password'), trigger: 'blur' }],
})

const focusInput = () => {
    if (form.Account === '') {
        usernameRef.value!.focus()
    } else if (form.Password === '') {
        passwordRef.value!.focus()
    }
}

// 防抖函数 :避免频繁触发接口
const debounce = (fn:Function ,delay = 300) =>{
    return (...args :any[]) =>{
        if(debounceTimer) clearTimeout(debounceTimer)
        debounceTimer = setTimeout(() => {
           fn(...args) 
        }, delay);
    }
}

// 账号失焦时触发组织加载列表
const handleAccountBlur = ()=>{

    // console.log("进入触发事件了嘛  ")
  fetchOrgList(form.Account)
}

const handleAccountClear =()=>{
    orgOptions.value = []
    form.OrgId = ''
    if(debounceTimer) clearTimeout(debounceTimer)

}

const fetchOrgList = debounce(async (account : string) =>{
    // 账号为空时直接返回

    if(account.trim() ==="" ){
        orgOptions.value = []
        form.OrgId = ''
        return 
    }

    if(account ==''){
        return 
    }

    try{
        const res = await getUserRolesByAccount(
            {
                Account:account
            })

        // console.log(res,"接口返回格式")
        if(res.code  === 200){
            const ar = {
                label :res.result[0],
                value :res.result[0]
            }
            // orgOptions.value = [ar]
            orgOptions.value = res.result.map((item: any)=>{
                    return {
                        label : item,
                        value : item
                    }
            })

           

            //单组织自动选中
            if(orgOptions.value.length === 1){
                // console.log(isRef(orgOptions) ,"单组织自动选中")
                form.OrgId = orgOptions.value[0].label
            }
        }
    }
    catch(error){
        console.log(error,"Test")
    }
})



onMounted(() => {
    timer = window.setTimeout(() => {
        pageBubble.init()
    }, 1000)

    // login('get')
    //     .then((res) => {
    //         state.showCaptcha = res.data.captcha
    //         nextTick(() => focusInput())
    //     })
    //     .catch((err) => {
    //         console.log(err)
    //     })
})

onBeforeUnmount(() => {
    clearTimeout(timer)
    pageBubble.removeListeners()
})

const onSubmitPre = () => {

    // getUserRolesByAccount({account :form.Account}).then((res) =>{
    //     console.log(res,"测试")
    // })

    formRef.value?.validate((valid) => {
        // console.log(valid)
        if (valid) {
            onSubmit()
            // if (state.showCaptcha) {
            //     clickCaptcha(form.captchaId, (captchaInfo: string) => onSubmit(captchaInfo))
            // } else {
            //     onSubmit()
            // }
            // onSubmit()
        }
    })
}

const onSubmit = (captchaInfo = '') => {
    // const userInfo = {
    //     id: 1,
    //     username: 'admin',
    //     nickname: 'Admin',
    //     avatar: '/static/images/avatar.png',
    //     last_login_time: '2024-12-04 09:54:42',
    //     token: '8231e928-b4b4-45bd-96a4-b2d816912501',
    //     refresh_token: '',
    //     super: false
    // }


    state.submitLoading = true


    /***old 0806 */
    login(form)
        .then((res) => {
            adminInfo.dataFill(res.token)
            localStorage.setItem('token', res.token)
            localStorage.setItem('loginOrgId', res.loginOrgId)
            localStorage.setItem('directly_loginOrgId', res.loginOrgId)  //直接登录时选择的组件
            // console.log(res.loginOrgId,"这是自然登录ID")
            /***2026年6月4日14:40:03  注释 */
            //  Cookies.set('X-Token' ,res.token,{
            //     expires:3,
            //     path:'/',// 全站生效
            //     // secure:true 
            // })
            adminInfo.getUserStores(res.token)
            router.push({ path: adminBaseRoutePath })
        })
        .finally(() => {
            state.submitLoading = false
        })

    // LoginStart(form)
    //     .then((res) => {
    //         // console.log(res,"新的login方法")
    //         adminInfo.dataFill(res.token)
    //         localStorage.setItem('token', res.token)
    //          localStorage.setItem('loginOrgId', res.result)
    //         adminInfo.getUserStores(res.token)
    //         router.push({ path: adminBaseRoutePath })
    //     })
    //     .finally(() => {
    //         state.submitLoading = false
    //     })


}
</script>


<style scoped lang="scss">
html,
body,
#app {
  margin: 0;
  padding: 0;
  height: 100%;
  overflow-x: hidden;
}

.switch-language {
    position: fixed;
    top: 20px;
    right: 20px;
    z-index: 3;
}
.bubble {
    overflow: hidden;
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: url(/@/assets/bg1.png) no-repeat center center;
    background-size: cover;
}
.form-item-icon {
    height: auto;
}
.login {
    position: absolute;
    top: 0;
    left:0;
    right:0;
    width: 100%;
    height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    &::before {
        content: "";
        position: fixed;
        inset: 0;
        background-color: rgba(0, 0, 0, 0.15);
        z-index: 0;
    }
    .login-box {
        overflow: hidden;
        width: 430px;
        padding: 0;
        /* 半透明背景，无毛玻璃 */
        background-color: rgba(255, 255, 255, 0.3);
        margin-bottom: 80px;
        position: relative;
        z-index: 1;
    }
    // .head {
    //     background-color: transparent;
    //     height: 130px; /* 占位高度，可微调 */
    // }
        .head {
        background-color: transparent;
        height: 130px;
        display: flex;
        align-items: center;
        justify-content: center;

        .system-title {
            margin: 0;
            font-size: 32px;
            color: #ffffff; /*亮色模式白色文字 */
            font-weight: 600;
            letter-spacing: 4px;
        }
    }
    .form {
        position: relative;
        .profile-avatar {
            display: block;
            position: absolute;
            height: 100px;
            width: 100px;
            border-radius: 50%;
            /*头像边框改为透明 */
            border: 4px solid transparent;
            top: -50px;
            right: calc(50% - 50px);
            z-index: 2;
            user-select: none;
        }
        .content {
            padding: 100px 40px 40px 40px;
        }
        .submit-button {
            width: 100%;
            letter-spacing: 2px;
            font-weight: 300;
            margin-top: 15px;
            --el-button-bg-color: var(--el-color-primary);
        }
    }
}
@media screen and (max-width: 720px) {
    .login {
        display: flex;
        align-items: center;
        justify-content: center;
        .login-box {
            width: 340px;
            margin-top: 0;
        }
    }
}
.chang-lang :deep(.el-dropdown-menu__item) {
    justify-content: center;
}
.content :deep(.el-input__prefix) {
    display: flex;
    align-items: center;
}
// 暗黑样式
@at-root .dark {
    .bubble {
        background: url(/@/assets/bg-dark.jpg) no-repeat center center;
        background-size: cover;
    }
    .login {
        .login-box {
            background-color: rgba(0,0,0,0.25);
        }
        .head {
            .system-title {
                color:#fff;
            }
        }
        .form {
            .submit-button {
                --el-button-bg-color: var(--el-color-primary-light-5);
                --el-button-border-color: rgba(240, 252, 241, 0.1);
            }
        }
    }
}
@media screen and (max-height: 800px) {
    .login .login-box {
        margin-bottom: 0;
    }
}
</style>