import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "react-router-dom";
import { useAuthStore } from "@/store/authStore";
import { authApi } from "../api/authApi";
import type { AuthResult, LoginRequest, RegisterRequest } from "../types";

function toAuthUser(result: AuthResult) {
  return { userId: result.userId, username: result.username, email: result.email, roles: result.roles };
}

export function useLogin() {
  const setAuth = useAuthStore((s) => s.setAuth);
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (payload: LoginRequest) => authApi.login(payload),
    onSuccess: (result) => {
      setAuth({ accessToken: result.accessToken, refreshToken: result.refreshToken, user: toAuthUser(result) });
      navigate("/products");
    },
  });
}

export function useRegister() {
  const setAuth = useAuthStore((s) => s.setAuth);
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (payload: RegisterRequest) => authApi.register(payload),
    onSuccess: (result) => {
      setAuth({ accessToken: result.accessToken, refreshToken: result.refreshToken, user: toAuthUser(result) });
      navigate("/products");
    },
  });
}

export function useLogout() {
  const refreshToken = useAuthStore((s) => s.refreshToken);
  const clearAuth = useAuthStore((s) => s.clearAuth);
  const navigate = useNavigate();

  return () => {
    if (refreshToken) authApi.revoke(refreshToken).catch(() => undefined);
    clearAuth();
    navigate("/login");
  };
}
