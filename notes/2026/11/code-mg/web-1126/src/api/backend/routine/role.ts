import createAxios from '/@/utils/axios'

const baseUrl = '/api/roles'

export function getRoleList(params) {
    return createAxios({
        url: baseUrl + '/load',
        method: 'get',
        params,
    })
}

/**
 * 是否忽略登录用户权限，直接获取全部数据
 * 用于可以跨部门选择角色的场景
 */
export function loadAll(params) {
    return createAxios({
        url: baseUrl + '/loadall',
        method: 'get',
        params,
    })
}

export function loadForUser(userId) {
    return createAxios({
        url: baseUrl + '/loadforuser',
        method: 'get',
        params: { userId: userId },
    })
}

export function add(data) {
    return createAxios({
        url: baseUrl + '/add',
        method: 'post',
        data,
    })
}

export function update(data) {
    return createAxios({
        url: baseUrl + '/update',
        method: 'post',
        data,
    })
}

export function del(data) {
    return createAxios({
        url: baseUrl + '/delete',
        method: 'post',
        data,
    })
}
// 添加用户
export function AssignRoleUsers(data) {
    return createAxios({
        url: '/api/AccessObjs/AssignRoleUsers',
        method: 'post',
        data,
    })
}
export function AssignRoleUsersMenu(data) {
    return createAxios({
        url: '/api/accessobjs/assign',
        method: 'post',
        data,
    })
}
