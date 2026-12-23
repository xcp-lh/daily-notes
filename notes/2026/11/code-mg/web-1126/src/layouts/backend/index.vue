<template>
    <component :is="config.layout.layoutMode"></component>
</template>

<script setup lang="ts">
import { reactive } from 'vue'
import { useConfig } from '/@/stores/config'
import { useNavTabs } from '/@/stores/navTabs'
import { useTerminal } from '/@/stores/terminal'
import { useSiteConfig } from '/@/stores/siteConfig'
import { useAdminInfo } from '/@/stores/adminInfo'
import { useRoute } from 'vue-router'
import Default from '/@/layouts/backend/container/default.vue'
import Classic from '/@/layouts/backend/container/classic.vue'
import Streamline from '/@/layouts/backend/container/streamline.vue'
import Double from '/@/layouts/backend/container/double.vue'
import { onMounted, onBeforeMount } from 'vue'
import { Session } from '/@/utils/storage'
// import { index } from '/@/api/backend'
import { handleAdminRoute, getFirstRoute, routePush } from '/@/utils/router'
// import router from '/@/router/index'


import {
    getMyProjectList,getProjectSatistics,
    getMyRejectedList } from '/@/api/backend/taskManage/list'
import { getApproveTaskList } from '/@/api/backend/taskManage/taskMains'
import { adminBaseRoutePath } from '/@/router/static/adminBase'
import { useEventListener } from '@vueuse/core'
import { BEFORE_RESIZE_LAYOUT } from '/@/stores/constant/cacheKey'
import { isEmpty } from 'lodash-es'
import { setNavTabsWidth } from '/@/utils/layout'

import { navModules,getorgsList } from '/@/api/backend/routine/config'
import { userInfo } from 'os'

// import { resData } from './resData'

defineOptions({
    components: { Default, Classic, Streamline, Double },
})

const terminal = useTerminal()
const navTabs = useNavTabs()
const config = useConfig()
const route = useRoute()
const siteConfig = useSiteConfig()
const adminInfo = useAdminInfo()

const state = reactive({
    autoMenuCollapseLock: false,
})

onMounted(() => {
    // if (!adminInfo.token) return router.push({ name: 'adminLogin' })

    init()
    setNavTabsWidth()
    useEventListener(window, 'resize', setNavTabsWidth)
})
onBeforeMount(() => {
    onAdaptiveLayout()
    useEventListener(window, 'resize', onAdaptiveLayout)
})

const init = async () => {
    // const res = await navModules()
    // const orgResponseData = await getorgsList();
    // if(orgResponseData.code === 200){
    //     let itemOrg = orgResponseData.result[0].id;
        
    //     // 设置 org_id
    //     adminInfo.setOrgId(itemOrg)
    // }
        // 并发请求
    const [res, orgResponseData] = await Promise.all([ //xingcan.peng -update
      navModules(localStorage.getItem("loginOrgId").toString()),
      getorgsList()
    ]);

    if (orgResponseData.code === 200 && orgResponseData.result?.length > 0) {
      const itemOrg = orgResponseData.result[0].id


    //   console.log(localStorage.getItem("loginOrgId").toString()," AAA我想成为Android逆向")
      console.log(orgResponseData.result,"为什么是undefined  呢")
      localStorage.setItem("isAdministrators",orgResponseData.result[0].isAdministrators )
      localStorage.setItem("userOrgIds",orgResponseData.result[0].userOrgIds )
      adminInfo.setIsDepartmentLeader(orgResponseData.result[0].isDepartmentLeader)
      // 设置 org_id
      adminInfo.setOrgId(itemOrg,orgResponseData.result[0].name);
    }
    
    if(res.code === 200){
        if(res.result.length === 0){ 
            console.log("当前用户未配置菜单")
            return
        }
    }


    // 正在进行的（负责人项目）
    var oneRes = await getProjectSatistics({ allDataFlag : '8' ,orgId:localStorage.getItem("loginOrgId").toString()})
    if(oneRes.code === 200) adminInfo.setmyProjectCountCount(oneRes.data.inProgress)

    const myPro_Res = await getMyProjectList({ allDataFlag : '6'})
    if(myPro_Res.code === 200) adminInfo.setoverDueCount(myPro_Res.count)

     const rej_Res = await getMyRejectedList({ allDataFlag : '7'})
    if(rej_Res.code === 200) adminInfo.setRejectedlCount(rej_Res.count)

    const tApprove = await getApproveTaskList( {
        page: 1,
        limit: 100,
        isOnlyNumber:1, //只查数量
        orgId: localStorage.getItem("loginOrgId")?.toString(),
        search:'',
    })

    if(tApprove.code === 200) adminInfo.setApprovalCount(tApprove.count)

    const resData = {
        menus: res.result
            .map((menu) => ({
                ...menu.item,
                pid: menu.item.id,
                type: 'menu',
                title: menu.item.name,
                icon: menu.item.iconName,
                menu_type: 'tab',
                url: '',
                name: menu.item.url,
                path: menu.item.url,
                keepalive: menu.item.url,
                children: menu.children
                    .map((child) => {
                        return {
                            ...child.item,
                            type: 'menu',
                            pid: menu.item.id,
                            title: child.item.name,
                            icon: child.item.iconName,
                            menu_type: 'tab',
                            url: '',
                            name: child.item.url,
                            path: child.item.url,
                            keepalive: child.item.url,
                        }
                    })
                    .sort((a, b) => a.sortNo - b.sortNo),
            }))
            .sort((a, b) => a.sortNo - b.sortNo),
        adminInfo: {
            id: 1,
            username: 'admin',
            nickname: 'Admin',
            avatar: '/static/images/avatar.png',
            last_login_time: '2024-12-04 10:00:32',
            super: true,
        },
        siteConfig: {
            siteName: 'PLM产品生命周期管理',
            version: 'v1.0.0',
            // cdnUrl: '',  // '//demo.buildadmin.com', 应该没用吧，这两个url在内网环境下 报错
            // apiUrl: '',// 'https://buildadmin.com',
            cdnUrl: '//demo.buildadmin.com', 
            apiUrl:  'https://buildadmin.com',
            upload: {
                maxSize: 10485760,
                saveName: '/storage/{topic}/{year}{mon}{day}/{fileName}{fileSha1}{.suffix}',
                allowedSuffixes: 'jpg,png,bmp,jpeg,gif,webp,zip,rar,wav,mp4,mp3',
                allowedMimeTypes: [],
                mode: 'local',
            },
        },
        terminal: {
            phpDevelopmentServer: false,
            npmPackageManager: 'pnpm',
        },
    }

    // index().then((res) => {
    siteConfig.dataFill(resData.siteConfig)
    terminal.changePackageManager(resData.terminal.npmPackageManager)
    terminal.changePHPDevelopmentServer(resData.terminal.phpDevelopmentServer)
    siteConfig.setInitialize(true)

    if (!isEmpty(resData.adminInfo)) {
        adminInfo.dataFill(resData.adminInfo)
        siteConfig.setUserInitialize(true)
    }

    if (resData.menus) {
        handleAdminRoute(resData.menus)

        // 预跳转到上次路径
        if (route.params.to) {
            const lastRoute = JSON.parse(route.params.to as string)
            if (lastRoute.path != adminBaseRoutePath) {
                let query = !isEmpty(lastRoute.query) ? lastRoute.query : {}
                routePush({ path: lastRoute.path, query: query })
                return
            }
        }

        // 跳转到第一个菜单
        let firstRoute = getFirstRoute(navTabs.state.tabsViewRoutes)
        if (firstRoute) routePush(firstRoute.path)
    }
    // })
}

const onAdaptiveLayout = () => {
    let defaultBeforeResizeLayout = {
        layoutMode: config.layout.layoutMode,
        menuCollapse: config.layout.menuCollapse,
    }
    let beforeResizeLayout = Session.get(BEFORE_RESIZE_LAYOUT)
    if (!beforeResizeLayout) Session.set(BEFORE_RESIZE_LAYOUT, defaultBeforeResizeLayout)

    const clientWidth = document.body.clientWidth
    if (clientWidth < 1024) {
        /**
         * 锁定窗口改变自动调整 menuCollapse
         * 避免已是小窗且打开了菜单栏时，意外的自动关闭菜单栏
         */
        if (!state.autoMenuCollapseLock) {
            state.autoMenuCollapseLock = true
            config.setLayout('menuCollapse', true)
        }
        config.setLayout('shrink', true)
        config.setLayoutMode('Classic')
    } else {
        state.autoMenuCollapseLock = false
        let beforeResizeLayoutTemp = beforeResizeLayout || defaultBeforeResizeLayout

        config.setLayout('menuCollapse', beforeResizeLayoutTemp.menuCollapse)
        config.setLayout('shrink', false)
        config.setLayoutMode(beforeResizeLayoutTemp.layoutMode)
    }
}
</script>
