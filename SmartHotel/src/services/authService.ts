import { apiRequest } from "./apiClient";
import type { LoginRequest, LoginResponse } from "@/types/auth";

export async function login(credentials: LoginRequest): Promise<LoginResponse> {
  const response = await apiRequest<LoginResponse>("/Auth/login", {
    method: "POST",
    body: JSON.stringify(credentials),
    skipAuth: true,
  });

  localStorage.setItem("accessToken", response.accessToken);
  localStorage.setItem("refreshToken", response.refreshToken);

  localStorage.setItem("accessTokenExpiration", response.accessTokenExpiration);

  localStorage.setItem(
    "refreshTokenExpiration",
    response.refreshTokenExpiration,
  );

  return response;
}

export async function refreshAccessToken(): Promise<LoginResponse> {
  const refreshToken = localStorage.getItem("refreshToken");

  if (!refreshToken) {
    throw new Error("Refresh token not found.");
  }

  const response = await apiRequest<LoginResponse>("/Auth/refresh", {
    method: "POST",
    body: JSON.stringify({ refreshToken }),
    skipAuth: true,
  });

  localStorage.setItem("accessToken", response.accessToken);
  localStorage.setItem("refreshToken", response.refreshToken);

  localStorage.setItem("accessTokenExpiration", response.accessTokenExpiration);

  localStorage.setItem(
    "refreshTokenExpiration",
    response.refreshTokenExpiration,
  );

  return response;
}
export function logout(): void {
  localStorage.removeItem("accessToken");
  localStorage.removeItem("refreshToken");
  localStorage.removeItem("accessTokenExpiration");
  localStorage.removeItem("refreshTokenExpiration");
}
