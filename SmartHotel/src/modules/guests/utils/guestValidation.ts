import type { GuestFormData, GuestFormErrors } from "@/types/guest";

export function validateGuestForm(
  data: GuestFormData
): GuestFormErrors {
  const newErrors: GuestFormErrors = {};

  if (!data.firstName.trim()) {
    newErrors.firstName = "First name is required.";
  }

  if (!data.lastName.trim()) {
    newErrors.lastName = "Last name is required.";
  }

  if (!data.email.trim()) {
    newErrors.email = "Email address is required.";
  }

  const phoneDigits = data.phoneNumber.replace(/\D/g, "");

  if (phoneDigits.length < 7 || phoneDigits.length > 15) {
    newErrors.phoneNumber =
      "Phone number must contain between 7 and 15 digits.";
  }

  return newErrors;
}