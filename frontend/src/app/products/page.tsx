'use client';
import { useState } from 'react';
import api from '@/services/api';
import ProductTable from '@/components/ProductTable';
import { useRouter } from 'next/navigation';

interface Filters {
	Search: string;
	State: string;
	MinPrice: number | '';
	MaxPrice: number | '';
	SortBy: string;
	SortOrder: string;
	Page: number;
	PageSize: number;
}

export default function Products() {
	const router = useRouter();

	// Estado de filtros en el padre
	const [filters, setFilters] = useState<Filters>({
		Search: '',
		State: '',
		MinPrice: '',
		MaxPrice: '',
		SortBy: 'Name',
		SortOrder: 'asc',
		Page: 1,
		PageSize: 10,
	});

	const handleDownload = async () => {
		const res = await api.get('/products/report', {
			params: {
				Search: filters.Search,
				State:
					filters.State === ''
						? null
						: filters.State.toLowerCase() === 'disponible'
							? true
							: false,
				MinPrice: filters.MinPrice || null,
				MaxPrice: filters.MaxPrice || null,
				SortBy: filters.SortBy,
				SortOrder: filters.SortOrder,
				Page: filters.Page,
				PageSize: filters.PageSize,
			},
			responseType: 'blob',
			headers: { Authorization: `Bearer ${localStorage.getItem('token')}` },
		});
		const url = window.URL.createObjectURL(new Blob([res.data]));
		const link = document.createElement('a');
		link.href = url;
		link.setAttribute('download', 'ReporteProductos.pdf');
		document.body.appendChild(link);
		link.click();
	};

	const handleLogout = () => {
		localStorage.removeItem('token');
		router.push('/');
	};

	return (
		<div className="min-h-screen bg-[#000000] text-[#FFFFFF] p-6">
			<h1 className="text-2xl font-bold text-[#FF4500] mb-6">Gestión de Productos</h1>

			{/* Botón de cerrar sesión */}
			<div className="flex justify-end mb-4">
				<button
					className="bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] px-4 py-2 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={handleLogout}
				>
					🚪 Cerrar sesión
				</button>
			</div>

			{/* Tabla de productos con filtros */}
			<ProductTable onFiltersChange={setFilters} />

			{/* Botones de acciones */}
			<div className="flex justify-end gap-4 mt-6">
				<button
					className="bg-[#FF4500] hover:bg-[#F97316] text-[#FFFFFF] px-4 py-2 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={handleDownload}
				>
					📄 Descargar PDF
				</button>

				<button
					className="bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] px-4 py-2 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={() => router.push('/products/add')}
				>
					➕ Agregar Producto
				</button>
			</div>
		</div>
	);
}
