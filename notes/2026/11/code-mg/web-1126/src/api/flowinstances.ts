/*
 * @Author: xingcan.peng <774691023@163.com> | xingcan.peng~ <774691023@163.com>
 * @Date: 2025-08-11 20:22:02
 * @LastEditTime: 2025-08-11 20:22:02
 * @Description:流程实例接口API
 * @
 * @Copyright (c) 2025 by yubaolee | xingcan.peng~ , All Rights Reserved.
 */
import createAxios from '/@/utils/axios'

const baseUrl = '/api/flowinstances'

export function getList(params :anyObj) {
      return createAxios({
        url: baseUrl+'/load',   
        method: 'get',
        params,
    })
}


export function getFlowinstanceById(params :anyObj) {
  return createAxios({
    url: baseUrl+'/Get',  
    method: 'get',
    params,
  })
}

// export function getMyApproval(params) {
//   return request({
//     url: '/flowinstances/LoadMyApproval',
//     method: 'get',
//     params,
//   })
// }

// export function getMyApprovalCount(params) {
//   return request({
//     url: '/flowinstances/LoadMyApprovalCount',
//     method: 'get',
//     params,
//   })
// }

// export function loadAllFlow(params) {
//   return request({
//     url: '/flowinstances/LoadAllFlow',
//     method: 'get',
//     params,
//   })
// }

// export function LoadAllFlowQuality(params) {
//   return request({
//     url: '/flowinstances/LoadAllFlowQuality',
//     method: 'get',
//     params,
//   })
// }



// export function queryHistories(params) {
//   return request({
//     url: '/flowinstances/queryHistories',
//     method: 'get',
//     params,
//   })
// }

// export function verify(data) {
//   return request({
//     url: '/flowinstances/verification',
//     method: 'post',
//     data,
//   })
// }

// 流程撤销 == 召回
export function recall(params:anyObj) {
  // return request({
  //   url: '/flowinstances/recall',
  //   method: 'post',
  //   data,
  // })

      return createAxios({
        url: baseUrl+'/recall',   
        method: 'post',
        data :params,
    })
}

export function rejecFinish(params:anyObj) {
  // return request({
  //   url: '/flowinstances/RejecFinish',
  //   method: 'post',
  //   data,
  // })
        return createAxios({
        url: baseUrl+'/RejecFinish',   
        method: 'post',
        data :params,
    })
}

//流程 启动
export function start(params:anyObj) {
  // return request({
  //   url: '/flowinstances/start',
  //   method: 'post',
  //   data,
  // })
      return createAxios({
        url: baseUrl+'/start',   
        method: 'post',
        data :params,
    })
}

export function add(params:anyObj) {
  // return request({
  //   url: '/flowinstances/add',
  //   method: 'post',
  //   params,
  // })
        return createAxios({
        url: baseUrl+'/add',   
        method: 'post',
       data :params,
    })
}

export function update(params:anyObj) {
  // return request({
  //   url: '/flowinstances/update',
  //   method: 'post',
  //   params,
  // })
          return createAxios({
        url: baseUrl+'/update',   
        method: 'post',
        data :params,
    })
}

export function del(params:anyObj) {
  // return request({
  //   url: '/flowinstances/delete',
  //   method: 'post',
  //   params,
  // })

      return createAxios({
        url: baseUrl+'/del',   
        method: 'post',
       data :params,
    })
}

// export function deleteFlowInstance(params:anyObj) {
//   return request({
//     url: '/flowinstances/DeleteFlowInstance',
//     method: 'post',
//     params,
//   })
// }

// //一键审批
// export function verifyAll(data) {
//   return request({
//     url: '/flowinstances/verifyAll',
//     method: 'post',
//     data,
//   })
// }

//催审  这是OA流程中 新加的接口 ，与实际业务无关
export function urge(params: anyObj) {
  // return request({
  //   url: '/flowinstances/urge',
  //   method: 'post',
  //   params,
  // })
  // console.log(baseUrl+'/urge' ,"11")
  // console.log(params , "222")

        return createAxios({
        url: baseUrl+'/urge',   
        method: 'post',
        data :params,  // axios 只有data参数才是默认post , 
    })
}

// export function add(data) {
//     return createAxios({
//         url: baseUrl + '/add',
//         method: 'post',
//         data,
//     })
// }


// //获取连续审批ID列表
// export function getContinuousApprovalIds(params: anyObj) {
//   return request({
//     url: '/flowinstances/getContinuousApprovalIds',
//     method: 'get',
//     params,
//   })
// }

// //总经理审批
// export function getManagerApproval(data) {
//   return request({
//       url: 'flowinstances/getManagerApproval',
//       method: 'post',
//       data
//   })
// }

//暂存
export function updateDraft(params:anyObj) {
  // return request({
  //   url: '/flowinstances/UpdateDraft',
  //   method: 'post',
  //   data,
  // })

  
        return createAxios({
        url: baseUrl+'/updateDraft',   
        method: 'post',
        data :params,
    })
}

// export function checkfile(data) {
//     return request({
//         url: '/flowinstances/checkfile',
//         method: 'post',
//         data,
//     })
// }
// export function checksysfile(data) {
//     return request({
//         url: '/flowinstances/checksysfile',
//         method: 'post',
//         data,
//     })
// }

// export function isApprovalRight(data) {
//     return request({
//         url: '/flowinstances/IsApprovalRight',
//         method: 'post',
//         data,
//     })
// }
 
// export function loadFlowInstance() {
//     return request({
//         url: '/flowinstances/LoadFlowInstance',
//         method: 'get',
//     })
// }

