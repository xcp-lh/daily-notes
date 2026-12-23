// // src/stores/formStore.ts
// import { defineStore } from 'pinia'

// export const useFormStore = defineStore('form', {
//   state: () => ({
//     formSchema: {} as Record<string, any>,  // 存放 JSON 表单结构
//     apiData: {} as Record<string, any>,     // 缓存接口返回的数据
//   }),
//   actions: {
//     setFormSchema(schema: Record<string, any>) {
//       this.formSchema = schema
//     },
//     setApiData(data: Record<string, any>) {
//       this.apiData = data
//     },
//     clear() {
//       this.formSchema = {}
//       this.apiData = {}
//     },
//   },
//   persist: true, // 如需缓存到本地需安装 pinia-plugin-persistedstate
// })
// src/stores/formStore.ts
import { defineStore } from 'pinia'

export const useFormStore = defineStore('form', {
  state: () => ({
    formSchemas: {} as Record<string, Record<string, any>>, // 存多个表单结构
    apiDataMap: {} as Record<string, Record<string, any>>,  // 存多个表单的接口数据
  }),
  actions: {
    /**
     * 设置某个表单的 schema
     * @param formName 表单名称，比如 "A"、"B"、"C"
     * @param schema 表单结构
     */
    setFormSchema(formName: string, schema: Record<string, any>) {
      this.formSchemas[formName] = schema
    },

    /**
     * 设置某个表单的接口数据
     * @param formName 表单名称
     * @param data 接口返回数据
     */
    setApiData(formName: string, data: Record<string, any>) {
      this.apiDataMap[formName] = data
    },

    /**
     * 获取某个表单的 schema
     */
    getFormSchema(formName: string) {
      return this.formSchemas[formName] || {}
    },

    /**
     * 获取某个表单的接口数据
     */
    getApiData(formName: string) {
      return this.apiDataMap[formName] || {}
    },

    /**
     * 清空所有表单数据
     */
    clearAll() {
      this.formSchemas = {}
      this.apiDataMap = {}
    },

    /**
     * 清空指定表单数据
     */
    clearForm(formName: string) {
      delete this.formSchemas[formName]
      delete this.apiDataMap[formName]
    },
  },
  persist: true,
})

/********使用示例**** */
// import { useFormStore } from '@/stores/formStore'

// const store = useFormStore()

// // 存 A 表单
// store.setFormSchema('A', { field1: 'value1', field2: 'value2' })
// store.setApiData('A', { apiField1: 123 })

// // 存 B 表单
// store.setFormSchema('B', { fieldX: 'valueX' })
// store.setApiData('B', { apiFieldX: 456 })

// // 获取 A 表单
// const aSchema = store.getFormSchema('A')
// const aApiData = store.getApiData('A')

// // 清空 B 表单
// store.clearForm('B')

// // 清空所有表单
// store.clearAll()