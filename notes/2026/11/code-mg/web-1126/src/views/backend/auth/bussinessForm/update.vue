
<template>
  <el-dialog
    v-model="dialogVisible"
    :title="props.row.isHandle == '1' ? '编辑' : props.row.isHandle == '2' ? '详情' : ''"
    width="85%"
    top="1vh"
  >
    <div  class="container">

        <!-- <v-form-render
            :form-json="formJson"
            v-model="formData"
            ref="vFormRef"
            :show-validation-rules="true"
            :validation-rules="true"
        ></v-form-render> -->
          
       <v-form-render
            :form-json="formJson"
            :form-data="formData"
              @field-change="onFieldChange"
            :option-data="optionData"
            ref="vFormRef"
        ></v-form-render>
         
    </div>

    <template #footer>
      <div>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitForm">
          {{ props.row.isHandle == '2' ? '下载' : '保存' }}  <!-- AAA提交-->
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup>

import { ref, reactive,computed, nextTick,onMounted ,watch, readonly } from 'vue'
import { VFormRender } from 'vform3-builds'  // 引入VForm3渲染器
import 'vform3-builds/dist/designer.style.css'  // 引入样式
import { getLoadByFormId ,getOrgUserById } from '/@/api/backend/routine/forms'
import { useFormStore } from '/@/stores/formStore'
import { ElMessage } from 'element-plus'
import { useAdminInfo } from '/@/stores/adminInfo' 

import { getFlowinstanceById } from '/@/api/flowinstances'
const vFormRef = ref(null)  //vform3组件的 动态表单渲染器REF  
const formJson = ref({})
const formData = ref({})  // 表单数据对象
const optionData = reactive({})
// const optionData = ref({})  // ref 和 reactive 好像差不多
// const optionData = reactive({})
const formStore = useFormStore() //用来读取OA的动态表单属性json(可拖拽式的表单)
// const mode = ref('') // 1=编辑  2=详情  其他=新增

const dialogVisible = ref(false) //弹窗是否显示

const userInfoStore = useAdminInfo()

const emits = defineEmits(['submit'])

// onMounted(async () => {
//   // 1. 加载表单结构（必须有这个，不然控件都没了）
//   formJson.value = JSON.parse(formStore.formSchema)

//   // 2. 模拟异步获取数据库里的表单值（你的 row.flowInstance.frmData）
// //   const dbValue = '{"project_name":"1640分页OK","responsible_dept":"部门"}'
  
//   // 注意这里要转成对象
// //   formData.value = JSON.parse(dbValue)

// //   // 3. 等控件渲染完，再设置数据（可选）
// //   await nextTick()
// //   vFormRef.value.setFormData(formData.value)
// })

onMounted(async () => {  // 0814之前
  const formId =   import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK;
  try {

    console.log("从OA驳回 或者PLM主动撤回 进入编辑页面")
    var params ={
        formId :formId
    }

    const isDATA = formStore.getFormSchema(formId);
    if(isDATA){
      console.log("本地有动态表单控件数据则不需要读取")
       formJson.value = JSON.parse(isDATA); 

 
      // debugger
    }else{
      const formResponseData = await getLoadByFormId(params)
      if(formResponseData.code === 200){
          formStore.setFormSchema(formId, formResponseData.result)
          const mySchema = formStore.getFormSchema(formId)
          formJson.value = JSON.parse(mySchema); 
          console.log("在列表页加载的时候 ，update的表单控件渲染")
      }
    }


  } catch (err) {
    console.error('为什么一定要在Update页面去加载  ===》表单失败', err)
  }
})



// onMounted(async () => {  // 为什么会影响流程申请这个按钮呢
//   const formId = import.meta.env.VITE_VFORM3_PROCESS_TRIAL_TASK
 
//   try {
//     const params = { formId }
//     const formResponseData = await getLoadByFormId(params)
   
//     if (formResponseData.code === 200) {
//       formStore.setFormSchema(formId, formResponseData.result)

//       formJson.value = JSON.parse(formResponseData.result);


//     }
//   } catch (err) {
//     console.error('加载表单失败', err)
//   }
// })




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




const submitForm = async () => {
    if (!vFormRef.value) {
        console.error('vFormRef is null')
        return
    }
    try {
       await  vFormRef.value.getFormData().then(formData => {
                dialogVisible.value = false  //关闭弹窗组件
                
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


const onFieldChange =async (field,value) =>{
   console.log('字段变化：', field, value)
  
  if (field === 'dept_countersign') {
    // value 是数组，用户勾选的选项
        //  console.log( vFormRef.value.getFieldValue("project_name") ,"这是渲染成功 ，可以获取控件值了吧")
    // await doSomethingWith(value)
       const strDATA =  await getOrgUserById({id :value.join(',')})
        vFormRef.value.setFieldValue("review",    strDATA.data ) // 把guid 变成 用户的中文名称 
      //  console.log(vFormRef.value ,"这里到底有什么API")  //下次调试的时候 需要用到什么API就看这里就行了
         
          vFormRef.value.disableWidgets('dept_countersign')
          vFormRef.value.disableWidgets('application_code')
  }


   if(field === 'project_name'){// 在页面上编辑才会有监听变化  ,通过这种方法拿到了，因为页面上肯定有必填字段，如果没有再研究
        vFormRef.value.setFieldValue("project_id", props.row.project_id);
        vFormRef.value.setFieldValue("parent_id", props.row.parent_id);
        // console.log(userInfoStore.id ,"监听获取创建人ID")
        // vFormRef.value.setFieldValue("create_id",userInfoStore.id);


        //编辑时不触发 
        // const res = await generateTaskNo(null) //由项目名称填写时触发申请单编号  （在OnMounted 里面不会触发 -- ）
              //  console.log(res,"申请单编号")
        // if(res.code ===200) vFormRef.value.setFieldValue("application_code",    res.result )
        // else    ElMessage.error("申请单编号生成失败") 
  }
}



const openDialog = async (rowData, handleMode) => {
  dialogVisible.value = true
  
  // 确保弹窗DOM已渲染
  await nextTick()
  
  try {
    let getPar = { id: rowData.flowInstance_id }
    const response = await getFlowinstanceById(getPar)
    
    if(response.code === 200) {
      // 检查表单数据格式
      if (!response.result.frmContentData.includes('widgetList')) {
        ElMessage({
          message: '最新版表单设计不支持v4.4及以前版本的拖动表单，新增个表单试试~~',
          type: 'error',
        })
        return
      }
      
      // 解析表单结构和数据
      formJson.value = JSON.parse(response.result.frmContentData)
      const parsedData = JSON.parse(response.result.frmData)
      formData.value = parsedData
      
      // 确保表单组件已渲染完成再设置数据
      await nextTick()
      
      // 安全地设置表单数据
      if (vFormRef.value && typeof vFormRef.value.setFormData === 'function') {
        vFormRef.value.setFormData(parsedData)
        console.log('表单数据已成功设置')
      } else {
        console.warn('vFormRef或setFormData方法不可用')
      }
    } else {
      console.error('获取表单数据失败:', response.message)
      ElMessage.error('获取表单数据失败')
    }
  } catch (error) {
    console.error('打开编辑弹窗时发生错误:', error)
    ElMessage.error('加载表单数据时发生错误')
  }
}


defineExpose({
    openDialog,
})
</script>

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
