
import { API_BASE_URL } from "./apiConfig";
import { logout, refreshAccessToken } from "./authService";

import type { LoginResponse } from "@/types/auth";

let refreshPromise: Promise<LoginResponse> | null = null;

async function getNewAccessToken(): Promise<string> {
  if (!refreshPromise) {
    refreshPromise = refreshAccessToken();
  }

  try {
    const response = await refreshPromise;
    return response.accessToken;
  } finally {
    refreshPromise = null;
  }
}

type ApiRequestOptions = RequestInit & {
  skipAuth?: boolean;
};

// Extract a useful error message from the .NET API response.
async function getErrorMessage(response: Response): Promise<string> {
  try {
    const errorData = await response.json();

    // ASP.NET Core validation response
    if (errorData.errors && typeof errorData.errors === "object") {
      const validationMessages = Object.values(errorData.errors)
        .flat()
        .filter((message): message is string => typeof message === "string");

      if (validationMessages.length > 0) {
        return validationMessages.join(" ");
      }
    }

    // ProblemDetails or custom API error response
    if (typeof errorData.detail === "string") {
      return errorData.detail;
    }

    if (typeof errorData.message === "string") {
      return errorData.message;
    }

    if (typeof errorData.title === "string") {
      return errorData.title;
    }
  } catch {
    // Response body was empty or was not valid JSON.
  }

  return `API Error: ${response.status} ${response.statusText}`;
}

export async function apiRequest<T>(
  endpoint: string,
  options: ApiRequestOptions = {},
): Promise<T> {
  const { skipAuth = false, ...requestOptions } = options;

  const token = localStorage.getItem("accessToken");

  let response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...requestOptions,
    headers: {
      "Content-Type": "application/json",
      ...requestOptions.headers,
      ...(!skipAuth && token ? { Authorization: `Bearer ${token}` } : {}),
    },
  });

  if (response.status === 401 && !skipAuth) {
    try {
      // Step 1: Request a new access token
      let newAccessToken = localStorage.getItem("accessToken");

      // Check whether another request has already refreshed the token
      if (!newAccessToken || newAccessToken === token) {
        newAccessToken = await getNewAccessToken();
      }

      // Step 2: Retry the original API request
      response = await fetch(`${API_BASE_URL}${endpoint}`, {
        ...requestOptions,
        headers: {
          "Content-Type": "application/json",
          ...requestOptions.headers,
          Authorization: `Bearer ${newAccessToken}`,
        },
      });

      // Step 3: If retry also fails with 401, end the session
      if (response.status === 401) {
        throw new Error("Authentication failed after token refresh.");
      }
    } catch {
      logout();
      window.location.href = "/login";

      throw new Error("Your session has expired. Please sign in again.");
    }
  }

  if (!response.ok) {
    const message = await getErrorMessage(response);
    throw new Error(message);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}
