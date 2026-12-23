
<template>
  <el-dialog
    v-model="dialogVisible"
    :title="props.row.isHandle == '1' ? '编辑' : props.row.isHandle == '2' ? '详情' : '新增'"
    width="75%"
    fullscreen
    top="5vh"
  >
    <div  class="container" >
        <VFormRender
              ref="vFormRef"
            :form-json="formJson"
             v-model="formData"
            @field-change="onFieldChange"
            :show-validation-rules="true"
            :validation-rules="true"
        ></VFormRender>

    </div>

    <template #footer>
      <div>
        <el-button @click="dialogVisible = false">取消A</el-button>
        <el-button type="primary" @click="submitForm">
          {{ props.row.isHandle == '2' ? '下载' : '提交' }}  <!-- AAA提交-->
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup>

import { ref, computed, nextTick ,onMounted,watch} from 'vue'
import { VFormRender } from 'vform3-builds'  // 引入VForm3渲染器
import 'vform3-builds/dist/designer.style.css'  // 引入样式
import { getLoadByFormId } from '/@/api/backend/routine/forms'
import { useFormStore } from '/@/stores/formStore'
import { ElMessage } from 'element-plus'
import { useAdminInfo } from '/@/stores/adminInfo' 


const userInfoStore = useAdminInfo();
const vFormRef = ref(null)  //vform3组件的 动态表单渲染器REF
const formData = ref({})  // 表单数据对象
const formJson = ref(null)  // 表单控件  0813
const formStore = useFormStore() //用来读取OA的动态表单属性json(可拖拽式的表单)
const dialogVisible = ref(false)

const mode = ref('') // 1=编辑  2=详情  其他=新增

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



onMounted(async () => { // 这里在随着列表页渲染就开始执行
  const formId = import.meta.env.VITE_VFORM3_Single_Style_TASK
 let testObj ={};

    try {
      const params = { formId }
      const formResponseData = await getLoadByFormId(params)

      if (formResponseData.code === 200) {
          // console.log(" 1add 拿到需要加载的表单")
          formStore.setFormSchema(formId, formResponseData.result)
            // console.log(" 2add 放入pinia")
          testObj =JSON.parse(formResponseData.result);
          formJson.value = testObj
          // console.log(" 3 这是是在列表页渲染的时候 就把add.vue的动态表单给渲染出来了吗 是的")

      }else{
        console.log("请求失败")
      }
    } catch (err) {
        console.log("都没有根据表单ID 获取到动态表单数据 就进入了error 为？")
        console.error('加载表单失败', err)
    }


})


function onFieldChange(field,value) {
  console.log('字段变化：', field, value)
  
  if (field === 'dept_countersign') {
    // value 是数组，用户勾选的选项
    doSomethingWith(value)
  }
}

let reviewStr ="";
function doSomethingWith(str){
    console.log( vFormRef.value.getFieldValue("project_name") ,"这是渲染成功 ，可以获取控件值了吧")
    reviewStr =str +",";
      vFormRef.value.setFieldValue("review",reviewStr);
}


const submitForm = async () => {
    if (!vFormRef.value) {
        console.error('vFormRef is null')
        return
    }
    try {

       await  vFormRef.value.getFormData().then(formData => {
            // Form Validation OK
            // alert( JSON.stringify(formData) ) //这里是没问题的
                dialogVisible.value = false  //关闭弹窗组件


                // console.log(formData)  //在vue3组合式API中 这个是没有值的 只有formData.value才有值
                console.log(formData.value)
                // debugger;
                
                // emits('submit', formData.value)
                emits('submit', formData)
            }).catch(error => {
            ElMessage.error(error)            // Form Validation failed
            })


    } catch (error) {
        console.error('表单验证异常:', error)
        return false
    }
}

// 打开弹窗方法
const openDialog = async (rowData, handleMode) => {
  dialogVisible.value = true
   console.log("点击流程申请按钮 打卡add.vue")
  // 如果是编辑/详情，回显数据
    if (handleMode === '1' || handleMode === '2') {
            console.log(handleMode,"  update")
            let ss= { ...rowData }
            formData.value = JSON.parse(ss.flowInstance.frmData)
    
      await nextTick()

    } 
    else {
        
        console.log("测试样式 vue, - - error nothing");
    }
}


defineExpose({
    openDialog,
})
</script>

<style lang="scss" scoped>
// :deep(.el-form-item) {
//     margin-bottom: 4px;
// }
// :deep(.el-form-item__label) {
//     height: 24px;
//     line-height: 24px;
// }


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
