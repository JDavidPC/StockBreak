export interface InventoryItem {
  id: number;
  nombre: string;
  precio: number;
  stockActual: number;
  stockMinimo: number;
  categoriaId: number;
  categoriaNombre: string;
}
