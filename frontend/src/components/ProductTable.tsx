'use client';
import { useEffect, useState } from 'react';
import {
	useReactTable,
	getCoreRowModel,
	getSortedRowModel,
	flexRender,
	ColumnDef,
} from '@tanstack/react-table';
import api from '@/services/api';
import { useRouter } from 'next/navigation';

type Product = {
	id: string;
	name: string;
	Description: string;
	price: number;
	state: boolean;
};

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

interface ProductTableProps {
	onFiltersChange: (filters: Filters) => void;
}

export default function ProductTable({ onFiltersChange }: ProductTableProps) {
	const router = useRouter();
	const [data, setData] = useState<Product[]>([]);
	const [totalPages, setTotalPages] = useState(1);
	const [currentPage, setCurrentPage] = useState(1);
	const [pageSize, setPageSize] = useState(10);

	// Filtros
	const [Search, setSearch] = useState('');
	const [State, setState] = useState<string>('');
	const [MinPrice, setMinPrice] = useState<number | ''>('');
	const [MaxPrice, setMaxPrice] = useState<number | ''>('');
	const [SortBy, setSortBy] = useState('Name');
	const [SortOrder, setSortOrder] = useState('asc');

	const fetchData = async (
		Page = 1,
		size = 10,
		searchValue = Search,
		stateValue = State,
		min = MinPrice,
		max = MaxPrice,
		sort = SortBy,
		order = SortOrder
	): Promise<void> => {
		const res = await api.get('/products', {
			params: {
				Search: searchValue || '',
				State:
					stateValue === ''
						? null
						: stateValue.toLowerCase() === 'disponible'
							? true
							: false,
				MinPrice: min || null,
				MaxPrice: max || null,
				SortBy: sort.charAt(0).toUpperCase() + sort.slice(1),
				SortOrder: order,
				Page,
				PageSize: size,
			},
			headers: { Authorization: `Bearer ${localStorage.getItem('token')}` },
		});
		setData(res.data.data || []);
		setTotalPages(res.data.totalPages);
		setCurrentPage(res.data.currentPage);
		setPageSize(size);

		// Notificar al padre los filtros actuales
		onFiltersChange({
			Search: searchValue,
			State: stateValue,
			MinPrice: min,
			MaxPrice: max,
			SortBy: sort.charAt(0).toUpperCase() + sort.slice(1),
			SortOrder: order,
			Page,
			PageSize: size,
		});
	};

	// eslint-disable-next-line react-hooks/exhaustive-deps
	useEffect(() => {
		fetchData(1, pageSize); // primera carga
	}, []);

	const columns: ColumnDef<Product>[] = [
		{ accessorKey: 'name', header: 'Nombre' },
		{
			accessorKey: 'price',
			header: 'Precio',
			cell: ({ row }) => {
				const price = row.original.price;
				const formattedPrice = new Intl.NumberFormat('en-US', {
					style: 'currency',
					currency: 'USD',
					minimumFractionDigits: 2,
					maximumFractionDigits: 2,
				}).format(price);

				return <span>{formattedPrice}</span>;
			},
		},
		{
			accessorKey: 'state',
			header: 'Estado',
			cell: ({ row }) => {
				const state = row.original.state;
				const label = state ? 'Disponible' : 'Agotado';
				const colorClass = state
					? 'text-green-600 font-semibold'
					: 'text-red-600 font-semibold';

				return <span className={colorClass}>{label}</span>;
			},
		},
		{ accessorKey: 'description', header: 'Descripción' },
		{
			id: 'acciones',
			header: 'Acciones',
			cell: ({ row }) => {
				const product = row.original;

				const handleDelete = async () => {
					const confirmDelete = window.confirm(
						`¿Seguro que quieres eliminar el producto "${product.name}"?`
					);
					if (!confirmDelete) return;

					try {
						await api.delete(`/products/${product.id}`, {
							headers: { Authorization: `Bearer ${localStorage.getItem('token')}` },
						});
						window.location.reload(); // refresca la tabla
					} catch {
						alert('Error al eliminar el producto.');
					}
				};

				return (
					<div className="flex justify-center gap-2 ">
						<button
							className="bg-blue-500 text-white px-2 py-1 rounded"
							title="Editar"
							onClick={() => router.push(`/products/edit/${product.id}`)}
						>
							✏️
						</button>

						<button
							className="bg-red-500 text-white px-2 py-1 rounded"
							title="Eliminar"
							onClick={handleDelete}
						>
							🗑️
						</button>
					</div>
				);
			},
		},
	];

	const table = useReactTable({
		data,
		columns,
		getCoreRowModel: getCoreRowModel(),
		getSortedRowModel: getSortedRowModel(),
	});

	return (
		<div className="min-h-screen bg-[#000000] text-[#FFFFFF] p-6">
			{/* Filtros */}
			<h2 className="text-xl font-bold text-[#FF4500] mb-4">Filtros</h2>
			<div className="grid grid-cols-1 md:grid-cols-6 gap-4 mb-4">
				<input
					value={Search}
					onChange={(e) => setSearch(e.target.value)}
					placeholder="Buscar por nombre o descripción..."
					className="w-full p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
				/>

				<select
					value={State}
					onChange={(e) => setState(e.target.value)}
					className="w-full p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
				>
					<option value="">Todos</option>
					<option value="disponible">Disponible</option>
					<option value="agotado">Agotado</option>
				</select>

				<input
					type="number"
					value={MinPrice}
					onChange={(e) => setMinPrice(e.target.value ? Number(e.target.value) : '')}
					placeholder="Precio mínimo"
					className="w-full p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
				/>

				<input
					type="number"
					value={MaxPrice}
					onChange={(e) => setMaxPrice(e.target.value ? Number(e.target.value) : '')}
					placeholder="Precio máximo"
					className="w-full p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
				/>
			</div>

			{/* Sección de Ordenamiento */}
			<h2 className="text-xl font-bold text-[#FF4500] mb-4">Ordenar por</h2>
			<div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
				<select
					value={SortBy}
					onChange={(e) => setSortBy(e.target.value)}
					className="w-full p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
				>
					<option value="name">Nombre</option>
					<option value="price">Precio</option>
					<option value="state">Estado</option>
				</select>

				<select
					value={SortOrder}
					onChange={(e) => setSortOrder(e.target.value)}
					className="w-full p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
				>
					<option value="asc">Ascendente</option>
					<option value="desc">Descendente</option>
				</select>
			</div>

			<button
				className="bg-[#FF4500] hover:bg-[#F97316] text-[#FFFFFF] px-4 py-2 rounded-lg font-bold transition-transform duration-200 hover:scale-105 mb-4"
				onClick={() => fetchData(1, pageSize)}
			>
				Aplicar filtros
			</button>

			{/* Tabla */}
			<table className="border-collapse border border-[#F97316] w-full">
				<thead>
					{table.getHeaderGroups().map((headerGroup) => (
						<tr key={headerGroup.id} className="bg-[#1F1F1F] text-[#FFFFFF]">
							{headerGroup.headers.map((header) => (
								<th key={header.id} className="border border-[#F97316] p-2">
									{flexRender(header.column.columnDef.header, header.getContext())}
								</th>
							))}
						</tr>
					))}
				</thead>
				<tbody>
					{table.getRowModel().rows.map((row) => (
						<tr key={row.id} className="hover:bg-[#1F1F1F] transition-colors">
							{row.getVisibleCells().map((cell) => (
								<td key={cell.id} className="border border-[#F97316] p-2">
									{flexRender(cell.column.columnDef.cell, cell.getContext())}
								</td>
							))}
						</tr>
					))}
				</tbody>
			</table>

			{/* Paginación */}
			<div className="flex justify-between mt-6 items-center">
				<button
					className="bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] px-3 py-1 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={() => fetchData(currentPage - 1, pageSize)}
					disabled={currentPage <= 1}
				>
					Anterior
				</button>
				<span>
					Página {currentPage} de {totalPages}
				</span>
				<button
					className="bg-[#1F1F1F] hover:bg-[#FF4500] text-[#FFFFFF] px-3 py-1 rounded-lg font-bold transition-transform duration-200 hover:scale-105"
					onClick={() => fetchData(currentPage + 1, pageSize)}
					disabled={currentPage >= totalPages}
				>
					Siguiente
				</button>

				{/* Selector con texto “por página” */}
				<div className="flex items-center gap-2 ml-4">
					<select
						value={pageSize}
						onChange={(e) => fetchData(1, Number(e.target.value))}
						className="p-2 rounded-md bg-[#000000] text-[#FFFFFF] border border-[#F97316] focus:outline-none focus:ring-2 focus:ring-[#FF4500]"
					>
						<option value={5}>5</option>
						<option value={10}>10</option>
						<option value={20}>20</option>
					</select>
					<span className="text-[#FFFFFF]">por página</span>
				</div>
			</div>
		</div>
	);
}
