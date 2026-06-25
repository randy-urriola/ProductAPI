// Login
'use client';
import { useState } from 'react';
import api from '@/services/api';
import { useRouter } from 'next/navigation';

export default function Login() {
	const [username, setUsername] = useState('');
	const [password, setPassword] = useState('');
	const [errorMessage, setErrorMessage] = useState('');
	const [successMessage, setSuccessMessage] = useState('');
	const [loading, setLoading] = useState(false);
	const [token, setToken] = useState('');
	const router = useRouter();

	const validateForm = () => {
		if (!username.trim() || !password.trim()) {
			setErrorMessage('❌ Usuario y contraseña son obligatorios.');
			return false;
		}
		return true;
	};

	const handleLogin = async () => {
		if (!validateForm()) return;

		try {
			setLoading(true);
			const res = await api.post('/auth/login', { username, password });
			localStorage.setItem('token', res.data.token); // guarda el token

			setSuccessMessage(`✅ Bienvenid@, ${username}!`);
			setErrorMessage(''); // limpia error si login es correcto
			setToken(res.data.token);

			// Espera 2 segundos mostrando el banner y luego redirige
			setTimeout(() => {
				router.push('/products'); // redirige a gestión de productos
			}, 2000);
		} catch (error) {
			setSuccessMessage('');
			setErrorMessage('❌ Usuario o contraseña incorrectos.');
			setLoading(false);
		}
	};

	return (
		<div className="min-h-screen flex items-center justify-center bg-[#000000] text-[#FFFFFF] px-4">
			<div className="bg-[#1F1F1F] p-8 rounded-lg shadow-lg w-full max-w-xl mx-auto">
				<h1 className="text-3xl font-bold text-[#FF4500] mb-6">Iniciar sesión</h1>

				{/* Banner de éxito */}
				{successMessage && (
					<div className="bg-green-100 border border-green-400 text-green-700 px-4 py-3 rounded-lg mb-4 w-full text-center flex flex-col items-center">
						{successMessage}
						<p className="mt-2 text-xs wrap-break-word">
							Token generado: {token.substring(0, 20)}...
						</p>
						{loading && (
							<div className="mt-2 border-4 border-green-400 border-t-transparent rounded-full w-6 h-6 animate-spin"></div>
						)}
					</div>
				)}

				{/* Banner de error */}
				{errorMessage && (
					<div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded-lg mb-4 w-full text-center">
						{errorMessage}
					</div>
				)}

				{/* Inputs */}
				<input
					className="w-full p-3 mb-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
					placeholder="Usuario"
					onChange={(e) => setUsername(e.target.value)}
				/>
				<input
					className="w-full p-3 mb-4 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
					type="password"
					placeholder="Contraseña"
					onChange={(e) => setPassword(e.target.value)}
				/>

				{/* Botón de entrar */}
				<button
					className="w-full bg-[#FF4500] hover:bg-[#F97316] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105 mb-2"
					onClick={handleLogin}
				>
					🚀 Entrar
				</button>

				{/* Botón de registrar */}
				<button
					className="w-full bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={() => router.push('/register')}
				>
					Registrar usuario
				</button>
			</div>
		</div>
	);
}
