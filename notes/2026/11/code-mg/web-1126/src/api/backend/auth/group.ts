import createAxios from '/@/utils/axios'

export function getAdminRules() {
    return createAxios({
        url: '/admin/auth.Rule/index',
        method: 'get',
    })
}
export function projectlist(params: anyObj) {
    return createAxios({
        url: '/api/ProjectProposals/Load',
        method: 'get',
        params
    })
}

export function getWaitStayList(params: anyObj) { //2026年1月14日10:03:00 
    return createAxios({
        url: '/api/ProcessTrialTask/GetWaitStayList',
        method: 'get',
        params
    })
}

export function updateWaitByLotNo(data: anyObj) { // 2026年1月14日11:35:46 
    return createAxios({
        url: '/api/ProcessTrialTask/UpdateWaitByLotNo',
        method: 'post',
        data: data,
    })
}

export function addproject(data: anyObj) {
    return createAxios({
        url: '/api/ProjectProposals/Add',
        method: 'post',
        data: data,
    })
}
export function updateproject(data: anyObj) {
    return createAxios({
        url: '/api/ProjectProposals/Update',
        method: 'post',
        data: data,
    })
}
export function deleteproject(data: anyObj) {
    return createAxios({
        url: '/api/ProjectProposals/Delete',
        method: 'post',
        data: data,
    })
}
