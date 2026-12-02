import useGuestForm from "../hooks/useGuestForm";
import type { GuestFormData } from "@/types/guest";


interface GuestFormProps {
  initialData?: GuestFormData;
  onSave: (data: GuestFormData) => void;
}

function GuestForm({ initialData, onSave }: GuestFormProps) {
  const {
    formData,
    errors,
    handleChange,
    handleSubmit,
    isSubmitting,
  } = useGuestForm(initialData, onSave);

    return (
        <form
            onSubmit={handleSubmit} className="max-w-xl space-y-4 rounded-lg border bg-white p-5">
            

            <div className="space-y-1">
                <label className="text-sm font-medium">First Name</label>
                <input
                    type="text"
                    name="firstName"
                    value={formData.firstName}
                    onChange={handleChange}
                    placeholder="Enter first name"
                    className="w-full rounded-md border px-3 py-2"
                />
                {errors.firstName && (
                    <p className="text-sm text-red-600" role="alert">
                        {errors.firstName}
                    </p>
                )}
            </div>

            <div className="space-y-1">
                <label className="text-sm font-medium">Last Name</label>
                <input
                    type="text"
                    name="lastName"
                    value={formData.lastName}
                    onChange={handleChange}
                    placeholder="Enter last name"
                    className="w-full rounded-md border px-3 py-2"
                />
                {errors.lastName && (
                    <p className="text-sm text-red-600" role="alert">
                        {errors.lastName}
                    </p>
                )}
            </div>


            <div className="space-y-1">
                <label className="text-sm font-medium">Email Address</label>
                <input
                    type="email"
                    name="email"
                    value={formData.email}
                    onChange={handleChange}
                    placeholder="Enter email address"
                    className="w-full rounded-md border px-3 py-2"
                />
                {errors.email && (
                    <p className="text-sm text-red-600" role="alert">
                        {errors.email}
                    </p>
                )}
            </div>

            <div className="space-y-1">
                <label className="text-sm font-medium">Phone Number</label>
                <input
                    type="tel"
                    name="phoneNumber"
                    value={formData.phoneNumber}
                    onChange={handleChange}
                    placeholder="Enter phone number"
                    className="w-full rounded-md border px-3 py-2"
                />
                {errors.phoneNumber && (
                    <p className="text-sm text-red-600" role="alert">
                        {errors.phoneNumber}
                    </p>
                )}
            </div>

            <div className="space-y-1">
                <label className="text-sm font-medium">Nationality</label>
                <input
                    type="text"
                    name="nationality"
                    value={formData.nationality}
                    onChange={handleChange}
                    placeholder="Enter nationality"
                    className="w-full rounded-md border px-3 py-2"
                />
            </div>



            <button
                type="submit"
                disabled={isSubmitting}
                className="rounded-md bg-blue-600 px-4 py-2 text-white hover:bg-blue-700"
            >
               {isSubmitting ? "Saving..." : "Save"}
            </button>
        </form>
    );
}

export default GuestForm;
