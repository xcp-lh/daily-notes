
import * as flowinstances from '/@/api/flowinstances'
import { ElMessage, ElMessageBox } from 'element-plus'

// 催审
export function handleUrge(row) {
  //防止重复点击
  if (row.isUrging) return
  row.isUrging = true

//   console.log(flowinstances ,"UUUUUUU")
//   console.log(row.flowInstance_id ,"flowInstanceId")
//   debugger
  flowinstances
    .urge({
      flowinstanceId: row.flowInstance_id,
    })
    .then(() => {
      ElMessage.success('催审成功')
    })
    .catch(err => {
      console.log(err)
    })
    .finally(() => {
      row.isUrging = false
    })
}

// 启动
export function handleStart(row, getList) {
  //防止重复点击
  if (row.isStarting) return
  let NodeDesignates = []

  console.log(row ,"这里面有没有chargeData 这是个什么参数？")
  // debugger
  // if (row.chargeData) {  // 不知道这个chargeData 是干嘛的
  //   const chargeData = JSON.parse(row.chargeData)
  //   const depMap = {}
  //   chargeData.forEach(item => {
  //     if (item.appointpersonno) {
  //       if (!depMap[item.depname]) {
  //         depMap[item.depname] = []
  //       }
  //       item.appointpersonno.split(',').forEach(no => {
  //         if (no) depMap[item.depname].push(no)
  //       })
  //     } else if (item.handoverPersonNo) {
  //       if (!depMap[item.depname]) {
  //         depMap[item.depname] = []
  //       }
  //       item.handoverPersonNo.split(',').forEach(no => {
  //         if (no) depMap[item.depname].push(no)
  //       })
  //     }
  //   })
  //   //  NodeDesignates = Object.values(depMap).map(arr => arr.join(';'))
  //   // NodeDesignates = Object.values(row.dept_countersign_str).map(arr => arr.join(';'))
    
  
  // }

  // 1.强制转为字符串（容错非字符串输入)
  const rawStr = String(row.dept_countersign_str);
  // 2.去两端空格 （返回字符串)
  const trimmedStr =    rawStr.trim();
  // debugger;
  const nodeArray = trimmedStr ? trimmedStr.split(',').map(item =>item.trim()) : [];
  console.log(nodeArray, 'NodeDesignates')
    // debugger;
  row.isStarting = true
  flowinstances
    .start({
      flowinstanceId: row.flowInstance_id,
      nodeDesignates: nodeArray,
    })
    .then(() => {
      getList()
      ElMessage.success('启动成功')
    })
    .catch(err => {
      console.log(err)
    })
    .finally(() => {
      row.isStarting = false
    })
  row.isStarting = false
}

// 撤销
export function handleRecall(row, getList) {
  //防止重复点击
 
 
  if (row.isRecalling) {
    // console.log("为什么会进入这里那 ")
    //  debugger;
    return
  }


  //  console.log(row,getList,"撤销")
  row.isRecalling = true
    // debugger;
  ElMessageBox.confirm('此操作将撤销该流程实例, 是否继续?', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      flowinstances
        .recall({
          flowinstanceId: row.flowInstance_id,
        })
        .then(() => {
             debugger;
          getList() // 这是为了刷新整个页面
          ElMessage.success('撤销成功')
        })
        .catch(err => {
             debugger;
          console.log(err)
        })
    })
    .catch(() => {
         debugger;
      ElMessage.info('已取消撤销')
    })
    .finally(() => {
         debugger;
      row.isRecalling = false
    })
}

//驳回通过的流程实例
export function handleReCallFinish(id, getList) {
  //弹出文本输入框，输入驳回原因
  ElMessageBox.prompt('将任何状态的表单驳回到开始状态', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    inputPattern: /\S/,
    inputType: 'textarea',
    inputErrorMessage: '请输入驳回原因',
  })
    .then(({ value }) => {
      flowinstances
        .rejecFinish({
          flowinstanceId: id,
          description: value,
        })
        .then(() => {
          ElMessage.success('驳回成功')
          getList()
        })
        .catch(err => {
          console.log(err)
        })
    })
    .catch(() => {
      ElMessage.info('已取消驳回')
    })
}
