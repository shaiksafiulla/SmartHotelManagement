
import { test, expect } from "@playwright/test";

const username = process.env.SMART_HOTEL_USERNAME;
const password = process.env.SMART_HOTEL_PASSWORD;

test("guest form validates incorrect input", async ({ page }) => {
    test.skip(!username || !password, "Set SmartHotel test credentials first.");

    // STEP 1: Login
    await page.goto("/login");

    await page.getByPlaceholder("Enter username").fill(username!);
    await page.getByPlaceholder("Enter password").fill(password!);

    await page.getByRole("button", { name: "Sign In" }).click();

    await expect(page).toHaveURL(/\/dashboard$/);

    // STEP 2: Open Guest Management
    await page.goto("/guests");

    await page.getByRole("button", { name: "+ Add Guest" }).click();

    const dialog = page.getByRole("dialog");

    await expect(
        dialog.getByRole("heading", { name: "Add Guest" })
    ).toBeVisible();

    // STEP 3: Submit an empty form
    await dialog.getByRole("button", { name: "Save" }).click();

    await expect(dialog.getByText("First name is required.")).toBeVisible();
    await expect(dialog.getByText("Last name is required.")).toBeVisible();
    await expect(dialog.getByText("Email address is required.")).toBeVisible();

    await expect(
        dialog.getByText("Phone number must contain between 7 and 15 digits.")
    ).toBeVisible();

    // STEP 4: Enter an invalid phone number
    await dialog.getByPlaceholder("Enter first name").fill("Validation");
    await dialog.getByPlaceholder("Enter last name").fill("Test");
    await dialog.getByPlaceholder("Enter email address").fill("valid@example.com");
    await dialog.getByPlaceholder("Enter phone number").fill("123456");

    await dialog.getByRole("button", { name: "Save" }).click();

    await expect(
        dialog.getByText("Phone number must contain between 7 and 15 digits.")
    ).toBeVisible();

    // STEP 5: Correct the phone number
    await dialog.getByPlaceholder("Enter phone number").fill("9876543210");

    await expect(
        dialog.getByText("Phone number must contain between 7 and 15 digits.")
    ).toHaveCount(0);

    // STEP 6: Check native browser email validation
    const emailInput = dialog.getByPlaceholder("Enter email address");

    await emailInput.fill("invalid-email");

    const emailIsInvalid = await emailInput.evaluate(
        (element) => (element as HTMLInputElement).validity.typeMismatch
    );

    expect(emailIsInvalid).toBe(true);

    // Native browser validation should prevent form submission.
    await dialog.getByRole("button", { name: "Save" }).click();

    await expect(dialog).toBeVisible();
});
