# UI tests: SauceDemo

BDD suite for https://www.saucedemo.com: **Reqnroll** (Gherkin) + **Selenium WebDriver 4** + **NUnit**, C# / .NET 8.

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

Gherkin tags become NUnit categories, so `@Smoke` or `@KnownDefect` can be used in `--filter`.
Every scenario (and every `Examples` block of an outline) carries the ID of its test case, so a single
case runs with `--filter "TestCategory=TC-UI-06"`.

Run without a visible browser (PowerShell): `$env:HEADLESS="true"; dotnet test ui/UiTests`

Step delay (PowerShell): slower `$env:STEP_DELAY_MS="1500"`, disabled `$env:STEP_DELAY_MS="0"`.

## Configuration

| Variable | Default |
|---|---|
| `SAUCE_BASE_URL` | `https://www.saucedemo.com` |
| `SAUCE_USERNAME` | `standard_user` |
| `SAUCE_LOCKED_USERNAME` | `locked_out_user` |
| `SAUCE_PASSWORD` | `secret_sauce` |
| `HEADLESS` | `false` (the pipeline sets `true`) |
| `EXPLICIT_WAIT_SECONDS` | `10` |
| `STEP_DELAY_MS` | `500` (demo mode: pause after each Gherkin step; not used for synchronization. `0` disables it; the pipeline sets `0`) |

Feature files never contain credentials: they use business aliases (`"locked out user"`) that
`Support/TestUsers.cs` resolves from configuration.

## Structure

| Folder | Responsibility |
|---|---|
| `Features/` | Gherkin scenarios (business language) |
| `StepDefinitions/` | Glue code: steps call Page Objects and assert |
| `Hooks/` | One Chrome session per scenario, screenshot on failure |
| `Pages/` | Page Objects: business actions, no assertions |
| `Support/` | Scenario state, test users, price parsing (`decimal`), test data |
| `Config/` | Settings from environment variables |
| `Drivers/` | Chrome configuration |

## Scenarios

| Test case | Feature | Scenario | Tags |
|---|---|---|---|
| TC-UI-01 | Login | Valid credentials open the product catalog | `@blocker` |
| TC-UI-02 to 04 | Login | Invalid credentials are rejected (outline, one `Examples` block per case) | `@normal` |
| TC-UI-05, TC-UI-06 | Purchase | Buy the cheapest and the most expensive product (`Item total + Tax = Total`) | `@Smoke @blocker` |
| TC-UI-07 | Cart | Remove the most expensive product and try to check out without data | `@Smoke @critical` |
| TC-UI-08 to 10 | Cart | Every required checkout field is validated (outline, one `Examples` block per case) | `@normal` |
| TC-UI-11 | Cart | Checkout is blocked when the cart is empty (BUG-UI-01) | `@KnownDefect` |

TC-UI-12 and TC-UI-13 are not automated (low risk; TC-UI-13 needs the postal code format defined first).

## Key decisions

- Products are selected by the price read at runtime (`MinBy`/`MaxBy`), never by name or index.
- Money is parsed as `decimal` so the total formula is exact.
- Explicit waits only (`WebDriverWait`); implicit wait is 0 and there is no `Thread.Sleep`.
- One browser per scenario (context injection); features run in parallel.
- Step classes share data through `ShoppingState`, created by Reqnroll once per scenario.
- On failure a screenshot is attached to the test result and the Allure report (`Allure.Reqnroll`).
