<script setup>
import printJS from 'print-js'
import { toPng } from 'html-to-image'

import { ref, computed, nextTick } from 'vue'

const printArea = ref(null)

const emits = defineEmits(['submit'])

const props = defineProps({
    visible: {
        type: Boolean,
        default: false,
    },
    row: {
        type: Object,
        default: () => ({}),
    },
})

const ruleForm = computed(() => props.row)
const isId = computed(() => props.row.isHandle)

const dialogVisible = ref(false)

const ruleFormRef = ref(null)

const submitForm = () => {
    dialogVisible.value = false
    if (isId.value == '2') {
        savePoster()
        return
    }
    emits('submit', ruleForm.value)
}

const openDialog = () => {
    dialogVisible.value = true
}

const savePoster = () => {
    nextTick(() => {
        toPng(printArea.value, {
            filter: (node) => {
                if (node.dataset && node.dataset.hasOwnProperty('ignore')) {
                    return false
                }
                return true
            },
        })
            .then((dataUrl) => {
                downloadBase64(dataUrl)
                printJS({
                    printable: dataUrl,
                    type: 'image',
                    documentTitle: `打印标题`,
                    style: 'body {margin-top: 0; background-color: #fff}',
                })
            })
            .finally(() => {})
    })
}
/** 下载图片 */
const downloadBase64 = (dataUrl, fileName = 'download', fileExtension = 'png') => {
    const byteCharacters = atob(dataUrl.split(',')[1])
    const byteArrays = []
    for (let offset = 0; offset < byteCharacters.length; offset += 10240) {
        const slice = byteCharacters.slice(offset, offset + 10240)
        const byteNumbers = new Array(slice.length)
        for (let i = 0; i < slice.length; i++) {
            byteNumbers[i] = slice.charCodeAt(i)
        }
        const byteArray = new Uint8Array(byteNumbers)
        byteArrays.push(byteArray)
    }
    const blob = new Blob(byteArrays, { type: 'application/octet-stream' })
    const blobUrl = URL.createObjectURL(blob)
    const creatDom = document.createElement('a')
    document.body.appendChild(creatDom)
    creatDom.href = blobUrl
    creatDom.download = `${fileName}.${fileExtension}`
    creatDom.click()
    document.body.removeChild(creatDom)
    URL.revokeObjectURL(blobUrl)
}

defineExpose({
    openDialog,
})
</script>

<template>
    <el-dialog
        v-model="dialogVisible"
        :title="isId == '1' ? '编辑' : isId == '2' ? '详情' : '新增'"
        width="65%"
        top="1vh"
        style="height: 1000px"
        @close="dialogVisible = false"
    >
        <div id="downPoster" ref="printArea" class="container default-main" style="height: 780px; overflow-y: auto">
            <div class="header-title">
                <el-input v-model="ruleForm.bak1" size="small" type="text" autocomplete="off" style="width: 200px" />
                <span>项目立项建议书</span>
            </div>

            <el-form v-model="ruleForm" ref="ruleFormRef" label-width="80px" class="form-container">
                <el-form-item>
                    <el-form-item label="项目编号" prop="projectNumber" label-width="100px">
                        <el-input size="small" v-model="ruleForm.projectNumber" type="text" autocomplete="off" />
                    </el-form-item>
                    <el-form-item label="记录编号" prop="recordNumber" class="marginLeft10" label-width="100px">
                        <el-input size="small" v-model="ruleForm.recordNumber" type="text" autocomplete="off" />
                    </el-form-item>
                </el-form-item>
                <div class="flex1">一、基本情况</div>
                <div class="panel-box">
                    <el-form-item label="项目类型：" prop="projectType" label-width="100px">
                        <el-radio-group v-model="ruleForm.projectType" size="small">
                            <el-radio label="1" value="1">工程建设</el-radio>
                            <el-radio label="2" value="2">设备采购</el-radio>
                            <el-radio label="3" value="3">设备优化升级</el-radio>
                            <el-radio label="4" value="4">研发项目（工艺研发、产品研发）</el-radio>
                            <el-radio label="5" value="5">其他</el-radio>
                        </el-radio-group>
                    </el-form-item>
                    <el-form-item>
                        <el-form-item label="项目名称" prop="projectName" label-width="100px">
                            <el-input size="small" v-model="ruleForm.projectName" type="text" autocomplete="off" />
                        </el-form-item>
                        <el-form-item label="制作日期" prop="creationDate" class="marginLeft10" label-width="100px">
                            <el-date-picker size="small" v-model="ruleForm.creationDate" type="date" placeholder="选择日期" />
                        </el-form-item>
                    </el-form-item>
                    <el-form-item>
                        <el-form-item label="建议部门/人" prop="suggestedBy" label-width="100px">
                            <el-input size="small" v-model="ruleForm.suggestedBy" type="text" autocomplete="off" />
                        </el-form-item>
                        <el-form-item label="项目责任主体" prop="projectOwner" class="marginLeft10" label-width="100px">
                            <el-input size="small" v-model="ruleForm.projectOwner" type="text" autocomplete="off" />
                        </el-form-item>
                    </el-form-item>
                </div>
                <div class="flex1">二、项目描述</div>
                <div class="flex1">1.项目背景与目的（必要性分析）</div>
                <el-form-item label="" prop="projectBackground">
                    <el-input size="small" v-model="ruleForm.projectBackground" type="textarea" :rows="3" autocomplete="off" />
                </el-form-item>
                <div class="flex1">2.项目目标（包含质量目标、时间目标、费用目标和交付结果的主要描述）</div>
                <el-form-item label="" prop="projectDesc">
                    <div class="panel-box">
                        <div class="displayFlex">
                            <span style="width: 75px">质量目标：</span>
                            <el-input size="small" v-model="ruleForm.qualityObjectives" autocomplete="off" style="width: 100%" />
                        </div>
                        <div class="displayFlex">
                            <span style="width: 75px">时间周期：</span>
                            <el-input size="small" v-model="ruleForm.timeSchedule" autocomplete="off" style="width: 100%" />
                        </div>
                        <div class="displayFlex">
                            <span style="width: 75px">费用目标：</span>
                            <el-input size="small" v-model="ruleForm.costObjectives" autocomplete="off" style="width: 100%" />
                        </div>
                        <div class="displayFlex">
                            <span style="width: 75px">交付结果：</span>
                            <el-input size="small" v-model="ruleForm.deliveryResults" autocomplete="off" style="width: 100%" />
                        </div>
                    </div>
                </el-form-item>
                <div class="flex1">三、项目里程碑计划（包含里程碑节点时间和成果）</div>
                <el-form-item label="" prop="projectSchedulePlan">
                    <el-input size="small" v-model="ruleForm.projectSchedulePlan" type="textarea" :rows="3" autocomplete="off" />
                </el-form-item>
                <div class="flex1">四、评价标准（说明项目成果在何种情况下将被接受）</div>
                <el-form-item label="" prop="evaluationCriteria">
                    <el-input size="small" v-model="ruleForm.evaluationCriteria" type="textarea" :rows="3" autocomplete="off" />
                </el-form-item>
                <div class="flex1">五、资源支持（主要包含人力、物力、资金等资源支持列举）</div>
                <el-form-item label="" prop="otherResourceSupport">
                    <div class="panel-box">
                        <div class="displayFlex">
                            <span style="width: 110px; text-align: right">人员配置：</span>
                            <el-input size="small" v-model="ruleForm.personnelAllocation" autocomplete="off" style="width: 100%" />
                        </div>
                        <div class="displayFlex">
                            <span style="width: 110px; text-align: right">预计费用：</span>
                            <el-input size="small" v-model="ruleForm.estimatedCost" type="number" autocomplete="off" style="width: 100%" />
                        </div>
                        <div class="displayFlex">
                            <span style="width: 110px; text-align: right">其他资源支持：</span>
                            <el-input size="small" v-model="ruleForm.otherResourceSupport" autocomplete="off" style="width: 100%" />
                        </div>
                    </div>
                </el-form-item>
                <el-form-item labe-width="200px">
                    <el-form-item label="项目主管部门审批" prop="projectManager" label-width="130px">
                        <el-input size="small" v-model="ruleForm.projectManager" type="text" autocomplete="off" />
                    </el-form-item>
                    <el-form-item label="总经理审批" prop="generalManager" class="marginLeft10" label-width="100px">
                        <el-input size="small" v-model="ruleForm.generalManager" type="text" autocomplete="off" />
                    </el-form-item>
                </el-form-item>
            </el-form>
        </div>
        <template #footer>
            <div style="margin-top: -74px">
                <el-button @click="dialogVisible = false">取消</el-button>
                <el-button type="primary" @click="submitForm(ruleFormRef)"> {{ isId == '2' ? '下载' : '提交' }} </el-button>
            </div>
        </template>
    </el-dialog>
</template>
<style lang="scss" scoped>
:deep(.el-form-item) {
    margin-bottom: 4px;
}
:deep(.el-form-item__label) {
    height: 24px;
    line-height: 24px;
}
.container {
    height: 100%;
    padding: 0 8px;
    background-color: #fff;
    .header-title {
        text-align: center;
        font-size: 16px;
        margin-bottom: 4px;
    }
    .panel-box {
        width: 100%;
        border: 1px solid #dcdfe6;
        padding: 10px;
        border-radius: 4px;
    }
}
.marginLeft10 {
    margin-left: 10px;
}
.flex1 {
    font-weight: bold;
    margin: 6px 0;
}
.displayFlex {
    display: flex;
    align-items: center;
    margin-bottom: 0px;
}
</style>
