import { apiClient } from "@/lib/axios";
import type { CreateProductRequest, PaginatedResult, Product, ProductQuery } from "../types";

export const productsApi = {
  list: (query: ProductQuery) =>
    apiClient.get<PaginatedResult<Product>>("/products", { params: query }).then((r) => r.data),
  create: (payload: CreateProductRequest) => apiClient.post<Product>("/products", payload).then((r) => r.data),
  remove: (id: string) => apiClient.delete(`/products/${id}`),
};
