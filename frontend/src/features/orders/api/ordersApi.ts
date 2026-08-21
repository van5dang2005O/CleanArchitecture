import { apiClient } from "@/lib/axios";
import type { PaginatedResult } from "@/features/products/types";
import type { CreateOrderRequest, Order, OrderQuery } from "../types";

export const ordersApi = {
  list: (query: OrderQuery) => apiClient.get<PaginatedResult<Order>>("/orders", { params: query }).then((r) => r.data),
  create: (payload: CreateOrderRequest) => apiClient.post<Order>("/orders", payload).then((r) => r.data),
  cancel: (id: string) => apiClient.post<Order>(`/orders/${id}/cancel`).then((r) => r.data),
  updateStatus: (id: string, status: string) =>
    apiClient.patch<Order>(`/orders/${id}/status`, { status }).then((r) => r.data),
};
