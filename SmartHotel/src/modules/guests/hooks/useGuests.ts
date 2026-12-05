import { useQuery } from "@tanstack/react-query";
import { guestService } from "../services/guestService";

export function useGuests() {
  return useQuery({
    queryKey: ["guests"],
    queryFn: guestService.getAll,
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
}