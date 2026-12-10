import axios from 'axios';

export const API_BASE_URL = 'http://localhost:5287';

axios.defaults.timeout = 15000;

axios.interceptors.request.use((config) => {
  try {
    const token = JSON.parse(localStorage.getItem('aktifKullanici'))?.token;
    if (token) config.headers.Authorization = `Bearer ${token}`;
  } catch {
    // Oturum yoksa yalnızca herkese açık giriş/kayıt çağrıları yapılır.
  }
  return config;
});

axios.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('aktifKullanici');
      if (window.location.pathname !== '/') window.location.assign('/');
    }
    return Promise.reject(error);
  },
);
