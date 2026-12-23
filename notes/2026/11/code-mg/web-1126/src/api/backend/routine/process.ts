import createAxios from '/@/utils/axios'

const baseUrl = '/api/flowschemes'

export function getProcessList(params) {
    return createAxios({
        url: baseUrl + '/load',
        method: 'get',
        params,
    })
}

