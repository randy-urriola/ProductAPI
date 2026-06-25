// Registro de usuario
'use client';
import { useState } from 'react';
import api from '@/services/api';
import { useRouter } from 'next/navigation';

export default function Register() {
	const [username, setUsername] = useState('');
	const [email, setEmail] = useState('');
	const [password, setPassword] = useState('');
	const [successMessage, setSuccessMessage] = useState('');
	const [errorMessage, setErrorMessage] = useState('');
	const [loading, setLoading] = useState(false);
	const router = useRouter();

	const validateForm = () => {
		if (!username.trim() || !email.trim() || !password.trim()) {
			setErrorMessage('❌ Todos los campos son obligatorios.');
			return false;
		}
		// Validación básica de email
		const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
		if (!emailRegex.test(email)) {
			setErrorMessage('❌ Ingresa un correo electrónico válido.');
			return false;
		}
		return true;
	};

	const handleRegister = async () => {
		if (!validateForm()) return;

		try {
			setLoading(true);
			await api.post('/auth/register', { username, email, password });

			setSuccessMessage('✅ Usuario creado con éxito. Ahora puedes iniciar sesión.');
			setErrorMessage('');
			setTimeout(() => router.push('/'), 2000);
		} catch (error) {
			setErrorMessage('❌ Error al registrar usuario. Intenta de nuevo.');
			setSuccessMessage('');
			setLoading(false);
		}
	};

	return (
		<div className="min-h-screen flex items-center justify-center bg-[#000000] text-[#FFFFFF] px-4">
			<div className="bg-[#1F1F1F] p-8 rounded-lg shadow-lg w-full max-w-xl mx-auto">
				<h1 className="text-3xl font-bold text-[#FF4500] mb-6">Registro de Usuario</h1>

				{/* Banner de éxito */}
				{successMessage && (
					<div className="bg-green-100 border border-green-400 text-green-700 px-4 py-3 rounded-lg mb-4 w-full text-center flex flex-col items-center">
						{successMessage}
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

				{/* Campo usuario */}
				<input
					className="w-full p-3 mb-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
					placeholder="Usuario"
					value={username}
					onChange={(e) => setUsername(e.target.value)}
				/>

				{/* Campo email */}
				<input
					className="w-full p-3 mb-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
					type="email"
					placeholder="Correo electrónico"
					value={email}
					onChange={(e) => setEmail(e.target.value)}
				/>

				{/* Campo contraseña */}
				<input
					className="w-full p-3 mb-4 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
					type="password"
					placeholder="Contraseña"
					value={password}
					onChange={(e) => setPassword(e.target.value)}
				/>

				{/* Botón registrar */}
				<button
					className="w-full bg-[#FF4500] hover:bg-[#F97316] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105 mb-2"
					onClick={handleRegister}
				>
					✅ Registrar
				</button>

				{/* Botón volver al login */}
				<button
					className="w-full bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={() => router.push('/')}
				>
					🔙 Volver al login
				</button>
			</div>
		</div>
	);
}
