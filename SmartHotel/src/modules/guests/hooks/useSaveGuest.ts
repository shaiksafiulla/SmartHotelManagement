
import { useMutation, useQueryClient } from "@tanstack/react-query";

import { guestService } from "../services/guestService";
import type { GuestFormData } from "@/types/guest";

interface SaveGuestVariables {
    guestId: number | null;
    data: GuestFormData;
}

export function useSaveGuest() {
    const queryClient = useQueryClient();

    return useMutation<void, Error, SaveGuestVariables>({
        mutationFn: async ({ guestId, data }) => {
            if (guestId !== null) {
                await guestService.update(guestId, data);
            } else {
                await guestService.create(data);
            }
        },

        onSuccess: () => {
            return queryClient.invalidateQueries({
                queryKey: ["guests"],
            });
        },
    });
}
