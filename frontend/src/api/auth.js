const baseUrl=(import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/$/,'')
export async function signIn(email,password) {
  let response
  try { response=await fetch(`${baseUrl}/api/auth/login`,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,password})}) }
  catch { throw new Error('Нет связи с сервером. Проверьте запуск backend.') }
  const data=await response.json().catch(()=>null)
  if(!response.ok) throw new Error(data?.detail || data?.title || 'Не удалось войти')
  localStorage.setItem('kontrorder_token',data.token)
  localStorage.setItem('kontrorder_user',JSON.stringify(data.user))
  return data.user
}
export function signOut(){ localStorage.removeItem('kontrorder_token'); localStorage.removeItem('kontrorder_user') }
export function getToken(){ return localStorage.getItem('kontrorder_token') }
export function getCurrentUser(){
  try { return JSON.parse(localStorage.getItem('kontrorder_user') || 'null') } catch { return null }
}
export function isAuthenticated(){ return Boolean(getToken() && getCurrentUser()) }
