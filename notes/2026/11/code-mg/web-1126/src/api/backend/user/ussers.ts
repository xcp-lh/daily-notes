import createAxios from '/@/utils/axios'

const commonUrl = '/api/check'

export function getUserProfile(token) {
    return createAxios({
        url: commonUrl + '/getuserprofile',
        method: 'get',
        params: {
            token,
        },
    })
}
export function getUserName(token) {
    return createAxios({
        url: commonUrl + '/getusername',
        method: 'get',
        params: {
            token,
        },
    })
}
