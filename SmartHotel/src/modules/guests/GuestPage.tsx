
import { useCallback, useEffect, useState } from "react";

import GuestForm from "./components/GuestForm";
import GuestList from "./components/GuestList";
import { guestService } from "./services/guestService";

import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog";

import {
    AlertDialog,
    AlertDialogAction,
    AlertDialogCancel,
    AlertDialogContent,
    AlertDialogDescription,
    AlertDialogFooter,
    AlertDialogHeader,
    AlertDialogTitle,
} from "@/components/ui/alert-dialog";

import type { Guest, GuestFormData } from "@/types/guest";
import { toast } from "sonner";

function GuestPage() {
    // 1. STATE MANAGEMENT

    const [guests, setGuests] = useState<Guest[]>([]);
    const [searchTerm, setSearchTerm] = useState("");

    const [isGuestDialogOpen, setIsGuestDialogOpen] = useState(false);
    const [selectedGuest, setSelectedGuest] = useState<Guest | null>(null);
    const [guestToDelete, setGuestToDelete] = useState<Guest | null>(null);

    const [isLoading, setIsLoading] = useState(true);
    const [loadError, setLoadError] = useState<string | null>(null);
    const [isDeleting, setIsDeleting] = useState(false);

    // 2. LOAD GUESTS FROM API

    const loadGuests = useCallback(async () => {
        try {
            setIsLoading(true);
            setLoadError(null);

            const data = await guestService.getAll();

            setGuests(data);
        } catch (error) {
            const message =
                error instanceof Error
                    ? error.message
                    : "Unable to load guests.";

            setLoadError(message);
            toast.error(message);
        } finally {
            setIsLoading(false);
        }
    }, []);

    useEffect(() => {
        void loadGuests();
    }, [loadGuests]);

    // 3. SEARCH FUNCTIONALITY

    const filteredGuests = guests.filter((guest) => {
        const search = searchTerm.toLowerCase().trim();

        return (
            `${guest.firstName} ${guest.lastName}`
                .toLowerCase()
                .includes(search) ||
            guest.email.toLowerCase().includes(search) ||
            guest.phoneNumber.includes(search) ||
            guest.nationality.toLowerCase().includes(search)
        );
    });

    // 4. OPEN ADD GUEST DIALOG

    function handleAddGuest() {
        setSelectedGuest(null);
        setIsGuestDialogOpen(true);
    }

    // 5. OPEN EDIT GUEST DIALOG

    function handleEdit(guest: Guest) {
        setSelectedGuest(guest);
        setIsGuestDialogOpen(true);
    }

    // 6. SAVE GUEST (CREATE / UPDATE)

    async function handleSaveGuest(data: GuestFormData) {
        try {
            if (selectedGuest) {
                await guestService.update(selectedGuest.id, data);
                toast.success("Guest updated successfully.");
            } else {
                await guestService.create(data);
                toast.success("Guest created successfully.");
            }

            setIsGuestDialogOpen(false);
            setSelectedGuest(null);

            // Refresh the list after a successful save.
            await loadGuests();
        } catch (error) {
            toast.error(
                error instanceof Error
                    ? error.message
                    : "Unable to save guest."
            );
        }
    }

    // 7. REQUEST GUEST DELETION

    function handleDeleteRequest(guest: Guest) {
        setGuestToDelete(guest);
    }

    // 8. CONFIRM GUEST DELETION

    async function handleConfirmDelete() {
        if (!guestToDelete) {
            return;
        }

        try {
            setIsDeleting(true);

            await guestService.delete(guestToDelete.id);

            toast.success("Guest deleted successfully.");

            setGuestToDelete(null);

            await loadGuests();
        } catch (error) {
            toast.error(
                error instanceof Error
                    ? error.message
                    : "Unable to delete guest."
            );
        } finally {
            setIsDeleting(false);
        }
    }

    // 9. RENDER UI

    return (
        <div className="space-y-6">

            {/* Page Header */}

            <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                <div>
                    <h1 className="text-2xl font-bold">
                        Guest Management
                    </h1>

                    <p className="text-muted-foreground">
                        Manage hotel guests and their information.
                    </p>
                </div>

                <button
                    onClick={handleAddGuest}
                    className="w-full rounded-md bg-blue-600 px-4 py-2 text-white hover:bg-blue-700 sm:w-auto"
                >
                    + Add Guest
                </button>
            </div>

            {/* Guest Search and List */}

            <div className="space-y-4">

                <div className="max-w-md">
                    <input
                        type="text"
                        value={searchTerm}
                        onChange={(event) =>
                            setSearchTerm(event.target.value)
                        }
                        placeholder="Search by name, email, phone or nationality..."
                        className="w-full rounded-md border bg-white px-3 py-2 text-sm"
                    />
                </div>

                {/* LOADING STATE */}

                {isLoading ? (
                    <div className="py-10 text-center text-muted-foreground">
                        <p>Loading guests...</p>
                    </div>

                ) : loadError ? (

                    /* ERROR STATE */

                    <div className="rounded-lg border border-red-200 bg-red-50 p-8 text-center">
                        <h3 className="font-semibold text-red-700">
                            Unable to load guests
                        </h3>

                        <p className="mt-2 text-sm text-red-600">
                            {loadError}
                        </p>

                        <button
                            onClick={() => void loadGuests()}
                            className="mt-4 rounded-md bg-red-600 px-4 py-2 text-sm text-white hover:bg-red-700"
                        >
                            Retry
                        </button>
                    </div>

                ) : guests.length === 0 ? (

                    /* EMPTY STATE */

                    <div className="rounded-lg border border-dashed p-10 text-center">
                        <h3 className="font-semibold">
                            No guests found
                        </h3>

                        <p className="mt-2 text-sm text-muted-foreground">
                            There are currently no guest records.
                            Start by adding your first guest.
                        </p>

                        <button
                            onClick={handleAddGuest}
                            className="mt-4 rounded-md bg-blue-600 px-4 py-2 text-sm text-white hover:bg-blue-700"
                        >
                            + Add Your First Guest
                        </button>
                    </div>

                ) : filteredGuests.length === 0 ? (

                    /* SEARCH EMPTY STATE */

                    <div className="rounded-lg border border-dashed p-8 text-center">
                        <h3 className="font-semibold">
                            No matching guests
                        </h3>

                        <p className="mt-2 text-sm text-muted-foreground">
                            No guests match "{searchTerm}".
                            Try a different search term.
                        </p>
                    </div>

                ) : (

                    /* GUEST LIST STATE */

                    <>
                        <p className="text-sm text-gray-500">
                            Showing {filteredGuests.length} of {guests.length} guests
                        </p>

                        <GuestList
                            guests={filteredGuests}
                            onEdit={handleEdit}
                            onDelete={handleDeleteRequest}
                        />
                    </>
                )}

            </div>

            {/* Add / Edit Guest Dialog */}

            <Dialog
                open={isGuestDialogOpen}
                onOpenChange={(open) => {
                    setIsGuestDialogOpen(open);

                    if (!open) {
                        setSelectedGuest(null);
                    }
                }}
            >
                <DialogContent className="sm:max-w-xl">

                    <DialogHeader>
                        <DialogTitle>
                            {selectedGuest ? "Edit Guest" : "Add Guest"}
                        </DialogTitle>

                        <DialogDescription>
                            {selectedGuest
                                ? "Update the guest information."
                                : "Enter the guest details to create a new guest record."}
                        </DialogDescription>
                    </DialogHeader>

                    <GuestForm
                        key={selectedGuest?.id ?? "new"}
                        initialData={
                            selectedGuest
                                ? {
                                    firstName: selectedGuest.firstName,
                                    lastName: selectedGuest.lastName,
                                    email: selectedGuest.email,
                                    phoneNumber: selectedGuest.phoneNumber,
                                    nationality: selectedGuest.nationality,
                                }
                                : undefined
                        }
                        onSave={handleSaveGuest}
                    />

                </DialogContent>
            </Dialog>

            {/* Delete Guest Confirmation Dialog */}

            <AlertDialog
                open={guestToDelete !== null}
                onOpenChange={(open) => {
                    if (!open && !isDeleting) {
                        setGuestToDelete(null);
                    }
                }}
            >
                <AlertDialogContent>

                    <AlertDialogHeader>
                        <AlertDialogTitle>
                            Delete Guest?
                        </AlertDialogTitle>

                        <AlertDialogDescription>
                            Are you sure you want to delete{" "}

                            <strong>
                                {guestToDelete?.firstName}{" "}
                                {guestToDelete?.lastName}
                            </strong>

                            ? This action cannot be undone.
                        </AlertDialogDescription>
                    </AlertDialogHeader>

                    <AlertDialogFooter>
                        <AlertDialogCancel disabled={isDeleting}>
                            Cancel
                        </AlertDialogCancel>

                        <AlertDialogAction
                            onClick={handleConfirmDelete}
                            disabled={isDeleting}
                            className="bg-red-600 text-white hover:bg-red-700"
                        >
                            {isDeleting ? "Deleting..." : "Delete"}
                        </AlertDialogAction>
                    </AlertDialogFooter>

                </AlertDialogContent>
            </AlertDialog>

        </div>
    );
}

export default GuestPage;
