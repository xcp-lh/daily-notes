import createAxios from '/@/utils/axios'
import { useAdminInfo } from '/@/stores/adminInfo'

export const url = '/api/check/'

export function index() {
    return createAxios({
        url: url + 'index',
        method: 'get',
    })
}


export function getUserRolesByAccount(params: anyObj) {
    return createAxios({
        url: url + 'GetUserRolesByAccount',
        method: 'post',
        data: params,
    })
}

// export function getTaskEditorList(params: anyObj) {  // 任务编辑
//     return createAxios({ 
//         url: '/api/TaskProject/GetTaskEditorList',
//         method: 'get',
//         params,
//     })
// } 
export function login(params: object = {}) {
    return createAxios({
        url: url + 'login',
        data: params,
        method: 'post',
    })
}

export function logout() {
    const adminInfo = useAdminInfo()
    return createAxios({
        url: url + 'logout',
        method: 'POST',
        data: {
            refreshToken: adminInfo.getToken('refresh'),
        },
    })
}

/******* New Login  */
export function LoginStart(params: object = {}) {
    return createAxios({
        url: url + 'LoginStart',
        data: params,
        method: 'post',
    })
}


export function LogoutFinish(params: object = {}) {
    return createAxios({
        url: url + 'LoginStart',
        data: params,
        method: 'post',
    })
}
