
import { test, expect } from "@playwright/test";

const username = process.env.SMART_HOTEL_USERNAME;
const password = process.env.SMART_HOTEL_PASSWORD;

test("user can log in successfully", async ({ page }) => {
  test.skip(!username || !password, "Set SmartHotel test credentials first.");

  await page.goto("/login");

  await page.getByPlaceholder("Enter username").fill(username!);
  await page.getByPlaceholder("Enter password").fill(password!);

  await page.getByRole("button", { name: "Sign In" }).click();

  await expect(page).toHaveURL(/\/dashboard$/);

  const accessToken = await page.evaluate(() =>
    localStorage.getItem("accessToken")
  );

  expect(accessToken).toBeTruthy();
});
