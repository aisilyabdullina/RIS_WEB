<script setup>
import { ref,onMounted } from 'vue'
import { modelName } from '../modelCatalog.js'
import { statusLabel } from '../statuses.js'
import { currentUser } from '../authStore.js'
import { getEngineers,assignOrder,changeOrderStatus } from '../api/orders.js'
const props=defineProps({items:{type:Array,required:true}})
const emit=defineEmits(['changed'])
const engineers=ref([]),selected=ref({}),busy=ref({}),error=ref('')
const transitions={New:['InProgress','Cancelled'],InProgress:['Closed','Cancelled'],Closed:[],Cancelled:[]}
onMounted(async()=>{
 if(currentUser.value?.role==='Chief'){
  try{engineers.value=await getEngineers()}catch(e){error.value=e.message}
 }
})
async function assign(item){
 error.value='';busy.value[item.id]=true
 try{await assignOrder(item.id,Number(selected.value[item.id]));emit('changed')}
 catch(e){error.value=e.message}
 finally{busy.value[item.id]=false}
}
async function setStatus(item,status){
 error.value='';busy.value[item.id]=true
 try{await changeOrderStatus(item.id,status);emit('changed')}
 catch(e){error.value=e.message}
 finally{busy.value[item.id]=false}
}
</script>
<template>
 <div>
  <p v-if="error" class="table-error" role="alert">{{error}}</p>
  <div class="table-scroll">
   <table class="orders-table">
    <thead><tr><th>ID</th><th>Номер</th><th>Наименование</th><th>Модель</th><th>Описание</th><th>Статус</th><th>Исполнитель</th><th>Действия</th></tr></thead>
    <tbody>
     <tr v-for="item in items" :key="item.id">
      <td>{{item.id}}</td><td class="mono">{{item.number}}</td><td>{{item.title}}</td><td>{{modelName(item.modelId)}}</td><td>{{item.description}}</td>
      <td><span class="status-badge" :data-status="item.status">{{statusLabel(item.status)}}</span></td>
      <td>{{item.assigneeUserId ?? 'Не назначен'}}</td>
      <td class="actions">
       <template v-if="currentUser?.role==='Chief' && !['Closed','Cancelled'].includes(item.status)">
        <select v-model="selected[item.id]" aria-label="Исполнитель">
         <option value="">Выберите инженера</option>
         <option v-for="engineer in engineers" :key="engineer.id" :value="engineer.id">{{engineer.fullName}}</option>
        </select>
        <button :disabled="!selected[item.id] || busy[item.id]" @click="assign(item)">Назначить</button>
       </template>
       <template v-if="currentUser?.role==='Engineer' && currentUser.id===item.assigneeUserId && transitions[item.status]?.length">
        <button v-for="status in transitions[item.status]" :key="status" :disabled="busy[item.id]" @click="setStatus(item,status)">{{statusLabel(status)}}</button>
       </template>
       <span v-if="currentUser?.role==='Manager' || (currentUser?.role==='Engineer' && currentUser.id!==item.assigneeUserId)" class="muted">—</span>
      </td>
     </tr>
    </tbody>
   </table>
  </div>
 </div>
</template>
<style scoped>
.table-scroll{overflow-x:auto}.orders-table{width:100%;border-collapse:collapse;background:white;border:1px solid #d1d5db}.orders-table th,.orders-table td{padding:10px 12px;text-align:left;vertical-align:top;border-bottom:1px solid #e5e7eb}.orders-table th{background:#f9fafb;color:#374151;font-weight:600}.mono{font-family:ui-monospace,monospace;font-weight:600}.status-badge{display:inline-block;padding:4px 9px;border-radius:4px;background:#e5e7eb;font-size:.82rem;font-weight:600}.status-badge[data-status='New']{background:#dbeafe;color:#1e40af}.status-badge[data-status='InProgress']{background:#fef3c7;color:#92400e}.status-badge[data-status='Closed']{background:#d1fae5;color:#065f46}.status-badge[data-status='Cancelled']{background:#fee2e2;color:#991b1b}.actions{min-width:170px}.actions select{max-width:180px;padding:6px;margin-bottom:5px}.actions button{display:block;margin:4px 0;padding:6px 9px;border:1px solid #9ca3af;border-radius:5px;background:#f3f4f6;cursor:pointer}.actions button:disabled{opacity:.5}.table-error{padding:10px;background:#fef2f2;color:#991b1b}.muted{color:#9ca3af}
</style>