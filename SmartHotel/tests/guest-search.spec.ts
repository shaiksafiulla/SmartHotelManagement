
import { test, expect } from "@playwright/test";

const username = process.env.SMART_HOTEL_USERNAME;
const password = process.env.SMART_HOTEL_PASSWORD;

test("user can search guests by name, email, phone and nationality", async ({ page }) => {
    test.skip(!username || !password, "Set SmartHotel test credentials first.");

    // STEP 1: Login
    await page.goto("/login");

    await page.getByPlaceholder("Enter username").fill(username!);
    await page.getByPlaceholder("Enter password").fill(password!);

    await page.getByRole("button", { name: "Sign In" }).click();

    await expect(page).toHaveURL(/\/dashboard$/);

    // STEP 2: Open Guest Management
    await page.goto("/guests");

    await expect(
        page.getByRole("heading", { name: "Guest Management" })
    ).toBeVisible();

    // STEP 3: Create a unique test guest
    const uniqueId = Date.now();

    const firstName = "SearchTest";
    const lastName = "Guest";
    const email = `search.${uniqueId}@example.com`;
    const phone = "9876543210";
    const nationality = "Indian";

    await page.getByRole("button", { name: "+ Add Guest" }).click();

    const dialog = page.getByRole("dialog");

    await dialog.getByPlaceholder("Enter first name").fill(firstName);
    await dialog.getByPlaceholder("Enter last name").fill(lastName);
    await dialog.getByPlaceholder("Enter email address").fill(email);
    await dialog.getByPlaceholder("Enter phone number").fill(phone);
    await dialog.getByPlaceholder("Enter nationality").fill(nationality);

    await dialog.getByRole("button", { name: "Save" }).click();

    // STEP 4: Verify guest appears
    const search = page.getByPlaceholder(
        "Search by name, email, phone or nationality..."
    );

    const guestRow = page.getByRole("row").filter({
        hasText: email,
    });

    await expect(guestRow).toBeVisible();

    // STEP 5: Search by full name
    await search.fill(`${firstName} ${lastName}`);

    await expect(guestRow).toBeVisible();
    await expect(page.getByText(/Showing 1 of \d+ guests/)).toBeVisible();

    // STEP 6: Search by email (uppercase to test case-insensitivity)
    await search.fill(email.toUpperCase());

    await expect(guestRow).toBeVisible();

    // STEP 7: Search by phone
    await search.fill(phone);

    await expect(guestRow).toBeVisible();

    // STEP 8: Search by nationality
    await search.fill("INDIAN");

    await expect(guestRow).toBeVisible();

    // STEP 9: Search with no matching result
    await search.fill("NoSuchGuest12345");

    await expect(
        page.getByRole("heading", { name: "No matching guests" })
    ).toBeVisible();

    await expect(guestRow).toHaveCount(0);

    // STEP 10: Clear search
    await search.fill("");

    await expect(guestRow).toBeVisible();

    // STEP 11: Delete test guest
    await search.fill(email);

    await guestRow.getByRole("button", { name: "Delete" }).click();

    const confirmationDialog = page.getByRole("alertdialog");

    await confirmationDialog.getByRole("button", {
        name: "Delete",
    }).click();

    await expect(guestRow).toHaveCount(0);
});
