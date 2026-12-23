import { createRouter, createWebHashHistory } from 'vue-router'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import staticRoutes from '/@/router/static'
import { adminBaseRoutePath } from '/@/router/static/adminBase'
import { loading } from '/@/utils/loading'
import langAutoLoadMap from '/@/lang/autoload'
import { mergeMessage } from '/@/lang/index'
import { useConfig } from '/@/stores/config'
import { isAdminApp } from '/@/utils/common'
import { uniq } from 'lodash-es'
import { useAdminInfo } from '/@/stores/adminInfo'


const router = createRouter({
    history: createWebHashHistory(),
    routes: staticRoutes,
})

// router.beforeEach((to, from, next) => {
//     NProgress.configure({ showSpinner: false })
//     NProgress.start()
//     if (!window.existLoading) {
//         loading.show()
//         window.existLoading = true
//     }

//     // 按需动态加载页面的语言包-start
//     let loadPath: string[] = []
//     const config = useConfig()
//     if (to.path in langAutoLoadMap) {
//         loadPath.push(...langAutoLoadMap[to.path as keyof typeof langAutoLoadMap])
//     }
//     let prefix = ''
//     if (isAdminApp(to.fullPath)) {
//         prefix = './backend/' + config.lang.defaultLang

//         // console.log("backend下所有的文件夹")
//         // 去除 path 中的 /admin
//         const adminPath = to.path.slice(to.path.indexOf(adminBaseRoutePath) + adminBaseRoutePath.length)
//         if (adminPath) loadPath.push(prefix + adminPath + '.ts')
//     } else {
//         prefix = './frontend/' + config.lang.defaultLang
//         loadPath.push(prefix + to.path + '.ts')
//     }

//     // 根据路由 name 加载的语言包
//     if (to.name) {
//         loadPath.push(prefix + '/' + to.name.toString() + '.ts')
//     }

//     if (!window.loadLangHandle.publicMessageLoaded) window.loadLangHandle.publicMessageLoaded = []
//     const publicMessagePath = prefix + '.ts'
//     if (!window.loadLangHandle.publicMessageLoaded.includes(publicMessagePath)) {
//         loadPath.push(publicMessagePath)
//         window.loadLangHandle.publicMessageLoaded.push(publicMessagePath)
//     }

//     // 去重
//     loadPath = uniq(loadPath)

//     for (const key in loadPath) {
//         loadPath[key] = loadPath[key].replaceAll('${lang}', config.lang.defaultLang)
//         if (loadPath[key] in window.loadLangHandle) {
//             window.loadLangHandle[loadPath[key]]().then((res: { default: anyObj }) => {
//                 const pathName = loadPath[key].slice(loadPath[key].lastIndexOf(prefix) + (prefix.length + 1), loadPath[key].lastIndexOf('.'))
//                 mergeMessage(res.default, pathName)
//             })
//         }
//     }
//     // 动态加载语言包-end

//     next()
// })


router.beforeEach((to, from, next) => {
    NProgress.configure({ showSpinner: false })
    NProgress.start()
    if (!window.existLoading) {
        loading.show()
        window.existLoading = true
    }

    // ==================== 【核心扩展逻辑：PLM 接收 OA 的 Token】 ====================
    // ==================== 【安全修改：彻底消除 URLSearchParams 报错】 ====================
    // 1. 放弃原生 URL 字符串截取，直接利用 Vue Router 已经为你解析好的 to.query
    // 这样 100% 不会产生无法转换的序列错误
    const ssoToken = to.query && (to.query.sso_token as string);

    if (ssoToken) {
        // 2. 将 Token 存入 PLM 本地的前端缓存中
        // 💡 避坑提示：请确保这里的 "token" 键名，与你 PLM 登录成功时存 Token 的 LocalStorage 键名完全一致
        localStorage.setItem("token", ssoToken);

        // 如果 PLM 项目里使用了 Pinia 或 Vuex 状态机存储 token，建议在这里同步更新：
        // const userStore = useUserStore(); // 举例：Pinia 的写法的
        // userStore.setToken(ssoToken);

            const adminInfo = useAdminInfo()

                    adminInfo.dataFill(ssoToken)
            // localStorage.setItem('token', res.token)
            localStorage.setItem('loginOrgId',   'LYTK')//res.loginOrgId)

            adminInfo.getUserStores(ssoToken)  //这里调后端API :getuserprofile  感觉可以在这里获取用户的组件ID

        // 3. 擦除 URL 上的参数并重新进入（防止刷新时重复触发，也更美观）
        // 抹除后下一次触发守卫时 ssoToken 为空，就会正常往下走原有的语言包加载逻辑了
        next({ path: to.path, query: {} });
        return;
    }
    // ==================== 【核心扩展逻辑】结束 ====================

    // 按需动态加载页面的语言包-start
    let loadPath: string[] = []
    const config = useConfig()
    if (to.path in langAutoLoadMap) {
        loadPath.push(...langAutoLoadMap[to.path as keyof typeof langAutoLoadMap])
    }
    let prefix = ''
    if (isAdminApp(to.fullPath)) {
        prefix = './backend/' + config.lang.defaultLang

        // console.log("backend下所有的文件夹")
        // 去除 path 中的 /admin
        const adminPath = to.path.slice(to.path.indexOf(adminBaseRoutePath) + adminBaseRoutePath.length)
        if (adminPath) loadPath.push(prefix + adminPath + '.ts')
    } else {
        prefix = './frontend/' + config.lang.defaultLang
        loadPath.push(prefix + to.path + '.ts')
    }

    // 根据路由 name 加载的语言包
    if (to.name) {
        loadPath.push(prefix + '/' + to.name.toString() + '.ts')
    }

    if (!window.loadLangHandle.publicMessageLoaded) window.loadLangHandle.publicMessageLoaded = []
    const publicMessagePath = prefix + '.ts'
    if (!window.loadLangHandle.publicMessageLoaded.includes(publicMessagePath)) {
        loadPath.push(publicMessagePath)
        window.loadLangHandle.publicMessageLoaded.push(publicMessagePath)
    }

    // 去重
    loadPath = uniq(loadPath)

    for (const key in loadPath) {
        loadPath[key] = loadPath[key].replaceAll('${lang}', config.lang.defaultLang)
        if (loadPath[key] in window.loadLangHandle) {
            window.loadLangHandle[loadPath[key]]().then((res: { default: anyObj }) => {
                const pathName = loadPath[key].slice(loadPath[key].lastIndexOf(prefix) + (prefix.length + 1), loadPath[key].lastIndexOf('.'))
                mergeMessage(res.default, pathName)
            })
        }
    }
    // 动态加载语言包-end

    next()
})


// 路由加载后
router.afterEach(() => {
    if (window.existLoading) {
        loading.hide()
    }
    NProgress.done()
})

export default router
