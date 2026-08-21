import type { PaginatedResult } from "@/features/products/types";

export type { PaginatedResult };

export type OrderStatus = "Pending" | "Confirmed" | "Processing" | "Shipped" | "Delivered" | "Cancelled";

export interface OrderItem {
  id: string;
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface Order {
  id: string;
  orderNumber: string;
  customerId: string;
  status: OrderStatus;
  orderDate: string;
  totalAmount: number;
  currency: string;
  items: OrderItem[];
}

export interface OrderQuery {
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
  searchTerm?: string;
  customerId?: string;
  status?: OrderStatus;
}

export interface CreateOrderItemRequest {
  productId: string;
  quantity: number;
}

export interface CreateOrderRequest {
  customerId: string;
  currency: string;
  items: CreateOrderItemRequest[];
}
