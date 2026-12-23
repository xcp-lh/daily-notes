<template>
    <template v-for="menu in props.menus">
        <template v-if="menu.children && menu.children.length > 0">
            <el-sub-menu @click="onClickSubMenu(menu)" :index="menu.meta.title" :key="menu.meta.title">
                <template #title>
                    <!-- <Icon :color="config.getColorVal('menuColor')" :name="menu.meta?.icon ? menu.meta?.icon : config.layout.menuDefaultIcon" /> -->
                    <el-icon>
                        <component :is="getIconComponent(menu.meta?.icon)" />
                    </el-icon>
                        <div class="menu-item-content">

                             <span>{{ menu.meta?.title ? menu.meta?.title : $t('noTitle') }}</span>
                             <el-badge 
                        v-if=" menu.meta?.title === '任务管理'"   
                            :value="userInfo.approvalCount"
                                    class="custom-badge" 
                                />
                        </div>
                   
                </template>
                <menu-tree :extends="{ ...props.extends, level: props.extends.level + 1 }" :menus="menu.children"></menu-tree>
            </el-sub-menu>
        </template>
        <template v-else>
            <el-menu-item :index="menu.path" :key="menu.path" @click="onClickMenu(menu)" v-if="menu?.meta?.title !== '项目详情'">
                <el-icon>
                    <component :is="getIconComponent(menu.meta?.icon)" />
                </el-icon>
                
                <!-- Add a wrapper for alignment -->
                <div class="menu-item-content">
                    <span class="menu-title">{{ menu.meta?.title ? menu.meta?.title : $t('noTitle') }}</span>
                         <!-- :value="0"  testCount ，任务管理这个一级节点并没有生效 -->
                    <el-badge 
                        v-if="menu.meta?.title === '待审批的任务' "   
                   :value="userInfo.approvalCount"
                        class="custom-badge" 
                    />

                    <el-badge 
                        v-else-if="menu.meta?.title === '被驳回待重新上传的项目' "   
                   :value="userInfo.rejectedlCount"
                        class="custom-badge" 
                    />
                <el-badge 
                        v-else-if="menu.meta?.title === '逾期的项目' "   
                   :value="userInfo.overDueCount"
                        class="custom-badge" 
                    />
                <el-badge  color="#67C23A"
                v-else-if="menu.meta?.title === '正在进行的项目' "   
                   :value="userInfo.myProjectCount"
                        class="custom-badge" 
                    />
                </div>
            </el-menu-item>
        </template>
    </template>
</template>
<script setup lang="ts">
import { useConfig } from '/@/stores/config'
import type { RouteRecordRaw } from 'vue-router'
import { getFirstRoute, onClickMenu } from '/@/utils/router'
import { ElNotification } from 'element-plus'
import { useI18n } from 'vue-i18n'
import { useAdminInfo } from '/@/stores/adminInfo'

const userInfo = useAdminInfo();
import * as Icons from '@element-plus/icons-vue'
import * as IconParkIcons from '@icon-park/vue-next'

const { t } = useI18n()
const config = useConfig()

interface Props {
    menus: RouteRecordRaw[]
    extends?: {
        level: number
        [key: string]: any
    }
}
const props = withDefaults(defineProps<Props>(), {
    menus: () => [],
    extends: () => {
        return {
            level: 1,
        }
    },
})

/**
 * sub-menu-item 被点击 - 用于单栏布局和双栏布局
 * 顶栏菜单：点击时打开第一个菜单
 * 侧边菜单（若有）：点击只展开收缩
 *
 * sub-menu-item 被点击时，也会触发到 menu-item 的点击事件，由 el-menu 内部触发，无法很好的排除，在此检查 level 值
 */
const onClickSubMenu = (menu: RouteRecordRaw) => {
    if (props.extends?.position == 'horizontal' && props.extends.level <= 1 && menu.children?.length) {
        const firstRoute = getFirstRoute(menu.children)
        if (firstRoute) {
            onClickMenu(firstRoute)
        } else {
            ElNotification({
                type: 'error',
                message: t('utils.No child menu to jump to!'),
            })
        }
    }
}

const getIconComponent = (iconName) => {
    const allIcons = {
        'element-plus': Icons,
        'icon-park': IconParkIcons,
    }
    for (const lib of ['element-plus', 'icon-park']) {
        if (allIcons[lib] && allIcons[lib][iconName]) {
            return allIcons[lib][iconName]
        }
    }
    return 'Menu'
}
</script>

<style scoped lang="scss">
.el-sub-menu .icon,
.el-menu-item .icon {
    vertical-align: middle;
    margin-right: 5px;
    width: 24px;
    text-align: center;
    flex-shrink: 0;
}
.is-active > .icon {
    color: var(--el-menu-active-color) !important;
}
.el-menu-item.is-active {
    background-color: v-bind('config.getColorVal("menuActiveBackground")');
}

.menu-item-content {
    display: flex;
    align-items: center; /* Vertical center */
    width: 100%;
}

.custom-badge {
    margin-left: 8px;
    display: flex;
    align-items: center;

    /* Deep selector to force internal alignment */
    :deep(.el-badge__content) {
        position: static;      /* Reset from absolute to static */
        transform: none;       /* Remove the 'pop-up' offset */
        height: 18px;          /* Match common line heights */
        line-height: 18px;
        padding: 0 6px;
        border: none;          /* Cleaner look in menus */
    }
}


</style>
