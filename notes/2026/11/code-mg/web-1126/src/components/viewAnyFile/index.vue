<template>
    <el-dialog title="文件预览" v-model="dialogVisible" width="80%">
        <div style="height: 600px; overflow-y: auto">
            <vue-office-excel
                v-if="url.indexOf('.xlsx') > -1 || url.indexOf('.xls') > -1 || url.indexOf('.txt') > -1"
                :src="url"
                style="height: 500px"
            />
            <vue-office-docx v-else-if="url.indexOf('.docx') > -1 || url.indexOf('.doc') > -1" :src="url" style="height: 500px" />

            <embed v-else-if="url.indexOf('.pdf') > -1" :src="url" style="width: 100%; height: 500px" />
            <vue-office-pptx v-else-if="url.indexOf('.ppt') > -1 || url.indexOf('.pptx') > -1" :src="url" style="width: 100%; height: 500px" />
            <img :src="url" style="width: 100%; height: auto" v-else />
        </div>
    </el-dialog>
</template>
<script setup>
import { ref, computed } from 'vue'

import VueOfficeExcel from '@vue-office/excel'

import VueOfficeDocx from '@vue-office/docx'

import VueOfficePptx from '@vue-office/pptx' // new

const http = import.meta.env.VITE_AXIOS_BASE_URL
const dialogVisible = ref(false)

const props = defineProps({
    fileUrl: {
        type: String,
        default: '',
    },
})

const url = computed(() => {
    return http + props.fileUrl
})

const open = () => {
    dialogVisible.value = true
}

defineExpose({
    open,
})
</script>
