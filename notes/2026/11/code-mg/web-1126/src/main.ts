import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import { loadLang } from '/@/lang/index'
import { registerIcons } from '/@/utils/common'
import ElementPlus from 'element-plus'
import mitt from 'mitt'
import pinia from '/@/stores/index'
import { directives } from '/@/utils/directives'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/display.css'
import 'font-awesome/css/font-awesome.min.css'
import '/@/styles/index.scss'

import { ElDialog } from 'element-plus'
import XEUtils from 'xe-utils'
import VXETable from 'vxe-table'

import 'vxe-table/lib/style.css'
import 'vxe-pc-ui/lib/style.css'

import VxeUI from 'vxe-pc-ui'

// 引入 vform3-builds
import VForm3 from 'vform3-builds' // 核心库
import 'vform3-builds/dist/designer.style.css' // 样式（设计器）
// import 'vform3-builds/dist/render.style.css' // 样式（渲染器）
// import VFormRender from 'vform3-builds/render.umd.js'
ElDialog.props.closeOnClickModal.default = false
ElDialog.props.closeOnPressEscape.default = false

async function start() {


    const app = createApp(App)
    app.use(pinia)

    // 全局语言包加载
    await loadLang(app)

    app.use(router)
     app.use(VxeUI)   // 注册 pc-ui 组件库   2025年11月18日14:43:52 
    app.use(VXETable) // 注册 table 主库
    app.use(ElementPlus)
    app.use(VXETable)

    app.use(VForm3)  //全局注册VForm3(同时注册了v-form-designe、v-form-render等组件)
    // 全局注册
    directives(app) // 指令
    registerIcons(app) // icons

    app.mount('#app')

    // modules start mark, Please do not remove.

    app.config.globalProperties.eventBus = mitt()
}
start()
