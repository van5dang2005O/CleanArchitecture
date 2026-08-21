import { Navigate, Route, Routes } from "react-router-dom";
import { AppLayout } from "@/components/layout/AppLayout";
import { ProtectedRoute } from "@/components/layout/ProtectedRoute";
import { LoginPage } from "@/features/auth/pages/LoginPage";
import { RegisterPage } from "@/features/auth/pages/RegisterPage";
import { CustomersPage } from "@/features/customers/pages/CustomersPage";
import { OrdersPage } from "@/features/orders/pages/OrdersPage";
import { ProductsPage } from "@/features/products/pages/ProductsPage";

export function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />

      <Route element={<ProtectedRoute />}>
        <Route element={<AppLayout />}>
          <Route index element={<Navigate to="/products" replace />} />
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/orders" element={<OrdersPage />} />
        </Route>
      </Route>

      <Route path="/forbidden" element={<div className="p-8 text-center">You do not have access to this page.</div>} />
      <Route path="*" element={<Navigate to="/products" replace />} />
    </Routes>
  );
}
