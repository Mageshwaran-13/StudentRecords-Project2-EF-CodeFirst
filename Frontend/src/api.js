import axios from "axios";

export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || "https://localhost:44382/api";

const api = axios.create({ baseURL: API_BASE_URL, headers: { "Content-Type": "application/json" } });

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("sr_token");
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export default api;