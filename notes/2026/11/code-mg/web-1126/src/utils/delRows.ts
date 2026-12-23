/*
 * @Author: yubaolee <yubaolee@163.com> | ahfu~ <954478625@qq.com>
 * @Date: 2022-10-04 08:48:39
 * @LastEditTime: 2022-10-05 10:29:57
 * @Description:列表行删除扩展
 *              extensions/delRows是用于vue2中的mixins
 * @
 * @Copyright (c) 2022 by yubaolee | ahfu~ , All Rights Reserved.
 */

import { ElMessage, ElMessageBox, ElNotification } from 'element-plus'
export function delrows(objs, rows, callback) {
  ElMessageBox.confirm('是否确认删除?', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      objs.del(rows.map(u => u.id)).then(() => {
        ElNotification({
          title: '成功',
          message: '删除成功',
          type: 'success',
          duration: 2000,
        })
        if (callback != undefined) {
          callback()
        }
      })
    })
    .catch((ex) => {
      console.log(ex)
      ElMessage({
        type: 'info',
        message: '已取消',
      })
    })
}
