import createAxios from '/@/utils/axios'

const baseUrl = '/api/check/'

const url = '/api/modules/'

export function navModules(orgId:any) {
    return createAxios({
        url: baseUrl + 'GetModulesTree?OrgId='+orgId,
        method: 'get',
    })
}
export function getorgsList() {
    return createAxios({
        url: baseUrl + 'getorgs',
        method: 'get',
    })
}

export function getOrgsByPermissionDenied() {  // 2026年1月15日14:05:30  获取所有部门（不收权限控制0
    return createAxios({
        url: baseUrl + 'GetOrgsByPermissionDenied',
        method: 'get',
    })
}
export function getNavByList() {
    return createAxios({
        url: baseUrl + 'getmodules',
        method: 'get',
    })
}
export function loadForRole(params) {
    return createAxios({
        url: url + 'loadforrole',
        method: 'get',
        params: { firstId: params }
    })
}
export function addNav(data: object) {
    return createAxios({
        url: url + 'add',
        method: 'POST',
        data
    })
}
export function deleteNav(data: object) {
    return createAxios({
        url: url + 'delete',
        method: 'POST',
        data
    })
}
export function updateNav(data: object) {
    return createAxios({
        url: url + 'update',
        method: 'POST',
        data
    })
}

