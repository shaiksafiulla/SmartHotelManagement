import { useState } from "react";
import type { GuestFormData, GuestFormErrors } from "@/types/guest";
import { validateGuestForm } from "../utils/guestValidation";
import { toast } from "sonner";

function useGuestForm(
  initialData?: GuestFormData,
  onSave?: (data: GuestFormData) => void,
) {
  const [formData, setFormData] = useState<GuestFormData>(
    initialData ?? {
      firstName: "",
      lastName: "",
      email: "",
      phoneNumber: "",
      nationality: "",
    },
  );
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errors, setErrors] = useState<GuestFormErrors>({});

  function handleChange(event: React.ChangeEvent<HTMLInputElement>) {
    const { name, value } = event.target;

    setFormData((previousData) => ({
      ...previousData,
      [name]: value,
    }));

    setErrors((previousErrors) => {
      const updatedErrors = { ...previousErrors };
      delete updatedErrors[name as keyof GuestFormData];
      return updatedErrors;
    });
  }

  function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const newErrors = validateGuestForm(formData);

    setErrors(newErrors);

    if (Object.keys(newErrors).length > 0) {
      toast.error("Please correct the highlighted fields.");
      return;
    }

    setIsSubmitting(true);

    try {
      onSave?.(formData);
    } finally {
      setIsSubmitting(false);
    }
  }

  return {
    formData,
    errors,
    handleChange,
    handleSubmit,
    isSubmitting,
  };
}

export default useGuestForm;
