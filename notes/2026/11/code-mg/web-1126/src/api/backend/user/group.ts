import createAxios from '/@/utils/axios'

export function loadAllUser(params: any) {
    return createAxios({
        // url: '/api/users/loadall',
         url: '/api/users/Load',
        method: 'get',
        params
    })
}


export function getAllOrgs(params: any) {
  return createAxios({
    url: '/api/users/GetAllOrgs',
    method: 'get',
      params
  })
}


export function getTeamLoadAll(params: any) { // 2026年1月15日17:40:30 
  return createAxios({
    url: '/api/team/LoadAll',
    method: 'get',
      params
  })
}

export function addTeam(data: anyObj) {
    return createAxios({
        url: '/api/team/AddTeam',
        method: 'post',
        data: data,
    })
}

export function editTeam(data: anyObj) {
    return createAxios({
        url: '/api/team/EditTeam',
        method: 'post',
        data: data,
    })
}

export function getTeamDetail(params: any) {  
    return createAxios({
         url: '/api/team/LoadAll',
        method: 'get',
        params
    })
}

//获取MES产品基本
export function getMesProductBasisList(params: any) {  
    return createAxios({
        // url: '/api/users/loadall',
         url: '/api/TaskMains/GetMesProductBasisList',
        method: 'get',
        params
    })
}