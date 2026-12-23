// src/stores/form.ts
import { defineStore } from 'pinia'
import { deepClone } from '@/utils'

// 定义 formDetails 的数据类型
export interface FormDetails {
  [key: string]: any
}

// 定义 store 的 state 类型
export interface FormState {
  formDetails: FormDetails
  addFormDetail: string
  isRender: boolean
}

export const useFormStore = defineStore('form', {
  // state 必须返回一个函数，保证每个组件实例都有独立的状态
  state: (): FormState => ({
    formDetails: {},
    addFormDetail: '',
    isRender: false,
  }),

  // 相当于 Vuex 的 getters，支持缓存
  getters: {
    getFormDetails: (state): FormDetails => state.formDetails,
    getAddFormDetail: (state): string => state.addFormDetail,
    getIsRender: (state): boolean => state.isRender,
  },

  // actions 代替了 Vuex 的 mutations + actions
  // 既可以修改 state，也可以写异步逻辑
  actions: {
    /**
     * 保存表单详情（合并更新）
     * @param data 要保存的表单数据
     */
    saveFormDetails(data: FormDetails) {
      this.formDetails = { ...this.formDetails, ...deepClone(data) }
    },

    /**
     * 保存新增表单详情
     * @param data 新表单数据
     */
    saveAddFormDetails(data: string) {
      this.addFormDetail = data
    },

    /**
     * 更新是否渲染标记
     * @param val 布尔值
     */
    updateIsRender(val: boolean) {
      this.isRender = val
    },
  },
})
