
<template>
  <el-dialog
    v-model="dialogVisible"
    :title="props.row.isHandle == '1' ? '编辑' : props.row.isHandle == '2' ? '详情' : '新增'"
    width="85%"
    top="1vh"
  >
    <div  class="container">


        <v-form-render
              ref="vFormRef"
            :form-json="formJson"
        
             v-model="formData"
            @field-change="onFieldChange"
            :show-validation-rules="true"
            :validation-rules="true"
        ></v-form-render>

    </div>

    <template #footer>
      <div>
        <el-button @click="dialogVisible = false">取消</el-button>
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
import { getLoadByFormId ,getOrgUserById } from '/@/api/backend/routine/forms'
import { useFormStore } from '/@/stores/formStore'
import { ElMessage } from 'element-plus'
import { useAdminInfo } from '/@/stores/adminInfo' 
import {  generateTaskNo } from '/@/api/backend/taskManage/list'



const userInfoStore = useAdminInfo();
const vFormRef = ref(null)  //vform3组件的 动态表单渲染器REF
const formData = ref({})  // 表单数据对象
const formJson = ref(null)  // 表单控件  0813
const formStore = useFormStore() //用来读取OA的动态表单属性json(可拖拽式的表单)
const dialogVisible = ref(false)


// const fixStr = ref('')   // 使用响应式数据
const fixArray = ref([])

const emits = defineEmits(['submit'])

const props = defineProps({
    visible: {
        type: Boolean,
        default: false,
    },
    row: {  //点击上数据
        type: Object,
        default: () => ({}),
    },
})


// 暴露方法给父组件调用
const setFormValue = (field , value) =>{
  console.log("显示需要更改的表单字段 " ,field ,value)

  // console.log(vFormRef.value ,"AA")
  if(vFormRef.value){
  
    vFormRef.value.setFieldValue(field, value);
  }
}



onMounted(async () => { // 这里在随着列表页渲染就开始执行
  // const formId = import.meta.env.VITE_VFORM3_PROCESS_TRIAL_OLD_TASK 
  // console.log(formId ,"有值 吗")  //2026年1月4日17:05:53 问题：想根据动态的formId来渲染不同的动态表单 但是这里在列表渲染的时候 就已经执行了。怎么办呢
//  let testObj ={};

//     try {
//       const params = { formId }
//       const formResponseData = await getLoadByFormId(params)
//       // console.log(formResponseData)
//       if (formResponseData.code === 200) {
//           // console.log(" 1add 拿到需要加载的表单")
//           formStore.setFormSchema(formId, formResponseData.result)
//             // console.log(" 2add 放入pinia")
//           testObj =JSON.parse(formResponseData.result);
//           formJson.value = testObj
//           // console.log(" 3 这是是在列表页渲染的时候 就把add.vue的动态表单给渲染出来了吗===> 是的")
      
//       }else{
//         console.log("请求失败")
//       }
//     } catch (err) {
//         console.log("都没有根据表单ID 获取到动态表单数据 就进入了error 为？")
//         //  debugger;
//         console.error('加载表单失败', err)
//     }

 
//         let fi =testObj.widgetList[testObj.widgetList.length -1];
//         let sec =fi.widgetList[0].cols;//107977
//         let third =sec[0].widgetList[0].options;
//         let projectObj =sec[0].widgetList[2].options;
//         let parentobj =sec[0].widgetList[3].options;
//         console.log(sec)
//         console.log(third.label)

//         projectObj.defaultValue =  props.row.project_id //"项目D"
//         parentobj.defaultValue = props.row.parent_id
       
//         third.defaultValue =  userInfoStore.username //"AAApengxingcan"
//         console.log(third.defaultValue)  
   

   
})


const onFieldChange =async (field,value) =>{
  //  console.log('字段变化：', field, value)
  
  if (field === 'dept_countersign') {
    // value 是数组，用户勾选的选项
        //  console.log( vFormRef.value.getFieldValue("project_name") ,"这是渲染成功 ，可以获取控件值了吧")
    // await doSomethingWith(value)
       const strDATA =  await getOrgUserById({id :value.join(',')})
        vFormRef.value.setFieldValue("review",    strDATA.data ) // 把guid 变成 用户的中文名称 
  }

  // if(field === 'application_code'){//申请单编号
  //   console.log("申请单编号")
     
  // } 

   if(field === 'project_name'){// 在页面上编辑才会有监听变化  ,通过这种方法拿到了，因为页面上肯定有必填字段，如果没有再研究
        vFormRef.value.setFieldValue("project_id", props.row.project_id);
        vFormRef.value.setFieldValue("parent_id", props.row.parent_id);
        console.log(userInfoStore.id ,"监听获取创建人ID")
        vFormRef.value.setFieldValue("create_id",userInfoStore.id);

 
        const res = await generateTaskNo(null) //由项目名称填写时触发申请单编号  （在OnMounted 里面不会触发 -- ）
              //  console.log(res,"申请单编号")
        if(res.code ===200) vFormRef.value.setFieldValue("application_code",    res.result )
        else    ElMessage.error("申请单编号生成失败") 
  }
}



const doSomethingWith = async(str) =>{

    if(!fixArray.value.includes(str)) fixArray.value.push(str)

    //  const strarsd = { id: reviewStr }
          const strarsd = { 
            id: fixArray.value.join(','),
            idList:  fixArray.value .value }
    const strDATA =  await getOrgUserById(strarsd)
 
    vFormRef.value.setFieldValue("review",    strDATA.data ) // 把guid 变成 用户的中文名称 
 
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
      
                
                // emits('submit', formData.value)
                emits('submit', formData)
            console.log("执行resetForm前") //表单必填提交成功后才重置表单  ，可以了测试
              vFormRef.value.resetForm()
              console.log("执行resetForm后")

               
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
  //  console.log(props.row,"在打开弹窗方法输出那")
  //  props.row.project_id = 'aaaaaaaaaaa'
    //  vFormRef.value.setFieldValue("project_id", '项目ID')
      //  console.log("啛啛喳喳",vFormRef.value)  //输出null
  //  console.log("点击流程申请按钮 打卡add.vue",rowData)
  // 如果是编辑/详情，回显数据
    if (handleMode === '1' || handleMode === '2') {
        // await nextTick()
  
            console.log(handleMode,"  update")
     
            // formData.value = JSON.parse(ss.flowInstance.frmData)
                
            let ss= { ...rowData }
            formData.value = JSON.parse(ss.flowInstance.frmData)
    
      await nextTick()

    } 
    else {
        
        console.log("error nothing");
    }
  
}


defineExpose({
    openDialog,
    setFormValue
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
    // .el-form-item__label {  //写在这里没用
    // white-space: normal;    /* 允许文字换行  */
    // line-height: 1.4;       /* 避免压到输入框 */
    //  word-break: break-word; /* 长文字强制换行 */
    // }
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
