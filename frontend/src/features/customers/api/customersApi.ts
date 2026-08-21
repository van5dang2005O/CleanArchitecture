import { apiClient } from "@/lib/axios";
import type { CreateCustomerRequest, Customer, CustomerQuery, PaginatedResult } from "../types";

export const customersApi = {
  list: (query: CustomerQuery) =>
    apiClient.get<PaginatedResult<Customer>>("/customers", { params: query }).then((r) => r.data),
  create: (payload: CreateCustomerRequest) => apiClient.post<Customer>("/customers", payload).then((r) => r.data),
  remove: (id: string) => apiClient.delete(`/customers/${id}`),
};
