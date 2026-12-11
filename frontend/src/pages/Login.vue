<script setup>
import { ref } from 'vue'
import { useRoute,useRouter } from 'vue-router'
import { signIn } from '../api/auth.js'
import { setCurrentUser } from '../authStore.js'
const email=ref(''),password=ref(''),error=ref(''),loading=ref(false)
const router=useRouter(),route=useRoute()
async function submit(){
 if(loading.value)return
 loading.value=true;error.value=''
 try{const user=await signIn(email.value.trim(),password.value);setCurrentUser(user);router.replace(typeof route.query.redirect==='string'?route.query.redirect:'/')}
 catch(e){error.value=e.message||'Ошибка входа'}
 finally{loading.value=false}
}
</script>
<template>
 <section class="login-page">
  <h2>Вход в систему</h2><p>Введите корпоративный email и пароль сотрудника.</p>
  <form class="card-form" @submit.prevent="submit">
   <div v-if="error" class="error" role="alert">{{error}}</div>
   <label for="email">Корпоративный email</label>
   <input id="email" v-model="email" type="email" autocomplete="username" required :disabled="loading" placeholder="name@incomsystem.local">
   <label for="password">Пароль</label>
   <input id="password" v-model="password" type="password" autocomplete="current-password" required :disabled="loading">
   <button type="submit" :disabled="loading">{{loading?'Входим…':'Войти'}}</button>
  </form>
 </section>
</template>
<style scoped>
.login-page{max-width:520px}.card-form{display:grid;gap:12px;padding:22px;border:1px solid #d1d5db;border-radius:10px;background:#f9fafb}.card-form label{font-weight:600}.card-form input{padding:11px;border:1px solid #9ca3af;border-radius:6px;font:inherit}.card-form button{padding:11px 16px;border:0;border-radius:6px;background:#2563eb;color:white;font-weight:600;cursor:pointer}.card-form button:disabled{opacity:.6;cursor:wait}.error{padding:10px;background:#fef2f2;color:#991b1b;border-radius:6px}
</style>
