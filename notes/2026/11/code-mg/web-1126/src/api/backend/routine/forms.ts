import createAxios from '/@/utils/axios'

const baseUrl = '/api/forms'
const baseUrl2 = '/api/TaskMains'
export function getFormsList(params: any) {
    return createAxios({
        url: baseUrl + '/load',
        method: 'get',
        params,
    })
}




export function getLoadByFormId(params: any) {

    return createAxios({
        url: baseUrl + '/GetLoadByFormId',
        method: 'get',
        params,
    })
}



export function getOrgUserById(params: any) {  // 2025年10月29日10:38:25 

    return createAxios({
        url: baseUrl2 + '/GetOrgUserById',
        method: 'get',
        params,
    })
}