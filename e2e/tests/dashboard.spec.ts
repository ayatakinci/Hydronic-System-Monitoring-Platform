import { expect, test } from "@playwright/test";

test.describe("Hydronic dashboard", () => {
  test("loads, reaches the Gateway, and shows live zone data", async ({ page }) => {
    await page.goto("/");

    await expect(page.getByRole("heading", { name: "Hydronic System Monitoring" })).toBeVisible();

    // Confirms the client successfully reached the Gateway API rather than showing
    // the "Could not reach the Gateway API." error banner.
    await expect(page.getByText("Could not reach the Gateway API.")).not.toBeVisible();

    const zoneCard = page.getByText("Boiler Room");
    await expect(zoneCard).toBeVisible({ timeout: 15_000 });

    // At least one numeric temperature reading (°C) should render somewhere on the page.
    await expect(page.getByText("°C")).not.toHaveCount(0);
  });

  test("renders the alerts section without erroring", async ({ page }) => {
    await page.goto("/");

    await expect(page.getByRole("heading", { name: "Active Alerts" })).toBeVisible();

    const alertsSection = page.locator("section", { has: page.getByRole("heading", { name: "Active Alerts" }) });
    await expect(alertsSection).toBeVisible();
  });
});
