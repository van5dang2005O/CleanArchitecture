import type { PaginatedResult } from "@/features/products/types";

export type { PaginatedResult };

export interface Customer {
  id: string;
  fullName: string;
  email: string;
  phone?: string | null;
  address?: string | null;
  createdAt: string;
}

export interface CustomerQuery {
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
  searchTerm?: string;
}

export interface CreateCustomerRequest {
  fullName: string;
  email: string;
  phone?: string;
  address?: string;
}
