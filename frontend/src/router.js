import { createRouter, createWebHistory } from 'vue-router'
import OrderList from './pages/OrderList.vue'
import OrderNew from './pages/OrderNew.vue'
import Login from './pages/Login.vue'

const routes = [
  { path: '/', name: 'orders', component: OrderList },
  { path: '/orders/new', name: 'order-new', component: OrderNew },
  { path: '/login', name: 'login', component: Login },
  { path: '/:pathMatch(.*)*', redirect: '/' }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
