export interface Product {
  id: string;
  name: string;
  sku: string;
  description?: string | null;
  price: number;
  currency: string;
  stockQuantity: number;
  isActive: boolean;
  createdAt: string;
}

export interface PaginatedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ProductQuery {
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
  searchTerm?: string;
  isActive?: boolean;
}

export interface CreateProductRequest {
  name: string;
  sku: string;
  description?: string;
  price: number;
  currency: string;
  stockQuantity: number;
}
