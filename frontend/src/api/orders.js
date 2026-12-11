import { mockGetOrders,mockCreateOrder } from './mockOrders.js'
import { getToken } from './auth.js'
export const USE_MOCK=import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl=(import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/$/,'')
function createHttpError(status,payload){
 const message=payload?.detail || payload?.title || (status===400?'Проверьте заполнение полей':status===401?'Сессия завершена. Войдите снова':status===403?'Недостаточно прав для выполнения операции':status===404?'Заказ не найден':status===409?'Операция конфликтует с текущим состоянием заказа':status>=500?'Сервер не смог обработать запрос':`Ошибка запроса (${status})`)
 const error=new Error(message); error.status=status; return error
}
async function request(path,options={}){
 let response
 try { response=await fetch(`${baseUrl}${path}`,{...options,headers:{...(options.body?{'Content-Type':'application/json'}:{}),...(getToken()?{Authorization:`Bearer ${getToken()}`}:{}),...options.headers}}) }
 catch { const error=new Error('Нет связи с сервером. Проверьте, запущен ли backend.'); error.isNetworkError=true; throw error }
 const payload=await response.json().catch(()=>null)
 if(!response.ok) throw createHttpError(response.status,payload)
 return payload
}
export async function getOrders(){
 if(USE_MOCK){const result=await mockGetOrders();if(!result.ok)throw createHttpError(result.status,result.data);return result.data}
 return request('/api/orders')
}
export async function createOrder(body){
 if(USE_MOCK){const result=await mockCreateOrder(body);if(!result.ok)throw createHttpError(result.status,result.data);return result.data}
 return request('/api/orders',{method:'POST',body:JSON.stringify(body)})
}
export async function assignOrder(id,assigneeUserId){return request(`/api/orders/${id}/assignee`,{method:'PATCH',body:JSON.stringify({assigneeUserId})})}
export async function changeOrderStatus(id,status){return request(`/api/orders/${id}/status`,{method:'PATCH',body:JSON.stringify({status})})}

export async function getEngineers(){return request('/api/users/engineers')}
