import type { Guest } from "@/types/guest";

interface GuestListProps {
    guests: Guest[];
    onEdit: (guest: Guest) => void;
    onDelete: (guest: Guest) => void;
}

function GuestList({ guests, onEdit, onDelete }: GuestListProps) {
    if (guests.length === 0) {
        return (
            <div className="rounded-lg border bg-white p-10 text-center">
                <h3 className="font-semibold">No guests found</h3>
                <p className="mt-1 text-sm text-gray-500">
                    Add your first guest to get started.
                </p>
            </div>
        );
    }

    return (
        <div className="overflow-hidden rounded-lg border bg-white">
            {/* Desktop and tablet grid */}
            <div className="hidden overflow-x-auto md:block">
                <table className="w-full text-left text-sm">
                    <thead className="bg-gray-50 text-gray-600">
                        <tr>
                            <th className="px-4 py-3">Guest Name</th>
                            <th className="px-4 py-3">Email</th>
                            <th className="px-4 py-3">Phone</th>
                            <th className="px-4 py-3">Nationality</th>
                            <th className="px-4 py-3 text-right">Action</th>
                        </tr>
                    </thead>

                    <tbody className="divide-y">
                        {guests.map((guest) => (
                            <tr key={guest.id}>
                                <td className="px-4 py-3 font-medium">
                                    {guest.firstName} {guest.lastName}
                                </td>
                                <td className="px-4 py-3">{guest.email}</td>
                                <td className="px-4 py-3">{guest.phoneNumber}</td>
                                <td className="px-4 py-3">{guest.nationality}</td>
                                <td className="px-4 py-3 text-right">
                                    <div className="flex justify-end gap-3">
                                        <button
                                            onClick={() => onEdit(guest)}
                                            className="font-medium text-blue-600 hover:text-blue-800"
                                        >
                                            Edit
                                        </button>

                                        <button
                                            onClick={() => onDelete(guest)}
                                            className="font-medium text-red-600 hover:text-red-800"
                                        >
                                            Delete
                                        </button>
                                    </div>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>

            {/* Mobile guest cards */}
            <div className="divide-y md:hidden">
                {guests.map((guest) => (
                    <div key={guest.id} className="space-y-2 p-4">
                        <div className="flex items-center justify-between gap-3">
                            <p className="font-semibold">
                                {guest.firstName} {guest.lastName}
                            </p>

                            <div className="flex shrink-0 gap-3">
                                <button
                                    onClick={() => onEdit(guest)}
                                    className="text-sm font-medium text-blue-600"
                                >
                                    Edit
                                </button>

                                <button
                                    onClick={() => onDelete(guest)}
                                    className="text-sm font-medium text-red-600"
                                >
                                    Delete
                                </button>
                            </div>
                        </div>

                        <p className="break-all text-sm text-gray-600">
                            {guest.email}
                        </p>
                        <p className="text-sm text-gray-600">{guest.phoneNumber}</p>
                        <p className="text-sm text-gray-500">{guest.nationality}</p>
                    </div>
                ))}
            </div>
        </div>
    );
}

export default GuestList;