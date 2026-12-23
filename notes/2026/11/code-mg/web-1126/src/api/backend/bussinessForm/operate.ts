import createAxios from '/@/utils/axios'

export function getCustomData(params: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/Get',   //id 这里有个id参数
        method: 'get',
        params,
    })
}

export function getLoad(params: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/Load',   
        method: 'get',
        params,
    })
}


export function getLoadByMe(params: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/LoadByMe',   
        method: 'get',
        params,
    })
}

export function getNewLoadByMe(params: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/LoadByMe2',   
        method: 'get',
        params,
    })
}

//创建流程及业务表单数据
export function addCore(data: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/AddCore',
        method: 'post',
        data: data,
    })
}


export function updateCore(data: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/UpdateCore',
        method: 'post',
        data: data,
    })
}
export function deleteCore(data: anyObj) {
    return createAxios({
        url: '/api/ProcessTrialTask/DeleteCore',
        method: 'post',
        data: data,
    })
}

// export function getProjectTasksAsync(params: anyObj) {
//     return createAxios({
//         url: '/api/TaskProject/GetProjectTasks',
//         method: 'get',
//         params,
//     })
// }
