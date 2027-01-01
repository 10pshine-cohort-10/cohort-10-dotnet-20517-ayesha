import axios from 'axios'

export const api = axios.create({ baseURL: '/api' })


export const STATUS = ['Pending', 'In progress', 'Completed', 'On hold']
export const PRIORITY = ['Low', 'Medium', 'High']
export const DONE = 2

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('tf_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(undefined, (error) => {
  const token = localStorage.getItem('tf_token')
  if (error.response?.status === 401 && token && error.config?.headers?.Authorization === `Bearer ${token}`) {
    localStorage.removeItem('tf_token')
    location.assign('/login')
  }
  return Promise.reject(error)
})

export function errorText(error) {
  const data = error.response?.data
  if (typeof data === 'string' && data) return data
  if (Array.isArray(data)) return data.map((d) => d.description).join(' ')
  if (data?.errors) return Object.values(data.errors).flat().join(' ')
  return data?.message || 'Something went wrong. Check that the API is running.'
}

export function isAdmin() {
  try {
    const part = localStorage.getItem('tf_token').split('.')[1]
    const claims = JSON.parse(atob(part.replace(/-/g, '+').replace(/_/g, '/')))
    const key = Object.keys(claims).find((k) => k.endsWith('role'))
    return [].concat(claims[key]).includes('Admin')
  } catch {
    return false
  }
}
