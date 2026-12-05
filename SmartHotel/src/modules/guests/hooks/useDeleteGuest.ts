
import { useMutation, useQueryClient } from "@tanstack/react-query";

import { guestService } from "../services/guestService";

export function useDeleteGuest() {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: (guestId: number) => {
            return guestService.delete(guestId);
        },

        onSuccess: () => {
            return queryClient.invalidateQueries({
                queryKey: ["guests"],
            });
        },
    });
}
