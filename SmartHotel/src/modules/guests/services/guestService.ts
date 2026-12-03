import { apiRequest } from "@/services/apiClient";
import type { Guest, GuestFormData } from "@/types/guest";

export const guestService = {
  getAll: () => {
    return apiRequest<Guest[]>("/Guests");
  },

  getById: (id: number) => {
    return apiRequest<Guest>(`/Guests/${id}`);
  },

  create: (guest: GuestFormData) => {
    return apiRequest<Guest>("/Guests", {
      method: "POST",
      body: JSON.stringify(guest),
    });
  },

  update: (id: number, guest: GuestFormData) => {
    return apiRequest<void>(`/Guests/${id}`, {
      method: "PUT",
      body: JSON.stringify(guest),
    });
  },

  delete: (id: number) => {
    return apiRequest<void>(`/Guests/${id}`, {
      method: "DELETE",
    });
  },
};