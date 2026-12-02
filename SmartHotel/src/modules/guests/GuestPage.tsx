import { useState } from "react";
import type { Guest } from "@/types/guest";
import GuestForm from "./components/GuestForm";
import GuestList from "./components/GuestList";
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
import type { GuestFormData } from "@/types/guest";
import { toast } from "sonner";




function GuestPage() {
    const [guests, setGuests] = useState<Guest[]>([
        {
            id: 1,
            firstName: "John",
            lastName: "Smith",
            email: "john@example.com",
            phoneNumber: "9876543210",
            nationality: "Indian",
        },
        {
            id: 2,
            firstName: "Sarah",
            lastName: "Jones",
            email: "sarah@example.com",
            phoneNumber: "8765432109",
            nationality: "British",
        },
        {
            id: 3,
            firstName: "Michael",
            lastName: "Brown",
            email: "michael@example.com",
            phoneNumber: "9988776655",
            nationality: "American",
        },
    ]);
    const [searchTerm, setSearchTerm] = useState("");
    const [isGuestDialogOpen, setIsGuestDialogOpen] = useState(false);
    const [selectedGuest, setSelectedGuest] = useState<Guest | null>(null);
    const [guestToDelete, setGuestToDelete] = useState<Guest | null>(null);

    //search functionality
    const filteredGuests = guests.filter((guest) => {
        const search = searchTerm.toLowerCase();

        return (
            `${guest.firstName} ${guest.lastName}`
                .toLowerCase()
                .includes(search) ||
            guest.email.toLowerCase().includes(search) ||
            guest.phoneNumber.includes(search) ||
            guest.nationality.toLowerCase().includes(search)
        );
    });

    //initilize the edit operation
    function handleEdit(guest: Guest) {
        setSelectedGuest(guest);
        setIsGuestDialogOpen(true);
    }
    function handleSaveGuest(data: GuestFormData) {
        if (selectedGuest) {
            // Update existing guest
            setGuests((previousGuests) =>
                previousGuests.map((guest) =>
                    guest.id === selectedGuest.id
                        ? { ...guest, ...data }
                        : guest
                )
            );
        } else {
            // Add new guest
            setGuests((previousGuests) => {
                const newId =
                    previousGuests.length > 0
                        ? Math.max(...previousGuests.map((guest) => guest.id)) + 1
                        : 1;

                return [
                    ...previousGuests,
                    {
                        id: newId,
                        ...data,
                    },
                ];
            });
        }

        // Close modal and clear selection
        setIsGuestDialogOpen(false);
        setSelectedGuest(null);
        toast.success(
            selectedGuest
                ? "Guest updated successfully."
                : "Guest created successfully."
        );
    }
    function handleDeleteRequest(guest: Guest) {
        setGuestToDelete(guest);
    }
    function handleConfirmDelete() {
        if (!guestToDelete) {
            return;
        }
        setGuests((previousGuests) =>
            previousGuests.filter(
                (guest) => guest.id !== guestToDelete.id
            )
        );

        toast.success("Guest deleted successfully.");

        setGuestToDelete(null);
    }
    return (
        <div className="space-y-6">
            <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                <div>
                    <h1 className="text-2xl font-bold">Guest Management-- sync updated</h1>
                    <p className="text-muted-foreground">
                        Manage hotel guests and their information.
                    </p>
                </div>

                <button onClick={() => {
                    setSelectedGuest(null);
                    setIsGuestDialogOpen(true);
                }} className="w-full rounded-md bg-blue-600 px-4 py-2 text-white hover:bg-blue-700 sm:w-auto">
                    + Add Guest
                </button>
            </div>

            <div className="space-y-4">
                <div className="max-w-md">
                    <input
                        type="text"
                        value={searchTerm}
                        onChange={(event) => setSearchTerm(event.target.value)}
                        placeholder="Search by name, email, phone or nationality..."
                        className="w-full rounded-md border bg-white px-3 py-2 text-sm"
                    />
                </div>
                <p className="text-sm text-gray-500">
                    Showing {filteredGuests.length} of {guests.length} guests
                </p>
                <GuestList
                    guests={filteredGuests}
                    onEdit={handleEdit}
                    onDelete={handleDeleteRequest}
                />
            </div>
            <Dialog
                open={isGuestDialogOpen}
                onOpenChange={setIsGuestDialogOpen}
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
            <AlertDialog
                open={guestToDelete !== null}
                onOpenChange={(open) => {
                    if (!open) {
                        setGuestToDelete(null);
                    }
                }}
            >
                <AlertDialogContent>
                    <AlertDialogHeader>
                        <AlertDialogTitle>Delete Guest?</AlertDialogTitle>

                        <AlertDialogDescription>
                            Are you sure you want to delete{" "}
                            <strong>
                                {guestToDelete?.firstName} {guestToDelete?.lastName}
                            </strong>
                            ? This action cannot be undone.
                        </AlertDialogDescription>
                    </AlertDialogHeader>

                    <AlertDialogFooter>
                        <AlertDialogCancel>Cancel</AlertDialogCancel>
                        <AlertDialogAction
                            onClick={handleConfirmDelete}
                            className="bg-red-600 text-white hover:bg-red-700"
                        >
                            Delete
                        </AlertDialogAction>
                    </AlertDialogFooter>
                </AlertDialogContent>
            </AlertDialog>
        </div>
    );
}

export default GuestPage;