import { computed, ref } from 'vue'
import { getCurrentUser,isAuthenticated,signOut } from './api/auth.js'
export const currentUser=ref(getCurrentUser())
export const loggedIn=computed(()=>isAuthenticated() && Boolean(currentUser.value))
export function setCurrentUser(user){ currentUser.value=user }
export function clearCurrentUser(){ signOut(); currentUser.value=null }
