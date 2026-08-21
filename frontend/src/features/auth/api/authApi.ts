import { apiClient } from "@/lib/axios";
import type { AuthResult, LoginRequest, RegisterRequest } from "../types";

export const authApi = {
  login: (payload: LoginRequest) => apiClient.post<AuthResult>("/auth/login", payload).then((r) => r.data),
  register: (payload: RegisterRequest) => apiClient.post<AuthResult>("/auth/register", payload).then((r) => r.data),
  revoke: (refreshToken: string) => apiClient.post("/auth/revoke", { refreshToken }),
};
