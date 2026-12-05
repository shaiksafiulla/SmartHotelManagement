
import { test, expect } from "@playwright/test";

test("unauthenticated user should be redirected to login", async ({ page }) => {
  await page.goto("/guests");

  await expect(page).toHaveURL(/\/login$/);

  await expect(
    page.getByRole("heading", { name: "SmartHotel" })
  ).toBeVisible();

  await expect(
    page.getByRole("button", { name: "Sign In" })
  ).toBeVisible();
});
