<template>
    <div class="forms-contanier default-main">
		<div class="card-header">
		    <div class="header-actions">
				<el-button type="primary"  @click="allUser" :icon="Plus">添加流程</el-button>
				<el-input
				    style="width: 240px;margin-left: 10px;"
				    v-model="searchText"
				    placeholder="搜索表单名称"
				    clearable
				    size="small"
				    @clear="handleSearchClear"
				    @keyup.enter="handleSearch"
				>
				    <template #append>
				        <el-button :icon="Search" @click="handleSearch" />
				    </template>
				</el-input>
		    </div>
		</div>
		<el-table
		    :data="tableData"
		    style="width: 100%"
		    row-key="id"
		    :header-cell-style="{ backgroundColor: '#dddde2', color: '#303133' }"
		    stripe
		    border
		>
		    <el-table-column prop="schemeName" label="流程名称" />
			<el-table-column prop="id" label="流程ID" width="320" />
			<el-table-column prop="createDate" label="创建时间" />
			<el-table-column prop="createUserName" label="创建人" />
			<el-table-column prop="description" label="描述" show-overflow-tooltip />
			<el-table-column prop="disabled" label="状态">
				<template #default = "scope">
					<el-tag :status="scope.row.disabled">
					{{ scope.row.disabled == 0 ? '正常':'停用' }}</el-tag>
				</template>
			</el-table-column>
		    <el-table-column label="操作" fixed="right" width="120">
		        <template #default="{ row }">
		            <el-button size="small" type="primary" plain @click="handleEdit(row)" :icon="Edit"> 编辑 </el-button>
		        </template>
		    </el-table-column>
		</el-table>
		<div class="pagination-container">
		    <el-pagination
		        v-model:current-page="currentPage"
		        v-model:page-size="pageSize"
		        :page-sizes="[10, 20, 30, 50]"
		        layout="total, sizes, prev, pager, next, jumper"
		        :total="totalCount"
		        @size-change="handleSizeChange"
		        @current-change="handleCurrentChange"
		    />
		</div>
	</div>
</template>
<script setup>
import { ref } from 'vue'

import { Search, Edit, Plus } from '@element-plus/icons-vue'
	
import { getProcessList } from '/@/api/backend/routine/process'

const tableData = ref([])
const currentPage = ref(1)
const searchText = ref('')
const totalCount = ref(1)
const pageSize = ref(10)

const init = async  () => {
	const params = {
		page: currentPage.value,
		limit: pageSize.value,
		key: searchText.value
	}
	const t = await getProcessList(params)
	tableData.value = t.data
	totalCount.value = t.count
}

const handleEdit = row => {
	
}


// 分页大小改变
const handleSizeChange = (val) => {
    pageSize.value = val
    init()
}

// 当前页改变
const handleCurrentChange = (val) => {
    currentPage.value = val
    init()
}

// 搜索处理
const handleSearch = () => {
    currentPage.value = 1
    init()
}

// 清除搜索
const handleSearchClear = () => {
    searchText.value = ''
    currentPage.value = 1
}

init()
	
</script>
<style scoped lang="scss">
	.forms-contanier {
		padding: 10px;
		background-color: #fff;
		border-radius: 4px;
		.header-actions {
			margin-bottom: 8px;
		}
		.pagination-container {
		    margin-top: 20px;
		    display: flex;
		    justify-content: flex-end;
		}
	}
</style>
