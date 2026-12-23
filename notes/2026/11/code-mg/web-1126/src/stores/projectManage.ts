import { defineStore } from 'pinia'

export const userProjectManageStore = defineStore('projectManage',{

    state:() =>({
        searchForm:{
            taskName: '',
                managerNames: '', // 管理负责人
                projectSubName: '',  // 绑定项目简称下拉选择值
                projectNo: '',       // 绑定项目编号下拉选择值
                ownerNames: '',
                taskLabel: '',
                typeDetail: '',
                taskContent: '',
                taskStatus: '',
                planStartTimeRange: [] as string[],
                planEndTimeRange: [] as string[],
                createTimeRange: [] as string[],
                progressRange: [0, 100] as number[],
        },
        tableData :[],
        page :1,
        pageSize : 10,
    }),
    actions:{
        setSearchForm(payload :any){
            this.searchForm = {...this.searchForm,...payload}
        },
        resetSearchForm(){
            this.searchForm ={
                    taskName: '',
                        managerNames: '', // 管理负责人
                        projectSubName: '',  // 绑定项目简称下拉选择值
                        projectNo: '',       // 绑定项目编号下拉选择值
                        ownerNames: '',
                        taskLabel: '',
                        typeDetail: '',
                        taskContent: '',
                        taskStatus: '',
                        planStartTimeRange: [] as string[],
                        planEndTimeRange: [] as string[],
                        createTimeRange: [] as string[],
                        progressRange: [0, 100] as number[],
            }
        },
    },
    persist:{
        enabled:true ,//关键 ：开启持久化  (依靠 pinia-plugin-persistedstate)
    }
})