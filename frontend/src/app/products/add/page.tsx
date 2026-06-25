'use client';
import { useState } from 'react';
import api from '@/services/api';
import { useRouter } from 'next/navigation';

export default function AddProductPage() {
	const router = useRouter();

	// Estados del formulario
	const [Name, setName] = useState('');
	const [Description, setDescription] = useState('');
	const [Price, setPrice] = useState('');
	const [State, setState] = useState('');
	const [error, setError] = useState('');

	const handleSubmit = async (e: React.FormEvent) => {
		e.preventDefault();

		// Validaciones básicas
		if (!Name || !Price || !State) {
			setError('Por favor completa los campos obligatorios.');
			return;
		}

		try {
			await api.post(
				'/products',
				{
					Name,
					Description,
					Price: parseFloat(Price),
					State: State === '',
				},
				{
					headers: { Authorization: `Bearer ${localStorage.getItem('token')}` },
				}
			);

			router.push('/products'); // redirige a la lista
		} catch (err) {
			setError('Error al registrar el producto. Intenta nuevamente.');
		}
	};

	return (
		<div className="min-h-screen bg-[#000000] text-[#FFFFFF] p-6 flex items-center justify-center">
			<div className="bg-[#1F1F1F] p-8 rounded-lg shadow-lg w-full max-w-xl mx-auto">
				<h1 className="text-3xl font-bold text-[#FF4500] mb-6">Registrar Producto</h1>

				{error && <p className="text-red-500 mb-4">{error}</p>}

				<form onSubmit={handleSubmit} className="space-y-4">
					<div>
						<label className="block font-semibold mb-1">Nombre *</label>
						<input
							type="text"
							value={Name}
							onChange={(e) => setName(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
							placeholder="Ej. Laptop Dell"
						/>
					</div>

					<div>
						<label className="block font-semibold mb-1">Descripción</label>
						<textarea
							value={Description}
							onChange={(e) => setDescription(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
							placeholder="Detalles del producto"
						/>
					</div>

					<div>
						<label className="block font-semibold mb-1">Precio *</label>
						<input
							type="number"
							step="0.01"
							value={Price}
							onChange={(e) => setPrice(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
							placeholder="Ej. 499.99"
						/>
					</div>

					<div>
						<label className="block font-semibold mb-1">Estado *</label>
						<select
							value={State}
							onChange={(e) => setState(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
						>
							<option value="">Seleccione un estado</option>
							<option value="disponible">Disponible</option>
							<option value="agotado">Agotado</option>
						</select>
					</div>

					{/* Botón guardar */}
					<button
						type="submit"
						className="w-full bg-[#FF4500] hover:bg-[#F97316] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					>
						💾 Guardar Producto
					</button>

					{/* Botón volver */}
					<button
						type="button"
						className="w-full bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105 mt-2"
						onClick={() => router.push('/products')}
					>
						↩ Volver
					</button>
				</form>
			</div>
		</div>
	);
}
