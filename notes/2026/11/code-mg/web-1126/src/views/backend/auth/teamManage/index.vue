<template>
  <div class="team-maintain-container">
    <!-- 顶级查询区域 -->
    <div class="search-panel">
      <div class="search-group">
        <label class="search-label">团队名称：</label>
        <input
          class="search-input"
          v-model="searchForm.team_name"
          placeholder="请输入团队名称模糊查询"
          @keyup.enter="handleSearch"
        >
      </div>
      <div class="search-group">
        <label class="search-label">状态：</label>
        <select class="search-select" v-model="searchForm.status">
          <option value="">全部</option>
          <option value="ACTIVE">启用</option>
          <option value="INACTIVE">禁用</option>
        </select>
      </div>
      <div class="search-actions">
        <button class="btn primary-btn" @click="handleSearch">查询</button>
        <button class="btn default-btn" @click="handleReset">重置</button>
        <button class="btn success-btn" @click="handleAdd">+ 新增团队</button>
      </div>
    </div>

    <!-- 团队列表：v-bind="gridOptions" -->
    <vxe-grid ref="gridRef" v-bind="gridOptions">
      <!-- 状态列自定义模板 -->
      <template #default_status="{ row }">
        <span class="status-tag" :class="row.status === 'ACTIVE' ? 'active' : 'inactive'">
          {{ row.status === 'ACTIVE' ? '启用' : '禁用' }}
        </span>
      </template>
      <!-- 操作列自定义模板 -->
      <template #default_operation="{ row }">
        <button class="op-btn edit-btn" @click="handleEdit(row)">编辑</button>
        <button class="op-btn delete-btn" @click="handleDelete(row)">删除</button>
      </template>
    </vxe-grid>

    <!-- 新增/编辑弹窗（集成树形下拉） -->
    <teleport to="body">
      <div class="modal-mask" v-if="modalVisible">
        <div class="modal-container">
          <div class="modal-header">
            <h3>{{ isEdit ? '编辑团队' : '新增团队' }}</h3>
            <button class="close-btn" @click="modalVisible = false">×</button>
          </div>
          <div class="modal-body">
            <form class="form-group">
              <label>团队名称：</label>
              <input class="form-input" v-model="formData.team_name" placeholder="请输入团队名称">
            </form>

            <!-- 新增：部门选择（树形下拉） -->
            <!-- <form class="form-group" >
              <label>所属部门：</label>
              <el-tree-select
                :data="orgsTree"
                :props="treeSelectProps"
                node-key="value"
                placeholder="默认全部可见"
                multiple
                show-checkbox
                check-strictly
                v-model="formData.orgIdList"
                @change="handleDeptChange"
              ></el-tree-select>
            </form> -->

            <form class="form-group">
              <label>选择用户：</label>
              <!-- 外层包裹tooltip，悬浮显示完整名单（无需额外字段，直接用计算属性） -->
              <el-tooltip
                v-if="formData.selectedUsers.length > 0"
                placement="top"
                :content="fullUserText"
                max-width="600px"
                enterable
              >
                <!-- 输入框：绑定原有逻辑的userDisplayText字段，只读 + 固定宽度 -->
                <input
                  class="form-input"
                  v-model="formData.userDisplayText"
                  placeholder="选择用户："
                  @click="showdepUserDialog()"
                  readonly
                >
              </el-tooltip>
              <!-- 无选中用户时，直接展示输入框 -->
              <input
                v-else
                class="form-input"
                placeholder="选择用户："
                @click="showdepUserDialog()"
                readonly
              >

              <!-- 查看全部按钮：超过10人时显示 -->
              <el-button
                v-if="formData.selectedUsers.length > 10"
                size="small"
                type="text"
                @click="showAllUserDialog = true"
                style="margin-left: 8px;"
              >
                查看全部（{{ formData.selectedUsers.length }}人）
              </el-button>

              <!-- 查看全部用户的弹窗 -->
              <el-dialog
                v-model="showAllUserDialog"
                title="已选用户列表（共{{ formData.selectedUsers.length }}人）"
                width="600px"
              >
                <!-- 滚动容器：处理700条数据的滚动，避免卡顿 -->
                <el-scrollbar height="400px">
                  <div
                    class="user-item"
                    v-for="user in formData.selectedUsers"
                    :key="user.id"
                  >
                    {{ user.id }} - {{ user.name }}
                  </div>
                </el-scrollbar>
              </el-dialog>
            </form>

            <form class="form-group">
              <label>备注：</label>
              <textarea class="form-textarea" v-model="formData.remark" placeholder="请输入备注（选填）"></textarea>
            </form>
            <form class="form-group">
              <label>状态：</label>
              <select class="form-select" v-model="formData.status">
                <option value="ACTIVE">启用</option>
                <option value="INACTIVE">禁用</option>
              </select>
            </form>
          </div>
          <div class="modal-footer">
            <button class="btn default-btn" @click="modalVisible = false">取消</button>
            <button class="btn primary-btn" @click="handleSave">确认保存</button>
          </div>
        </div>
      </div>
    </teleport>

    <!-- 选择用户弹窗组件 -->
    <department-user-dialog
      v-model:visible="dialogdepUserVisible"
      :department-data="departmentData"
      :user-data="userData"
      :selected-user-ids="selectedUserIds"
      @confirm="handleConfirm"
    />
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed } from 'vue'
import type { VxeGridInstance, VxeGridProps } from 'vxe-table'
import { ElMessage, ElMessageBox } from 'element-plus'

// 导入接口（新增editTeam和getTeamDetail接口，需根据实际后端接口调整）
import { 
  getTeamLoadAll, 
  addTeam, 
  getAllOrgs,
  editTeam, // 新增：编辑团队接口
  getTeamDetail // 新增：获取团队详情接口
} from '/@/api/backend/user/group'

import { listToTreeSelect } from '/@/utils/common'
import DepartmentUserDialog from '/@/components/DepartmentUserDialog/index.vue'
import { getOrgsByPermissionDenied } from '/@/api/backend/routine/config'

// ========== 1. TS类型定义扩展 ==========
type TeamStatus = 'ACTIVE' | 'INACTIVE'

// 部门树形节点类型
interface DeptTreeNode {
  id: string
  label: string
  children?: DeptTreeNode[]
  expanded?: boolean
}

// 团队数据模型（补充用户列表、部门列表字段）
interface TeamVO {
  id: string
  team_name: string
  remark: string
  relation_dept_count: number // 关联部门数
  relation_user_count: number
  status: TeamStatus
  deptId?: string // 所属部门ID（单部门）
  deptName?: string // 所属部门名称
  orgIdList?: Array<string> // 所属部门ID列表（多部门）
  userList?: Array<{ id: number; name: string }> // 团队关联用户列表
}

// 搜索表单类型
interface SearchForm {
  team_name: string
  status: TeamStatus | ''
}

// 新增/编辑表单类型（完善字段定义）
interface FormData {
  id?: string
  team_name: string
  selectedUsers: Array<{ id: number; name: string }> // 存储选中的用户数组
  userDisplayText: string // 用户列表显示文本（精简版）
  orgIdList: Array<string> // 选中的部门ID列表
  remark: string
  status: TeamStatus
  deptId: string // 选中的部门ID（单部门）
  deptName?: string // 选中的部门名称
}

// ========== 2. 响应式数据定义 ==========
// 表格实例
const gridRef = ref<VxeGridInstance | null>(null)
// 原始团队列表数据
const originalData = ref<TeamVO[]>([])
// 搜索表单
const searchForm = reactive<SearchForm>({
  team_name: '',
  status: ''
})

// 选择用户相关响应式数据
const dialogdepUserVisible = ref(false)
const departmentData = ref([])
const selectedUserIds = ref([])
const userData = ref([])

// 部门树相关数据
const orgs = ref([]) // 原始组织数据
const orgsTree = ref([]) // 树形组织数据
const orgsMap = ref({})
const treeSelectProps = {
  value: 'value',
  label: 'label',
  children: 'children',
  disabled: 'disabled',
}

// 弹窗控制
const modalVisible = ref<boolean>(false)
const isEdit = ref<boolean>(false)
// 控制查看全部用户的弹窗显示
const showAllUserDialog = ref(false)

// 表单数据（初始化默认值）
const formData = reactive<FormData>({
  team_name: '',
  selectedUsers: [], // 初始化空用户列表
  userDisplayText: '', // 初始化空显示文本
  orgIdList: [], // 初始化空部门列表
  remark: '',
  status: 'ACTIVE',
  deptId: ''
})

// ========== 3. 计算属性 ==========
// 核心计算属性：
// 1. 生成完整用户名文本（用于tooltip悬浮提示）
// 2. 自动更新userDisplayText的精简显示
const fullUserText = computed(() => {
  const { selectedUsers } = formData;
  const total = selectedUsers.length;

  // 生成完整文本（用于tooltip）
  const fullText = selectedUsers.map(item => item.name).join('，');

  // 生成精简文本（显示在输入框）
  if (total === 0) {
    formData.userDisplayText = '';
  } else if (total <= 10) {
    formData.userDisplayText = fullText; // 10人及以内，显示全部名字
  } else {
    // 超过10人，显示前10个+总人数
    const shortNames = selectedUsers.slice(0, 10).map(item => item.name).join('，');
    formData.userDisplayText = `${shortNames} 等${total}人`;
  }

  return fullText;
});

// ========== 4. 表格配置 ==========
const gridOptions = reactive<VxeGridProps<TeamVO>>({
  border: true,
  stripe: true,
  size: 'medium',
  showOverflow: true,
  scrollX: { gt: 600 },
  loading: false,
  columns: [
    { type: 'seq', width: 60, title: '序号' },
    { field: 'team_name', title: '团队名称', minWidth: 180 },
    // { field: 'deptName', title: '所属部门', minWidth: 200 },
    { field: 'remark', title: '备注', minWidth: 220 },
    // { field: 'relation_dept_count', title: '关联部门数', width: 120, align: 'center' },
    { field: 'relation_user_count', title: '关联用户数', width: 120, align: 'center' },
    { field: 'status', title: '状态', width: 100, align: 'center', slots: { default: 'default_status' } },
    { field: 'operation', title: '操作', width: 180, align: 'center', slots: { default: 'default_operation' } }
  ],
  data: []
})

// ========== 5. 核心业务逻辑 ==========
/**
 * 初始化团队列表数据
 */
const initData = async () => {
  try {
    gridOptions.loading = true
    // 调用接口获取团队列表
    const res = await getTeamLoadAll({orgId:localStorage.getItem("loginOrgId").toString()})
    console.log('团队列表数据：', res.data)
    originalData.value = res.data || []
    gridOptions.data = [...originalData.value]
  } catch (error) {
    ElMessage.error('获取团队列表失败，请重试')
    console.error('获取团队列表失败：', error)
  } finally {
    gridOptions.loading = false
  }
}

/**
 * 打开选择用户弹窗
 */
const showdepUserDialog = async () => {
  try {
    // 获取部门数据（用于用户选择弹窗的部门筛选）
    const t = await getOrgsByPermissionDenied()
    departmentData.value = listToTreeSelect(t.result)
    // 回显已选中的用户ID（编辑时生效）
    console.log( formData.selectedUsers ,"OK ?")
    selectedUserIds.value =formData.selectedUsers    //formData.selectedUsers.map(user => user.id)

     console.log( selectedUserIds.value ,"AAAOK ?")
    dialogdepUserVisible.value = true
  } catch (error) {
    ElMessage.error('获取部门数据失败，无法选择用户')
    console.error('获取部门数据失败：', error)
  }
}

/**
 * 选择用户确认回调
 * @param selectedUsers 选中的用户列表
 */
const handleConfirm = async (selectedUsers: Array<{ id: number; name: string }>) => {
  try {
    // 赋值选中的用户列表
    formData.selectedUsers = selectedUsers
    ElMessage.success('用户选择成功')
    dialogdepUserVisible.value = false
  } catch (error) {
    ElMessage.error('用户选择失败，请重试')
    console.error('用户选择失败：', error)
  }
}

/**
 * 筛选团队数据（根据搜索条件）
 */
const filterData = () => {
  let filtered = [...originalData.value]
  // 团队名称模糊筛选
  if (searchForm.team_name.trim()) {
    filtered = filtered.filter(item =>
      item.team_name.toLowerCase().includes(searchForm.team_name.toLowerCase())
    )
  }
  // 状态筛选
  if (searchForm.status) {
    filtered = filtered.filter(item => item.status === searchForm.status)
  }
  gridOptions.data = filtered
}

/**
 * 处理查询按钮点击
 */
const handleSearch = async () => {
  await initData()
  filterData()
  ElMessage.success('查询完成')
}

/**
 * 处理重置按钮点击
 */
const handleReset = () => {
  // 清空搜索表单
  searchForm.team_name = ''
  searchForm.status = ''
  // 重新筛选数据
  filterData()
}

/**
 * 处理新增团队按钮点击
 */
const handleAdd = () => {
  // 重置表单数据
  formData.id = undefined
  formData.team_name = ''
  formData.remark = ''
  formData.status = 'ACTIVE'
  formData.deptId = ''
  formData.deptName = ''
  formData.orgIdList = []
  formData.selectedUsers = []
  formData.userDisplayText = ''
  // 标记为新增模式
  isEdit.value = false
  // 打开弹窗
  modalVisible.value = true
}

/**
 * 处理编辑团队按钮点击
 * @param row 要编辑的团队行数据
 */
const handleEdit = async (row: TeamVO) => {
  try {
    // 打开弹窗前先加载团队详情
    gridOptions.loading = true
    // 调用详情接口获取完整数据（包括用户列表、部门列表）
    const detailRes = await getTeamDetail({ id: row.id })

    console.log(detailRes ,"目标回显")
    const detailData = detailRes.data[0] || {}

    // 回显基础字段
    formData.id = row.id
    formData.team_name = detailData.team_name || ''
    formData.remark = detailData.remark || ''
    formData.status = detailData.status || 'ACTIVE'
    formData.deptId = detailData.deptId || ''
    formData.deptName = detailData.deptName || ''

    // 关键：回显部门列表（多部门选择）
    formData.orgIdList = detailData.orgIdList || []

    // 关键：回显用户列表
    formData.selectedUsers = detailData.listUser || []  // userList
    // 触发计算属性更新用户显示文本（无需手动赋值，computed会自动触发）

    // 标记为编辑模式
    isEdit.value = true
    // 打开弹窗
    modalVisible.value = true
  } catch (error) {
    ElMessage.error('加载团队详情失败，无法编辑')
    console.error('加载团队详情失败：', error)
  } finally {
    gridOptions.loading = false
  }
}

/**
 * 处理部门选择变化（可选：扩展部门名称回显逻辑）
 * @param node 选中的部门节点
 */
const handleDeptChange = (node: any) => {
  // 可扩展：根据选中节点拼接部门全路径名称
  // formData.deptName = getDeptFullPath(node, orgsTree.value)
}

/**
 * 处理删除团队按钮点击
 * @param row 要删除的团队行数据
 */
const handleDelete = async (row: TeamVO) => {
  try {
    // 二次确认删除
    await ElMessageBox.confirm(
      `确认删除【${row.team_name}】团队吗？该操作不可恢复`,
      '删除确认',
      { confirmButtonText: '确认', cancelButtonText: '取消', type: 'warning' }
    )
    gridOptions.loading = true

    // 此处可替换为真实删除接口调用
    // const deleteRes = await deleteTeam({ id: row.id })
    // if (deleteRes.code !== 200) throw new Error('删除失败')

    // 前端数据更新
    originalData.value = originalData.value.filter(item => item.id !== row.id)
    filterData()
    ElMessage.success(`已删除【${row.team_name}】团队`)
  } catch (error) {
    if (error !== 'cancel') { // 排除取消删除的情况
      ElMessage.error('删除失败，请重试')
      console.error('删除团队失败：', error)
    } else {
      ElMessage.info('已取消删除')
    }
  } finally {
    gridOptions.loading = false
  }
}

/**
 * 处理保存按钮点击（新增/编辑统一处理）
 */
const handleSave = async () => {
  // 表单基础校验
  if (!formData.team_name.trim()) {
    ElMessage.warning('团队名称不能为空')
    return
  }

  try {
    gridOptions.loading = true
    // 构造提交参数
    const submitParams = {
      id: formData.id, // 编辑时传ID，新增时不传
      team_name: formData.team_name,
      remark: formData.remark,
      orgId :localStorage.getItem("loginOrgId").toString(),
      userList: formData.selectedUsers, // 选中的用户列表
      orgIdList: formData.orgIdList, // 选中的部门列表
      status: formData.status
    }

    let res
    if (isEdit.value) {
      // 编辑模式：调用编辑接口
      res = await editTeam(submitParams)
    } else {
      // 新增模式：调用新增接口
      res = await addTeam(submitParams)
    }

    // 接口响应校验
    if (res.code !== 200) {
      throw new Error(res.msg || '保存失败')
    }

    // 提示信息
    ElMessage.success(isEdit.value ? `已更新【${formData.team_name}】团队` : `已新增【${formData.team_name}】团队`)
    // 关闭弹窗
    modalVisible.value = false
    // 重新加载团队列表
    await initData()
  } catch (error) {
    ElMessage.error((error as Error).message || '保存失败，请重试')
    console.error('保存团队失败：', error)
  } finally {
    gridOptions.loading = false
  }
}

/**
 * 获取部门树形数据
 */
const getOrgsTree = async () => {
  try {
    const response = await getAllOrgs({})
    orgs.value = response.result.map(item => ({
      id: item.id,
      value: item.id,
      label: item.name,
      parentId: item.parentId || null,
    }))
    // 构建部门映射表（用于后续节点查找）
    const map = {}
    orgs.value.forEach(item => {
      map[item.id] = item
    })
    orgsMap.value = map
    // 转换为树形结构
    const orgstmp = JSON.parse(JSON.stringify(orgs.value))
    orgsTree.value = listToTreeSelect(orgstmp)
  } catch (error) {
    ElMessage.error('获取部门树失败')
    console.error('获取部门树失败：', error)
  }
}

// ========== 6. 页面初始化 ==========
onMounted(() => {
  // 初始化团队列表
  initData()
  // 初始化部门树
  getOrgsTree()
})
</script>

<style scoped>
/* 原有样式保持不变 */
.team-maintain-container {
  width: 100%;
  padding: 24px;
  box-sizing: border-box;
  background-color: #f8f9fa;
  min-height: 100vh;
}

.search-panel {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px 20px;
  background-color: #ffffff;
  border-radius: 8px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
  margin-bottom: 16px;
  flex-wrap: wrap;
}

.search-group {
  display: flex;
  align-items: center;
  gap: 8px;
}

.search-label {
  font-size: 14px;
  color: #202124;
  font-weight: 500;
}

.search-input, .search-select {
  padding: 8px 12px;
  border: 1px solid #dadce0;
  border-radius: 4px;
  font-size: 14px;
  color: #202124;
  outline: none;
  width: 200px;
  box-sizing: border-box;
  transition: border-color 0.2s ease;
}

.search-input:focus, .search-select:focus {
  border-color: #1a73e8;
  box-shadow: 0 0 0 2px rgba(26, 115, 232, 0.1);
}

.btn {
  padding: 8px 16px;
  border-radius: 4px;
  border: none;
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: background-color 0.2s ease;
}

.primary-btn {
  background-color: #1a73e8;
  color: #ffffff;
}

.primary-btn:hover {
  background-color: #1765cc;
}

.default-btn {
  background-color: #ffffff;
  color: #202124;
  border: 1px solid #dadce0;
}

.default-btn:hover {
  background-color: #f8f9fa;
}

.success-btn {
  background-color: #34a853;
  color: #ffffff;
}

.success-btn:hover {
  background-color: #2d8f46;
}

.search-actions {
  margin-left: auto;
  display: flex;
  gap: 8px;
}

:deep(.status-tag) {
  padding: 2px 8px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: 500;
}

:deep(.status-tag.active) {
  background-color: #e6f4ea;
  color: #137333;
}

:deep(.status-tag.inactive) {
  background-color: #fef7fb;
  color: #93268f;
}

:deep(.op-btn) {
  padding: 4px 8px;
  border-radius: 4px;
  border: none;
  font-size: 12px;
  cursor: pointer;
  margin: 0 2px;
  transition: background-color 0.2s ease;
}

:deep(.edit-btn) {
  background-color: #e8f0fe;
  color: #1a73e8;
}

:deep(.edit-btn:hover) {
  background-color: #d2e3fc;
}

:deep(.delete-btn) {
  background-color: #fce8e6;
  color: #d93025;
}

:deep(.delete-btn:hover) {
  background-color: #fbd7d4;
}

.modal-mask {
  position: fixed;
  top: 0;
  left: 0;
  width: 100vw;
  height: 100vh;
  background-color: rgba(0, 0, 0, 0.4);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal-container {
  width: 1000px;
  background-color: #ffffff;
  border-radius: 8px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  overflow: hidden;
}

.modal-header {
  padding: 16px 20px;
  border-bottom: 1px solid #dadce0;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.modal-header h3 {
  margin: 0;
  font-size: 16px;
  color: #202124;
  font-weight: 500;
}

.close-btn {
  background: none;
  border: none;
  font-size: 20px;
  color: #5f6368;
  cursor: pointer;
  padding: 0;
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
}

.close-btn:hover {
  background-color: #f1f3f4;
}

.modal-body {
  padding: 20px;
}

.form-group {
  margin-bottom: 16px;
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.form-group label {
  font-size: 14px;
  color: #202124;
  font-weight: 500;
}

.form-input, .form-select, .form-textarea {
  padding: 8px 12px;
  border: 1px solid #dadce0;
  border-radius: 4px;
  font-size: 14px;
  color: #202124;
  outline: none;
  box-sizing: border-box;
  transition: border-color 0.2s ease;
}

.form-input:focus, .form-select:focus, .form-textarea:focus {
  border-color: #1a73e8;
  box-shadow: 0 0 0 2px rgba(26, 115, 232, 0.1);
}

.form-textarea {
  min-height: 80px;
  resize: vertical;
}

.modal-footer {
  padding: 16px 20px;
  border-top: 1px solid #dadce0;
  display: flex;
  justify-content: flex-end;
  gap: 8px;
}

/* 响应式适配 */
@media (max-width: 768px) {
  .search-panel {
    flex-direction: column;
    align-items: flex-start;
  }
  .search-actions {
    margin-left: 0;
    width: 100%;
    justify-content: flex-end;
  }
  .modal-container {
    width: 90%;
  }
}
</style>