<template>
    <div class="container default-main">
        <!-- <gantt-table /> -->
          <ganttTable ref="ganttTableRef" :page-key="'admin'" />
    </div>
</template>
<script setup lang="ts">

defineOptions({ name: 'allGantt'})
// 引入gantt

import { ref, onMounted ,onActivated,onDeactivated,onUnmounted } from 'vue'
import ganttTable from './ganttTable.vue'

const ganttTableRef = ref(null)  //子组件的ref , 用于调用其方法

onActivated( ()=>{

    console.log( ganttTableRef.value,'所有项目甘特图组件激活 activated')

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
