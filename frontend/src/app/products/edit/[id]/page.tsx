// Formulario editar producto - src/app/products/edit/[id]/page.tsx
'use client';
import { useEffect, useState } from 'react';
import { useRouter, useParams } from 'next/navigation';
import api from '@/services/api';

export default function EditProductPage() {
	const router = useRouter();
	const params = useParams(); // obtiene el id desde la URL
	const productId = params?.id as string;

	// Estados del formulario
	const [name, setName] = useState('');
	const [description, setDescription] = useState('');
	const [price, setPrice] = useState('');
	const [state, setState] = useState('');
	const [error, setError] = useState('');

	// Cargar datos del producto
	useEffect(() => {
		const fetchProduct = async () => {
			try {
				const res = await api.get(`/products/${productId}`, {
					headers: { Authorization: `Bearer ${localStorage.getItem('token')}` },
				});
				const p = res.data;
				setName(p.name);
				setDescription(p.description || '');
				setPrice(p.price.toString());
				setState(p.state);
			} catch (err) {
				setError('Error al cargar el producto.');
			}
		};
		if (productId) fetchProduct();
	}, [productId]);

	const handleSubmit = async (e: React.FormEvent) => {
		e.preventDefault();

		if (!name || !price || !state) {
			setError('Por favor completa los campos obligatorios.');
			return;
		}

		try {
			await api.put(
				`/products/${productId}`,
				{
					name,
					description,
					Price: parseFloat(price),
					State: state === 'disponible',
				},
				{
					headers: { Authorization: `Bearer ${localStorage.getItem('token')}` },
				}
			);
			router.push('/products');
		} catch (err) {
			setError('Error al actualizar el producto.');
		}
	};

	return (
		<div className="min-h-screen bg-[#000000] text-[#FFFFFF] p-6 flex items-center justify-center">
			<div className="bg-[#1F1F1F] p-8 rounded-lg shadow-lg w-full max-w-xl mx-auto">
				<h1 className="text-3xl font-bold text-[#FF4500] mb-6">Editar Producto</h1>

				{error && <p className="text-red-500 mb-4">{error}</p>}

				<form onSubmit={handleSubmit} className="space-y-4">
					<div>
						<label className="block font-semibold mb-1">Nombre *</label>
						<input
							type="text"
							value={name}
							onChange={(e) => setName(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
						/>
					</div>

					<div>
						<label className="block font-semibold mb-1">Descripción</label>
						<textarea
							value={description}
							onChange={(e) => setDescription(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
						/>
					</div>

					<div>
						<label className="block font-semibold mb-1">Precio *</label>
						<input
							type="number"
							step="0.01"
							value={price}
							onChange={(e) => setPrice(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
						/>
					</div>

					<div>
						<label className="block font-semibold mb-1">Estado *</label>
						<select
							value={state}
							onChange={(e) => setState(e.target.value)}
							className="w-full p-3 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
						>
							<option value="">Seleccione un estado</option>
							<option value="disponible">Disponible</option>
							<option value="agotado">Agotado</option>
						</select>
					</div>

					{/* Botón actualizar */}
					<button
						type="submit"
						className="w-full bg-[#FF4500] hover:bg-[#F97316] text-[#FFFFFF] py-3 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					>
						💾 Actualizar Producto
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
