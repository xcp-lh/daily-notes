import createAxios from '/@/utils/axios'

const commonUrl = '/api/check'

const userUrl = '/api/users'

export function getUserList(params) {
    return createAxios({
        url: userUrl + '/load',
        method: 'get',
        params,
    })
}
export function getAllOrgs() {
    return createAxios({
        url: userUrl + '/GetAllOrgs',
        method: 'get',
    })
}
export function getUserProfile(token) {
    return createAxios({
        url: commonUrl + '/getuserprofile',
        method: 'get',
        // params: {
        //     token,
        // },
    })
}
export function getUserName(token) {
    return createAxios({
        url: commonUrl + '/getusername',
        method: 'get',
        // params: {
        //     token,
        // },
    })
}
export function changeUserStatus(data) {
    return createAxios({
        url: userUrl + '/ChangeStatus',
        method: 'POST',
        data,
    })
}
export function addOrUpdateUser(data) {
    return createAxios({
        url: userUrl + '/addorupdate',
        method: 'POST',
        data,
    })
}
export function loadByRole(roleId) {
    return createAxios({
        url: userUrl + '/loadByRole',
        method: 'get',
        params: {
            page: 1,
            limit: 999999,
            roleId
        }
    })
}
