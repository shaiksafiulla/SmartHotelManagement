
import { apiRequest } from "./apiClient";
import type { Hotel } from "@/types/hotel";

export async function getHotels(): Promise<Hotel[]> {
  return await apiRequest<Hotel[]>("/hotels");
}
