import { defineStore } from 'pinia'
import { ADMIN_INFO } from '/@/stores/constant/cacheKey'

import { getUserProfile } from '/@/api/backend/user/users'

export const useAdminInfo = defineStore('adminInfo', {
    state: () => {
        return {
            id: 0,
            username: '',
            nickname: '',
            avatar: '',
            last_login_time: '',
            token: '',
            refresh_token: '',
            password :'',
            super: false,
            isDepartmentLeader: false,
            orgName:'',
            testCount :10,
            approvalCount : 0, // 任务审批数字提示
            rejectedlCount : 0, // 被驳回待重新上传的任务
            overDueCount: 0, // 逾期的任务
            myProjectCount: 0, 
            org_id: '', // 新增组织ID字段，默认空字符串
        }
    },
    actions: {
        dataFill(state: string) {
            this.$state.token = state
        },
        removeToken() {
            this.token = ''
            this.refresh_token = ''
            this.approvalCount = 0
            this.rejectedlCount = 0
        },
        getUserStores(token: string) {
            getUserProfile(token).then((res) => {
                this.password = res?.result.password
                this.id = res?.result.id
                this.username = res.result.name
                this.org_id = res.result.org_id || '' // 假设接口返回 org_id
            })
        },
        setToken(token: string, type: 'auth' | 'refresh') {
            const field = type == 'auth' ? 'token' : 'refresh_token'
            this[field] = token
        },
        getToken(type: 'auth' | 'refresh' = 'auth') {
            return type === 'auth' ? this.token : this.refresh_token
        },
        setSuper(val: boolean) {
            this.super = val
        },
        setApprovalCount(val: number) {
            this.approvalCount = val
            // this.rejectedlCount =val
            console.log(" settings setApprovalCount succeed")
        },
        setRejectedlCount(val: number) {
            this.rejectedlCount =val
            console.log(" settings setRejectedlCount succeed")
        },
        setoverDueCount(val: number) {
            this.overDueCount =val
            console.log(" settings setRejectedlCount succeed")
        },
        setmyProjectCountCount(val: number) {
            this.myProjectCount =val
            console.log(" settingsCCCCCCCCCCCCCCCsucceed")
        },
        setIsDepartmentLeader(val: boolean) {
            this.isDepartmentLeader = val
            console.log(" settings succeed")
        },
        setOrgId(orgId: string,orgName: string) { // 新增修改 org_id 的方法
            this.org_id = orgId
            this.orgName = orgName
        },
    },
    persist: {
        key: ADMIN_INFO,
    },
})
