<template>
    <div class="container default-main">
        <!-- <gantt-table /> -->
         <!-- 为了解决在甘特图菜单 和所有项目菜单 切换时 导致对应的甘特图组件切换失效问题，因为他们的div的ID相同 ，只能用REF的方式解决，换div 里面的ID没有用-->
         <ganttTable ref="ganttTableRef" :page-key="'group'" />
    </div>
</template>

<script setup lang="ts">

// 定义组件名（关键：keep-alive会根据name识别组件）
// defineOptions({
//   name: 'GanttPageA'
// })
defineOptions({ name: 'personGantt'})

import { ref, onMounted ,onActivated,onDeactivated,onUnmounted } from 'vue'
// 引入gantt
import ganttTable from './ganttTable.vue'


const ganttTableRef = ref(null)  //子组件的ref , 用于调用其方法

onActivated( ()=>{

    console.log( ganttTableRef.value,'个人甘特图组件激活 activated')

     ganttTableRef.value?.initGantt()
})
</script>


<style lang="scss" scoped>
.container {
    height: 100%;
}
.default-main {
    margin-bottom: 20px;
    overflow: hidden;
}
</style>
