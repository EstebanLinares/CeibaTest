# UI tests: SauceDemo

Selenium WebDriver 4 + NUnit (C# / .NET 8) suite for https://www.saucedemo.com.

## Requirements

- .NET SDK 8.0
- Google Chrome (Selenium Manager downloads the matching chromedriver automatically)

## Run

```bash
# regression (known defects excluded)
dotnet test ui/UiTests --filter "TestCategory!=KnownDefect"

# smoke only
dotnet test ui/UiTests --filter "TestCategory=Smoke"

# known defects (fail on purpose while the bug exists)
dotnet test ui/UiTests --filter "TestCategory=KnownDefect"
```

Watch the browser (PowerShell): `$env:HEADLESS="false"; dotnet test ui/UiTests`

## Configuration

| Variable | Default |
|---|---|
| `SAUCE_BASE_URL` | `https://www.saucedemo.com` |
| `SAUCE_USERNAME` / `SAUCE_PASSWORD` | `standard_user` / `secret_sauce` |
| `HEADLESS` | `true` |
| `EXPLICIT_WAIT_SECONDS` | `10` |

## Structure

| Folder | Responsibility |
|---|---|
| `Config/` | Settings from environment variables |
| `Drivers/` | Chrome session per test |
| `Pages/` | Page Objects: business actions, no assertions |
| `Support/` | Price parsing (`decimal`), test data |
| `Tests/` | Flow 1 (purchase), Flow 2 (cart), login |

## Covered cases

| ID | Test | Category |
|---|---|---|
| TC-UI-01 | Buy cheapest + most expensive product, `Item total + Tax = Total`, confirmation | Smoke |
| TC-UI-02 | Add 3 products, remove the most expensive, checkout without data shows error | Smoke |
| TC-UI-03..05 | Checkout with each required field missing | — |
| TC-UI-08..11 | Valid and invalid logins | — |
| TC-UI-07 | Checkout with an empty cart must be blocked (BUG-UI-01) | KnownDefect |

## Key decisions

- Products are selected by the price read at runtime (`MinBy`/`MaxBy`), never by name or index.
- Money is parsed as `decimal` so the total formula is exact.
- Explicit waits only (`WebDriverWait`); implicit wait is 0 and there is no `Thread.Sleep`.
- One browser per test; fixtures run in parallel.
- On failure a screenshot is attached to the test result and the Allure report.
