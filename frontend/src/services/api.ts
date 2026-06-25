import axios from 'axios';

const api = axios.create({
	baseURL: 'http://localhost:5119/api', // Backend ProductAPI
});

// Interceptor para incluir el token en cada request
api.interceptors.request.use(
	(config) => {
		const token = localStorage.getItem('token');
		if (token) {
			config.headers.Authorization = `Bearer ${token}`;
		}
		console.log(config);
		return config;
	},
	(error) => Promise.reject(error)
);

// Interceptor para manejar errores globales (ej. token inválido)
api.interceptors.response.use(
	(response) => response,
	(error) => {
		if (error.response?.status === 401) {
			// Si el token expira o es inválido → redirige al login
			localStorage.removeItem('token');
			window.location.href = '/';
		}
		return Promise.reject(error);
	}
);

export default api;
