
import { useState } from "react";

import type {
    GuestFormData,
    GuestFormErrors,
} from "@/types/guest";

import { validateGuestForm } from "../utils/guestValidation";
import { toast } from "sonner";

function useGuestForm(
    initialData?: GuestFormData,
    onSave?: (data: GuestFormData) => void | Promise<void>,
) {
    // -----------------------------------------
    // 1. FORM STATE
    // -----------------------------------------

    const [formData, setFormData] = useState<GuestFormData>(
        initialData ?? {
            firstName: "",
            lastName: "",
            email: "",
            phoneNumber: "",
            nationality: "",
        }
    );

    const [errors, setErrors] = useState<GuestFormErrors>({});
    const [isSubmitting, setIsSubmitting] = useState(false);

    // -----------------------------------------
    // 2. HANDLE INPUT CHANGES
    // -----------------------------------------

    function handleChange(
        event: React.ChangeEvent<HTMLInputElement>
    ) {
        const { name, value } = event.target;

        setFormData((previousData) => ({
            ...previousData,
            [name]: value,
        }));

        // Clear the validation error for the changed field
        setErrors((previousErrors) => {
            const updatedErrors = { ...previousErrors };

            delete updatedErrors[name as keyof GuestFormData];

            return updatedErrors;
        });
    }

    // -----------------------------------------
    // 3. HANDLE FORM SUBMISSION
    // -----------------------------------------

    async function handleSubmit(
        event: React.FormEvent<HTMLFormElement>
    ) {
        event.preventDefault();

        // Prevent duplicate submissions
        if (isSubmitting) {
            return;
        }

        // Validate form data
        const newErrors = validateGuestForm(formData);

        setErrors(newErrors);

        if (Object.keys(newErrors).length > 0) {
            toast.error("Please correct the highlighted fields.");
            return;
        }

        // Submit form data to parent component
        try {
            setIsSubmitting(true);

            await onSave?.(formData);

        } catch (error) {
            toast.error(
                error instanceof Error
                    ? error.message
                    : "Unable to save guest."
            );
        } finally {
            setIsSubmitting(false);
        }
    }

    // -----------------------------------------
    // 4. RETURN FORM VALUES AND HANDLERS
    // -----------------------------------------

    return {
        formData,
        errors,
        handleChange,
        handleSubmit,
        isSubmitting,
    };
}

export default useGuestForm;
