import axios from 'axios'

const API_BASE_URL = 'http://localhost:5000/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

export const authAPI = {
  login: async (email, password) => {
    const response = await api.post('/auth/login', { email, password })
    return response.data
  },
  register: async (name, email, password) => {
    const response = await api.post('/auth/register', { name, email, password })
    return response.data
  },
}

export const placesAPI = {
  getAll: async () => {
    const response = await api.get('/places')
    return response.data
  },
  getById: async (id) => {
    const response = await api.get(`/places/${id}`)
    return response.data
  },
  getByMood: async (mood) => {
    const response = await api.get(`/places/mood/${mood}`)
    return response.data
  },
  create: async (placeData) => {
    const response = await api.post('/places', placeData)
    return response.data
  },
  update: async (id, placeData) => {
    const response = await api.put(`/places/${id}`, placeData)
    return response.data
  },
  delete: async (id) => {
    const response = await api.delete(`/places/${id}`)
    return response.data
  },
}

export default api
