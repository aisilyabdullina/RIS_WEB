<script setup>
import { useRouter } from 'vue-router'
import { currentUser,loggedIn,clearCurrentUser } from '../authStore.js'
const router=useRouter()
function logout(){clearCurrentUser();router.replace('/login')}
</script>
<template>
 <header class="app-header">
  <div class="brand"><h1>КонтрОрдер · АО «НИЦ «Инкомсистем»</h1><p class="subtitle">Система учёта заказов контроллеров</p></div>
  <nav class="screen-nav" aria-label="Основная навигация">
   <router-link v-if="loggedIn" to="/" class="nav-link">Список</router-link>
   <router-link v-if="loggedIn && currentUser?.role==='Manager'" to="/orders/new" class="nav-link">Создать</router-link>
   <span v-if="loggedIn" class="user-label">{{currentUser.fullName}} · {{currentUser.role}}</span>
   <button v-if="loggedIn" type="button" class="nav-link" @click="logout">Выйти</button>
   <router-link v-else to="/login" class="nav-link">Вход</router-link>
  </nav>
 </header>
</template>
<style scoped>
.app-header{display:flex;flex-wrap:wrap;justify-content:space-between;align-items:center;gap:16px;padding-bottom:20px;margin-bottom:24px;border-bottom:2px solid #e5e7eb}.brand h1{margin:0;font-size:1.4rem;color:#111827}.subtitle{margin:4px 0 0;font-size:.9rem;color:#4b5563}.screen-nav{display:flex;align-items:center;flex-wrap:wrap;gap:8px}.nav-link{padding:8px 14px;font-size:.95rem;font-weight:500;color:#374151;background:#f3f4f6;border:1px solid #d1d5db;border-radius:6px;text-decoration:none;cursor:pointer}.nav-link.router-link-exact-active{color:white;background:#2563eb;border-color:#2563eb}.user-label{font-size:.85rem;color:#4b5563}
</style>
