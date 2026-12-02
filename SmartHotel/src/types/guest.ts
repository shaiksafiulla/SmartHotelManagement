
export interface Guest {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  nationality: string;
}
export type GuestFormData = Omit<Guest, "id">;
export type GuestFormErrors = Partial<
  Record<keyof GuestFormData, string>
>;
