import createAxios from '/@/utils/axios'

// 批量删除
export function allDelete(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/Delete',
        method: 'post',
        data: data,
    })
}
// 获取任务主表状态分组统计
export function getTaskMainGroupByTaskStatus(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetTaskMainGroupByTaskStatus',
        method: 'get',
        params,
    })
}

//分派任务
export function assignTask(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/AssignTask',
        method: 'post',
        data: data,
    })
}
//工作汇报
export function workReport(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/WorkReport',
        method: 'post',
        data: data,
    })
}
// 个人任务清单
export function personalTaskList(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/PersonalTaskList',
        method: 'get',
        params,
    })
}

export function newAssignTaskList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/NewAssignTaskList',
        method: 'get',
        params,
    })
}
// 获取任务日志
export function getTaskLog(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetTaskLog',
        method: 'get',
        params,
    })
}
// 获取任务提交记录
export function getTaskSubmitLo(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetTaskSubmitLog',
        method: 'get',
        params,
    })
}

export function GetTaskLogById(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetTaskLogById',
        method: 'get',
        params,
    })
}
// 获取审批任务
export function getApproveTaskList(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetApproveTaskList',
        method: 'get',
        params,
    })
}
//获取全部待审批任务
export function getAllApproveTask(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetAllApproveTask',
        method: 'get',
        params,
    })
}

// 获取所有已处理的任务
export function getAllProcessedTask(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetAllProcessedTask',
        method: 'get',
        params,
    })
}
export function getPerfectProcessedTask(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetPerfectProcessedTask',
        method: 'get',
        params,
    })
}
//任务审批
export function approveTask(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/ApproveTask',
        method: 'post',
        data: data,
    })
}
//项目统计工时
export function getWorkingHoursSummary(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetWorkingHoursSummary',
        method: 'get',
        params,
    })
}

//个人统计工时 Individual work hours statistics 
export function getCurrentUserWorkingHours(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetCurrentUserWorkingHours',
        method: 'get',
        params,
    })
}

// 获取设备负责人列表
export function LoadEquipmentOwnerList(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/LoadEquipmentOwnerList',
        method: 'get',
        params,
    })
}

export function getCurrentLevel(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetCurrentLevel',
        method: 'get',
        params,
    })
}


export function getDiodeCurrentLevel(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetDiodeCurrentLevel',
        method: 'get',
        params,
    })
}