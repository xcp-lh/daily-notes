<!-- <template>
    <el-input @click="selectDialog = true" readonly v-model="temp[propName]" :placeholder="placeholder"></el-input>
    <el-dialog :destroy-on-close="true" custom-class="custom-dialog" width="800px" title="选择用户" v-model="selectDialog">
        <selectUsersCom
            v-if="selectDialog"
            :ignore-auth="ignoreAuth"
            v-model:show="selectDialog"
            :loginKey="'loginUser'"
            :orgId="defaultorgid"
            v-model:users="selectUsers"
            v-model:userNames="temp[propName]"
        ></selectUsersCom>
    </el-dialog>
</template>

<script>
import selectUsersCom from '@/components/SelectUsersCom/index.vue'
import * as usersApi from '@/api/users'
import { mapGetters } from 'vuex'
export default {
    name: 'select-users-dialog',
    components: {
        selectUsersCom,
    },
    // props: ['users', 'userNames', 'placeholder', 'ignoreAuth', 'temp'],
    props: {
        users: {
            type: [Object, Array],
            default: () => {
                return {}
            },
        },
        userNames: {
            type: String,
            default: '',
        },
        placeholder: {
            type: String,
            default: '请选择用户',
        },
        ignoreAuth: {
            type: Boolean,
        },
        temp: {
            type: Object,
            default: () => {
                return {}
            },
        },
        propName: {
            type: String,
            default: 'chairmanName',
        },
    },
    data() {
        return {
            names: '', //文本框中显示的用户名
            selectDialog: false,
            flag: false,
        }
    },
    mounted() {
        console.log("这个文件有用到吗？吗， /src/components/selectUser/index.vue")
        this.loadUserNames()
    },
    computed: {
        ...mapGetters(['defaultorgid']),
        selectUsers: {
            get() {
                return Array.isArray(this.users) ? this.users : [this.users]
            },
            set(val) {
                this.$emit('users-change', 'users', val)
            },
        },
    },
    methods: {
        loadUserNames() {
            if ((this.userNames == undefined || this.userNames == '') && this.users) {
                // 获取用户
                let queryFn = this.ignoreAuth ? usersApi.loadAll : usersApi.getList
                queryFn({
                    page: 1,
                    limit: 99999,
                }).then((response) => {
                    this.temp[this.propName] = [...response.data]
                        .filter((x) => this.selectUsers.indexOf(x.id) > -1)
                        .map((item) => item.name)
                        .join(',')
                })
            }
        },
    },
    watch: {
        users() {
            this.loadUserNames()
        },
    },
    emits: ['users-change'],
}
</script> -->

<!--todo:样式需要整体调整，我写的太low-->
<style lang="scss">
.el-transfer {
    margin-top: 10px;
}
</style>
