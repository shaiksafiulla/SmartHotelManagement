
import { test, expect } from "@playwright/test";

const username = process.env.SMART_HOTEL_USERNAME;
const password = process.env.SMART_HOTEL_PASSWORD;

test("user can create, edit and delete a guest", async ({ page }) => {
    test.skip(
        !username || !password,
        "Set SmartHotel test credentials first."
    );

    // STEP 1: Login
    await page.goto("/login");

    await page.getByPlaceholder("Enter username").fill(username!);
    await page.getByPlaceholder("Enter password").fill(password!);

    await page.getByRole("button", { name: "Sign In" }).click();

    await expect(page).toHaveURL(/\/dashboard$/);

    // STEP 2: Open Guest Management
    await page.goto("/guests");

    //await page.pause();

    await expect(
        page.getByRole("heading", { name: "Guest Management" })
    ).toBeVisible();

    // Unique email prevents conflicts with existing records
    const uniqueId = Date.now();

    const email = `playwright.${uniqueId}@example.com`;

    const firstName = "Playwright";
    const lastName = "TestGuest";

    // STEP 3: Create Guest
    await page.getByRole("button", { name: "+ Add Guest" }).click();

    const dialog = page.getByRole("dialog");

    await expect(
        dialog.getByRole("heading", { name: "Add Guest" })
    ).toBeVisible();

    await dialog.getByPlaceholder("Enter first name").fill(firstName);
    await dialog.getByPlaceholder("Enter last name").fill(lastName);
    await dialog.getByPlaceholder("Enter email address").fill(email);
    await dialog.getByPlaceholder("Enter phone number").fill("9876543210");
    await dialog.getByPlaceholder("Enter nationality").fill("Indian");

    await dialog.getByRole("button", { name: "Save" }).click();

    // STEP 4: Verify Guest Created
    const guestRow = page.getByRole("row").filter({
        hasText: email,
    });

    await expect(guestRow).toBeVisible();

    await expect(guestRow).toContainText(firstName);
    await expect(guestRow).toContainText(lastName);

    // STEP 5: Edit Guest
    await guestRow.getByRole("button", { name: "Edit" }).click();

    const editDialog = page.getByRole("dialog");

    await expect(
        editDialog.getByRole("heading", { name: "Edit Guest" })
    ).toBeVisible();

    await editDialog.getByPlaceholder("Enter last name").fill("UpdatedGuest");

    await editDialog.getByRole("button", { name: "Save" }).click();

    // STEP 6: Verify Guest Updated
    const updatedRow = page.getByRole("row").filter({
        hasText: email,
    });

    await expect(updatedRow).toBeVisible();
    await expect(updatedRow).toContainText("UpdatedGuest");

    // STEP 7: Request Guest Deletion
    await updatedRow.getByRole("button", { name: "Delete" }).click();

    const confirmationDialog = page.getByRole("alertdialog");

    await expect(
        confirmationDialog.getByRole("heading", {
            name: "Delete Guest?",
        })
    ).toBeVisible();

    // STEP 8: Confirm Deletion
    await confirmationDialog.getByRole("button", {
        name: "Delete",
    }).click();

    // STEP 9: Verify Guest Deleted
    await expect(updatedRow).toHaveCount(0);
});
