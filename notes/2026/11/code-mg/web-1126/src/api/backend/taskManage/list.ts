import createAxios from '/@/utils/axios'

export function getProjectList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProjectList',
        method: 'get',
        params,
    })
}

export function getUnApprovedProList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetUnApprovedProList',
        method: 'get',
        params,
    })
}

export function getMyProjectList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetMyProjectList',
        method: 'get',
        params,
    })
}

export function getMyRejectedList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetMyRejectedList',
        method: 'get',
        params,
    })
}


export function getErpProjectList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetErpProjectList',
        method: 'get',
        params,
    })
}

// 项目销售信息 2026年7月23日10:02:50
export function getProjectSalesInfoList(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetProjectSalesInfoList',
        method: 'get',
        params,
    })
}

export function getProjectSalesDetail(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/GetProjectSalesDetail',
        method: 'get',
        params,
    })
}

export function getProcessProjectList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProcessProjectList',
        method: 'get',
        params,
    })
}


export function getProjectSatistics(params: anyObj) { //2026年4月1日10:32:07 
    return createAxios({
        url: '/api/TaskProject/GetProjectSatistics',
        method: 'get',
        params,
    })
}


export function getProcessProjectSatistics(params: anyObj) { //工艺列表专用
    return createAxios({
        url: '/api/TaskProject/GetProcessProjectSatistics',
        method: 'get',
        params,
    })
}
export function getProjectListTestAsync() { // params: anyObj
    return createAxios({
        url: '/api/TaskProject/GetProjectListTest',  // 接口名称 太长 不行 getProjectListTestAsync
        method: 'get',
        // params,
    })
}

export function exportProjectMultiSheet(params: anyObj) {
    return createAxios({
        url: '/api/ExcelExport/ExportProjectMultiSheet2',
        method: 'get',
        params,
        responseType:'blob',
    })
}
export function getProjectTasksAsync(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProjectTasks',
        method: 'get',
        params,
    })
}
export function taskDetail(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/Get',
        method: 'get',
        params,
    })
}
export function getMesGanttList(params: anyObj) { // 2025年12月17日19:07:00 
    return createAxios({
        url: '/api/TaskProject/GetMesGanttList',
        method: 'get',
        params,
    })
}

export function getAllProjectTasks(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetAllProjectTasks',
        method: 'get',
        params,
    })
}
export function newAssignTaskList(params: anyObj) { //2025年10月30日16:38:29 
    return createAxios({
        url: '/api/TaskProject/NewAssignTaskList',
        method: 'get',
        params,
    })
}
export function getProjectListByUser(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProjectListByUser',
        method: 'get',
        params,
    })
}
export function getProjectListByUserToTree(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProjectListByUserToTree',
        method: 'get',
        params,
    })
}

export function getOptimizationTree(params: anyObj) { 
    return createAxios({
        url: '/api/TaskProject/GetOptimizationTree',
        method: 'get',
        params,
    })
} 

export function generateTaskNo(params: anyObj) { 
    return createAxios({
        url: '/api/ProcessTrialTask/GenerateTaskNo',
        method: 'get',
        params,
    })

    //     return createAxios({
    //     url: '/api/ProcessTrialTask/AddCore',
    //     method: 'post',
    //     data: data,
    // })
} 

export function loadChildrenApi(params: anyObj) { 
    return createAxios({
        url: '/api/TaskProject/loadChildren',
        method: 'get',
        params,
    })
} 

export function getPhaseDivisionList(params: anyObj) { 
    return createAxios({
        url: '/api/TaskProject/GetPhaseDivisionList',
        method: 'get',
        params,
    })
} 

export function phaseLoadChildren(params: anyObj) { 
    return createAxios({
        url: '/api/TaskProject/phaseLoadChildren',
        method: 'get',
        params,
    })
} 


export function getTaskEditorList(params: anyObj) {  // 任务编辑
    return createAxios({ 
        url: '/api/TaskProject/GetTaskEditorList',
        method: 'get',
        params,
    })
} 

export function getTopProjectList(params: anyObj) {  // 项目审批
    return createAxios({ 
        url: '/api/TaskProject/GetTopProjectList',
        method: 'get',
        params,
    })
} 
export function getNewTree(params: anyObj) { //任务分配 || 划分阶段， 有种情况不好搞：就是根节点是A负责人 ，它下面的所有子节点都没有他 就查不出来 ，等待下次更新
    return createAxios({
        url: '/api/TaskProject/NewGetProjectListByUserToTree',
        method: 'get',
        params,
    })
}


export function getWorkReportTaskByTeam(params: anyObj) {  // 2026年1月27日17:07:22  适配团队需求
    return createAxios({ 
        url: '/api/TaskProject/GetWorkReportTaskByTeam',
        method: 'get',
        params,
    })
} 


//获取MES的批号 、 今日过站数 、今日过站总时长  2025年10月11日15:01:42 
export function getMesBaseLotNoList(params: any) {  
    return createAxios({
         url: '/api/TaskMains/GetMesBaseLotNoList',
        method: 'get',
        params
    })
}

export function getMesJobByLotNo(params: any) {   // 根据批号获取作业站数据  2025年12月5日14:24:23 
    return createAxios({
         url: '/api/TaskMains/getMesJobByLotNo',
        method: 'get',
        params
    })
}
export function getProjectDailyProgress(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProjectDailyProgress',
        method: 'get',
        params,
    })
}

export function getHoldDescriptionList(params: anyObj) { // 2025年12月10日15:51:13 
    return createAxios({
        url: '/api/TaskProject/getHoldDescriptionList',
        method: 'get',
        params,
    })
}

export function getAbnoramlOrdersList(params: anyObj) { // 2026年1月21日11:39:47
    return createAxios({
        url: '/api/TaskProject/GetAbnoramlOrdersList',
        method: 'get',
        params,
    })
}

export function getTaskReportByType(params: anyObj) { // 2026年1月21日17:24:56 
    return createAxios({
        url: '/api/TaskProject/GetTaskReportByType',
        method: 'get',
        params,
    })
}


// 用来 补充替换 getProjectDailyProgress 的作用
export function getProjectDailyDetail(params: anyObj) {  // 2025年9月25日09:55:01 新增 
    return createAxios({
        url: '/api/TaskProject/GetProjectDailyDetail',
        method: 'get',
        params,
    })
}

export function getProjectAPQPList(params: anyObj) {   // 2026年9月20日16:19:56 
    return createAxios({
        url: '/api/TaskProject/GetProjectAPQPList',
        method: 'get',
        params,
    })
}

export function getRemainingHours(params: anyObj) {  // 2026年4月24日10:18:46 获取剩余工时
    return createAxios({
        url: '/api/TaskProject/GetRemainingHours',
        method: 'get',
        params,
    })
}

export function getAllCalendarList(params: anyObj) {  //  2025年11月11日17:05:05 用于处理数据慢的问题
    return createAxios({
        url: '/api/TaskProject/GetAllCalendarList',
        method: 'get',
        params,
    })
}
export function getTaskList(params: anyObj) {
    return createAxios({
        url: '/api/TaskMains/Load',
        method: 'get',
        params,
    })
}

export function addProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/AddProject',
        method: 'post',
        data: data,
    })
}

export function ExImportSheets(data: anyObj) {
    return createAxios({
        url: '/api/ExcelExport/ExImportSheets',
        method: 'post',
        data: data,
    })
}


export function getIndexProjectList(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/getIndexProjectList',
        method: 'get',
        params,
    })
}

export function addGreenProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/AddGreenProject',
        method: 'post',
        data: data,
    })
}


export function updatePlmFileByErfNo(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/UpdatePlmFileByErfNo',
        method: 'post',
        data: data,
    })
}

export function cancelPlmFileByErfNo(data: anyObj) { //取消免除上传
    return createAxios({
        url: '/api/TaskProject/CancelPlmFileByErfNo',
        method: 'post',
        data: data,
    })
}

export function getUserRolesByAccount(data: anyObj) {
    return createAxios({
        url: '/api/Check/GetUserRolesByAccount',
        method: 'post',
        data: data,
    })
}

export function loginToOA(data: anyObj) {
    return createAxios({
        url: '/api/Check/LoginToOA',
        method: 'post',
        data: data,
    })
}
export function addTask(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/AddTask',
        method: 'post',
        data: data,
    })
}
export function copyProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/CopyProject',
        method: 'post',
        data: data,
    })
}
export function updateTask(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/UpdateTask',
        method: 'post',
        data: data,
    })
}

export function mainUpdateTask(data: anyObj) { // 2025年9月11日15:02:47 ,和上面的updateTask 分开来 ，传入参数有问题
    return createAxios({
        url: '/api/TaskMains/MainUpdateTask',
        method: 'post',
        data: data,
    })
}
export function updateProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/UpdateProject',
        method: 'post',
        data: data,
    })
}

export function updateGreenProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/UpdateGreenProject',
        method: 'post',
        data: data,
    })
}


export function addTeamRelationProject(data: anyObj) {  // 2026年1月28日14:03:19 
    return createAxios({
        url: '/api/Team/AddTeamRelationProject',
        method: 'post',
        data: data,
    })
}

export function getTeamLoadAll(params: anyObj) { // 2026年1月27日17:41:43 
    return createAxios({
        url: '/api/Team/LoadAll',
        method: 'get',
        params,
    })
}

export function deleteTask(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/DeleteTask',
        method: 'post',
        data: data,
    })
}

export function deleteGreenTask(data: anyObj) {
    return createAxios({
        url: '/api/TaskMains/DeleteGreenTask',
        method: 'post',
        data: data,
    })
}

export function updateRecursionApproval(data: anyObj) {  // 2026年2月5日15:28:21
    return createAxios({
        url: '/api/TaskMains/RecursionApproval',
        method: 'post',
        data: data,
    })
}
// 项目分解
export function decompositionProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/DecompositionProject',
        method: 'post',
        data: data,
    })
}
// 项目拆分
export function splitProject(data: anyObj) {
    return createAxios({
        url: '/api/TaskProject/SplitProject',
        method: 'post',
        data: data,
    })
}
// 获取项目详情
export function getProjectDetailAsync(params: anyObj) {
    return createAxios({
        url: '/api/TaskProject/GetProjectDetail',
        method: 'get',
        params,
    })
}

export function getPersonHome(params: anyObj) {
    return createAxios({
        url: '/api/ProductReport/getPersonHome',
        method: 'get',
        params,
    })
}



export function saveProductReport(data: anyObj) { // 2026年4月9日11:08:25  保存
    return createAxios({
        url: '/api/Taskmains/SaveProductReport',
        method: 'post',
        data: data,
    })
}

export function getProductReportById(params: anyObj) { // 2026年4月10日17:04:45 
    return createAxios({
        url: '/api/Taskmains/GetProductReportById',
        method: 'get',
        params,
    })
}

export function getUserOpNameList(params: anyObj) { // 2026年6月30日15:14:41 
    return createAxios({
        url: '/api/Taskmains/getUserOpNameList',
        method: 'get',
        params,
    })
}

export function getUserOpDetailList(params: anyObj) { // 2026年7月1日09:12:57
    return createAxios({
        url: '/api/Taskmains/getUserOpDetailList',
        method: 'get',
        params,
    })
}