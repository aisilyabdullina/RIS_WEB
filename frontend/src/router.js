import { createRouter,createWebHistory } from 'vue-router'
import OrderList from './pages/OrderList.vue'
import OrderNew from './pages/OrderNew.vue'
import Login from './pages/Login.vue'
import { isAuthenticated } from './api/auth.js'
const routes=[
 {path:'/',name:'orders',component:OrderList,meta:{requiresAuth:true}},
 {path:'/orders/new',name:'order-new',component:OrderNew,meta:{requiresAuth:true,roles:['Manager']}},
 {path:'/login',name:'login',component:Login},
 {path:'/:pathMatch(.*)*',redirect:'/'}
]
const router=createRouter({history:createWebHistory(),routes})
router.beforeEach(to=>{
 if(to.meta.requiresAuth && !isAuthenticated()) return {name:'login',query:{redirect:to.fullPath}}
 if(to.meta.roles?.length){
  let user=null; try{user=JSON.parse(localStorage.getItem('kontrorder_user')||'null')}catch{}
  if(!user || !to.meta.roles.includes(user.role)) return {name:'orders'}
 }
 if(to.name==='login' && isAuthenticated()) return {name:'orders'}
})
export default router
