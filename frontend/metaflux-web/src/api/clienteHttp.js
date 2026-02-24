import axios from "axios";
import { obterAccessToken } from "./sessao";

const clienteHttp = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || "/api",
  timeout: 10000
});

clienteHttp.interceptors.request.use((config) => {
  const token = obterAccessToken();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

export default clienteHttp;
