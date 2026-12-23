<template>
    <div class="nav-menus" :class="configStore.layout.layoutMode">
        <!-- 需要重启 Vite 热更新服务警告 -->
        <el-popover
            ref="reloadHotServerPopover"
            @show="onCurrentNavMenu(true, 'reloadHotServer')"
            @hide="onCurrentNavMenu(false, 'reloadHotServer')"
            :width="360"
            v-if="hotUpdateState.dirtyFile"
        >
            <div>
                <div class="el-popover__title">{{ t('vite.Reload hot server title') }}</div>
                <div class="reload-hot-server-content">
                    <p>
                        <span>{{ t('vite.Reload hot server tips 1') }}</span>
                        <span>【{{ t(`vite.Close type ${hotUpdateState.closeType}`) }}】</span>
                        <span>{{ t('vite.Reload hot server tips 2') }}</span>
                    </p>
                    <p>{{ t('vite.Reload hot server tips 3') }}</p>
                    <div class="reload-hot-server-buttons">
                        <el-button @click="onHotServerOpt('cancel')">{{ t('vite.Later') }}</el-button>
                        <el-button @click="onHotServerOpt('reload')" type="primary">{{ t('vite.Restart hot update') }}</el-button>
                    </div>
                </div>
            </div>
            <template #reference>
                <div class="nav-menu-item" :class="state.currentNavMenu == 'reloadHotServer' ? 'hover' : ''">
                    <Icon color="var(--el-color-danger)" class="nav-menu-icon" name="el-icon-Warning" size="18" />
                </div>
            </template>
        </el-popover>

        <!-- 站点主页 -->
        <!-- <router-link class="h100" target="_blank" :title="t('Home')" to="/">
            <div class="nav-menu-item">
                <Icon :color="configStore.getColorVal('headerBarTabColor')" class="nav-menu-icon" name="el-icon-Monitor" size="18" />
            </div>
        </router-link> -->

        <!-- 语言切换 -->
        <el-dropdown
            @visible-change="onCurrentNavMenu($event, 'lang')"
            class="h100"
            size="large"
            :hide-timeout="50"
            placement="bottom"
            trigger="click"
            :hide-on-click="true"
        >
            <div class="nav-menu-item pt2" :class="state.currentNavMenu == 'lang' ? 'hover' : ''">
                <Icon :color="configStore.getColorVal('headerBarTabColor')" class="nav-menu-icon" name="local-lang" size="18" />
            </div>
            <template #dropdown>
                <el-dropdown-menu class="dropdown-menu-box">
                    <el-dropdown-item v-for="item in configStore.lang.langArray" :key="item.name" @click="editDefaultLang(item.name)">
                        {{ item.value }}
                    </el-dropdown-item>
                </el-dropdown-menu>
            </template>
        </el-dropdown> 

        <!-- 组织切换区域（与切换系统并排摆放） -->
        <div class="h100" style="display: flex; align-items: center; margin-right: 15px;">
            
            <!-- 情况 1：当用户有【多个】组织时，显示下拉切换菜单 -->
            <el-dropdown
                v-if="orgState.orgList && orgState.orgList.length > 1"
                class="h100"
                size="large"
                :hide-timeout="50"
                placement="bottom"
                trigger="click"
                :hide-on-click="true"
            >
                <!-- 触发点击区域：图标 + 当前组织名 + 向下小箭头 -->
        <div class="nav-menu-item" style="display: flex; align-items: center; cursor: pointer;">
            <!-- ⬇️ 【修改处】：将 <Office /> 更换为 <HomeFilled /> -->
            <el-icon :size="18" :color="configStore.getColorVal('headerBarTabColor')" style="margin-right: 4px;">
                <HomeFilled />
            </el-icon>
            <span :style="{ color: configStore.getColorVal('headerBarTabColor') }" style="font-size: 14px; margin-right: 2px;">
                {{ orgState.currentOrg }}
            </span>
            <el-icon :size="12" :color="configStore.getColorVal('headerBarTabColor')">
                <ArrowDown />
            </el-icon>
        </div>

                
                <!-- 下拉列表 -->
                <template #dropdown>
                    <el-dropdown-menu class="dropdown-menu-box">
                        <el-dropdown-item 
                            v-for="org in orgState.orgList" 
                            :key="org" 
                            :disabled="org === orgState.currentOrg"
                            @click="handleOrgChange(org)"
                        >
                            {{ org }}
                        </el-dropdown-item>
                    </el-dropdown-menu>
                </template>
            </el-dropdown>

            <!-- 情况 2：当用户【只有一个】组织时，直接展示，不显示下拉箭头和菜单，不可点击 -->
                <div 
                    v-else-if="orgState.orgList && orgState.orgList.length === 1" 
                    style="display: flex; align-items: center; opacity: 0.85;"
                >
                    <!-- ⬇️ 【修改处】：同样更换为 <HomeFilled /> -->
                    <el-icon :size="18" :color="configStore.getColorVal('headerBarTabColor')" style="margin-right: 4px;">
                        <HomeFilled />
                    </el-icon>
                    <span :style="{ color: configStore.getColorVal('headerBarTabColor') }" style="font-size: 14px;">
                        {{ orgState.orgList[0] }}
                    </span>
                </div>


        </div>

        <!-- 新增 OA系统 FM系统 局部跳转 ！-->

        <el-dropdown
            @visible-change="onCurrentNavMenu($event, 'lang')"
            class="h100"
            size="large"
            :hide-timeout="50"
            placement="bottom"
            trigger="click"
            :hide-on-click="true"
        >
        <div class="nav-menu-item pt2" :class="state.currentNavMenu == 'lang' ? 'hover' : ''">
            <!-- 使用 el-icon 包裹引入的 Switch 图标 -->
            <el-icon :size="18" :color="configStore.getColorVal('headerBarTabColor')">
                <Switch />
            </el-icon>
        </div>


            <template #dropdown>
                <el-dropdown-menu class="dropdown-menu-box">
                    <el-dropdown-item v-for="item in configStore.lang.redirectSysArray" :key="item.name" @click="editDefaultLang2(item.name)">
                        {{ item.value }}
                    </el-dropdown-item>
                </el-dropdown-menu>
            </template>
        </el-dropdown>


        <!-- 全屏切换 -->
        <div @click="onFullScreen" class="nav-menu-item" :class="state.isFullScreen ? 'hover' : ''">
            <Icon
                :color="configStore.getColorVal('headerBarTabColor')"
                class="nav-menu-icon"
                v-if="state.isFullScreen"
                name="local-full-screen-cancel"
                size="18"
            />
            <Icon :color="configStore.getColorVal('headerBarTabColor')" class="nav-menu-icon" v-else name="el-icon-FullScreen" size="18" />
        </div>

        <!-- 终端 - 仅超管 -->
        <div v-if="adminInfo.super" @click="terminal.toggle()" class="nav-menu-item pt2">
            <el-badge :is-dot="terminal.state.showDot">
                <Icon :color="configStore.getColorVal('headerBarTabColor')" class="nav-menu-icon" name="local-terminal" size="26" />
            </el-badge>
        </div>

        <!-- 清理缓存 - 仅超管 -->
        <el-dropdown
            v-if="adminInfo.super"
            @visible-change="onCurrentNavMenu($event, 'clear')"
            class="h100"
            size="large"
            :hide-timeout="50"
            placement="bottom"
            trigger="click"
            :hide-on-click="true"
        >
            <div class="nav-menu-item" :class="state.currentNavMenu == 'clear' ? 'hover' : ''">
                <Icon :color="configStore.getColorVal('headerBarTabColor')" class="nav-menu-icon" name="el-icon-Delete" size="18" />
            </div>
            <template #dropdown>
                <el-dropdown-menu class="dropdown-menu-box">
                    <el-dropdown-item @click="onClearCache('tp')">{{ t('utils.Clean up system cache') }}</el-dropdown-item>
                    <el-dropdown-item @click="onClearCache('storage')">{{ t('utils.Clean up browser cache') }}</el-dropdown-item>
                    <el-dropdown-item @click="onClearCache('all')" divided>{{ t('utils.Clean up all cache') }}</el-dropdown-item>
                </el-dropdown-menu>
            </template>
        </el-dropdown>

        <!-- 管理员信息 -->
        <el-popover
            v-if="siteConfig.userInitialize"
            @show="onCurrentNavMenu(true, 'adminInfo')"
            @hide="onCurrentNavMenu(false, 'adminInfo')"
            placement="bottom-end"
            :hide-after="0"
            :width="260"
            trigger="click"
            popper-class="admin-info-box"
            v-model:visible="state.showAdminInfoPopover"
        >
            <template #reference>
                <div class="admin-info" :class="state.currentNavMenu == 'adminInfo' ? 'hover' : ''">
                    <el-icon size="18"><UserFilled /></el-icon>
                    <div class="admin-name">{{ adminInfo.username }}</div>
                </div>
            </template>
            <div>
                <div class="admin-info-base">
                    <el-avatar :size="70" :src="fullUrl(adminInfo.avatar)"></el-avatar>
                    <div class="admin-info-other">
                        <div class="admin-info-name">{{ adminInfo.nickname }}</div>
                        <div class="admin-info-lasttime">{{ adminInfo.last_login_time }}</div>
                    </div>
                </div>
                <div class="admin-info-footer">
                    <el-button @click="onAdminInfo" type="primary" plain>{{ t('layouts.personal data') }}</el-button>
                    <el-button @click="onLogout" type="danger" plain>{{ t('layouts.cancellation') }}</el-button>
                </div>
            </div>
        </el-popover>

        <!-- 配置 -->
        <div @click="configStore.setLayout('showDrawer', true)" class="nav-menu-item">
            <Icon :color="configStore.getColorVal('headerBarTabColor')" class="nav-menu-icon" name="fa fa-cogs" size="18" />
        </div>

        <Config />
        <TerminalVue />
    </div>
</template>

<script lang="ts" setup>
import { ElMessage, type PopoverInstance } from 'element-plus'
import { UserFilled } from '@element-plus/icons-vue'
import screenfull from 'screenfull'
import { reactive, ref,onMounted } from 'vue'
import { useI18n } from 'vue-i18n'
import Config from './config.vue'
import { logout } from '/@/api/backend/index'
import { postClearCache } from '/@/api/common'
import TerminalVue from '/@/components/terminal/index.vue'
import { editDefaultLang ,editDefaultLang2} from '/@/lang'
import { ArrowDown, Switch ,HomeFilled  } from '@element-plus/icons-vue'
import router from '/@/router'
import { useAdminInfo } from '/@/stores/adminInfo'
import { useConfig } from '/@/stores/config'
import { ADMIN_INFO, BA_ACCOUNT } from '/@/stores/constant/cacheKey'
import { useSiteConfig } from '/@/stores/siteConfig'
import { useTerminal } from '/@/stores/terminal'
import { fullUrl } from '/@/utils/common'
import { routePush } from '/@/utils/router'
import { Local, Session } from '/@/utils/storage'
import { hotUpdateState, reloadServer } from '/@/utils/vite'

const { t } = useI18n()

const adminInfo = useAdminInfo()
const configStore = useConfig()
const terminal = useTerminal()
const siteConfig = useSiteConfig()
const reloadHotServerPopover = ref<PopoverInstance>()

const state = reactive({
    isFullScreen: false,
    currentNavMenu: '',
    showLayoutDrawer: false,
    showAdminInfoPopover: false,
})

// 1. 从 localStorage 中读取存储的组织列表字符串
const storedOrgs = localStorage.getItem('userOrgIds') // 💡 请确保 Key 名与你项目一致
const parsedOrgList = storedOrgs ? storedOrgs.split(',') : ['LYTK','XRX']


// debugger;
const directly_loginOrgId =   localStorage.getItem('directly_loginOrgId') 


if(parsedOrgList.length ===1){
    const singleOrg = parsedOrgList[0]

    if(localStorage.getItem('loginOrgId') !== singleOrg){
        // debugger;
        // localStorage.setItem('loginOrgId', singleOrg)
    } 
}else{
    
}

// 2. 【核心修复】：初始化当前选中的组织时，必须【优先】读取你切换存入的 'loginOrgId'
// 如果读取不到（比如用户第一次登录），再默认取组织列表的第一个元素；如果连列表都没有，最后兜底 'LYTK'
const savedOrgId = localStorage.getItem('loginOrgId')
const defaultOrg = savedOrgId && parsedOrgList.includes(savedOrgId) 
    ? savedOrgId 
    : (parsedOrgList[0] || 'LYTK')



// 3. 组装响应式状态对象
const orgState = reactive({
  currentOrg:  directly_loginOrgId !='' ? directly_loginOrgId :defaultOrg, // ✅ 这样刷新页面后，就能牢牢记住你上次切换的组织了
  orgList: parsedOrgList
})

// if(directly_loginOrgId !=''){
//     orgState.currentOrg = directly_loginOrgId
// }

onMounted(()=>{

    console.log(orgState ,"a1212")
})
// 4. 切换组织点击事件
const handleOrgChange = (orgName: string) => {

    console.log(localStorage.getItem('userOrgIds')?.includes(orgName),"ADSF")

    if(!localStorage.getItem('userOrgIds')?.includes(orgName)){
        ElMessage.error("无权限")
        return
    }

  // 提示用户
  ElMessage.success(`已成功切换至组织：${orgName}`)
  
  // 写入缓存，以便刷新页面后初始化代码能够正确读取
  localStorage.setItem('loginOrgId', orgName)
   localStorage.setItem('directly_loginOrgId', orgName) // This also  needs to be addressed 
  orgState.currentOrg =orgName
  
  // 延迟刷新页面
  setTimeout(() => {
    // 💡 避坑提示：现代浏览器中 location.reload(true) 已经被废弃或等同于普通的 reload()
    // 如果想要确保不走缓存，可以直接使用普通的 location.reload()，
    // 因为你的重新初始化代码本身就是在前端实时计算的，不需要依赖服务器的硬刷新
    location.reload()
  }, 500);
}

const onCurrentNavMenu = (status: boolean, name: string) => {
    state.currentNavMenu = status ? name : ''
}

const onHotServerOpt = (opt: 'reload' | 'cancel') => {
    if (opt == 'cancel') {
        reloadHotServerPopover.value?.hide()
    } else {
        reloadServer('manual')
    }
}

const onFullScreen = () => {
    if (!screenfull.isEnabled) {
        ElMessage.warning(t('layouts.Full screen is not supported'))
        return false
    }
    screenfull.toggle()
    screenfull.onchange(() => {
        state.isFullScreen = screenfull.isFullscreen
    })
}

const onAdminInfo = () => {
    state.showAdminInfoPopover = false
    routePush({ name: 'routine/adminInfo' })
}

const onLogout = () => {
    logout().then(() => {
        Local.remove(ADMIN_INFO)
        // localStorage.removeItem('token') 2026年6月11日14:36:53 
        localStorage.clear()
        router.push({ name: 'adminLogin' })
    })
}

const onClearCache = (type: string) => {
    if (type == 'storage' || type == 'all') {
        const adminInfo = Local.get(ADMIN_INFO)
        const baAccount = Local.get(BA_ACCOUNT)
        Session.clear()
        Local.clear()
        Local.set(ADMIN_INFO, adminInfo)
        Local.set(BA_ACCOUNT, baAccount)
        if (type == 'storage') return
    }
    postClearCache(type).then(() => {})
}
</script>

<style scoped lang="scss">
.nav-menus.Default {
    border-radius: var(--el-border-radius-base);
    box-shadow: var(--el-box-shadow-light);
}
.reload-hot-server-content {
    font-size: var(--el-font-size-small);
    p {
        margin-bottom: 6px;
    }
    .reload-hot-server-buttons {
        display: flex;
        justify-content: flex-end;
    }
}
.nav-menus {
    display: flex;
    align-items: center;
    height: 100%;
    margin-left: auto;
    background-color: v-bind('configStore.getColorVal("headerBarBackground")');
    .nav-menu-item {
        height: 100%;
        width: 40px;
        display: flex;
        align-items: center;
        justify-content: center;
        cursor: pointer;
        .nav-menu-icon {
            box-sizing: content-box;
            color: v-bind('configStore.getColorVal("headerBarTabColor")');
        }
        &:hover {
            .icon {
                animation: twinkle 0.3s ease-in-out;
            }
        }
    }
    .admin-info {
        display: flex;
        height: 100%;
        padding: 0 10px;
        align-items: center;
        cursor: pointer;
        user-select: none;
        color: v-bind('configStore.getColorVal("headerBarTabColor")');
    }
    .admin-name {
        padding-left: 6px;
        white-space: nowrap;
    }
    .nav-menu-item:hover,
    .admin-info:hover,
    .nav-menu-item.hover,
    .admin-info.hover {
        background: v-bind('configStore.getColorVal("headerBarHoverBackground")');
    }
}
.dropdown-menu-box :deep(.el-dropdown-menu__item) {
    justify-content: center;
}
.admin-info-base {
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    padding-top: 10px;
    .admin-info-other {
        display: block;
        width: 100%;
        text-align: center;
        padding: 10px 0;
        .admin-info-name {
            font-size: var(--el-font-size-large);
        }
    }
}
.admin-info-footer {
    padding: 10px 0;
    margin: 0 -12px -12px -12px;
    display: flex;
    justify-content: space-around;
}
.pt2 {
    padding-top: 2px;
}

@keyframes twinkle {
    0% {
        transform: scale(0);
    }
    80% {
        transform: scale(1.2);
    }
    100% {
        transform: scale(1);
    }
}
</style>
