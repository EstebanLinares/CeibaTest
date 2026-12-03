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

Run without a visible browser (PowerShell): `$env:HEADLESS="true"; dotnet test ui/UiTests`

Slow motion for demos (PowerShell): `$env:STEP_DELAY_MS="1500"; dotnet test ui/UiTests --filter "TestCategory=Smoke"`

## Configuration

| Variable | Default |
|---|---|
| `SAUCE_BASE_URL` | `https://www.saucedemo.com` |
| `SAUCE_USERNAME` | `standard_user` |
| `SAUCE_LOCKED_USERNAME` | `locked_out_user` |
| `SAUCE_PASSWORD` | `secret_sauce` |
| `HEADLESS` | `false` (the pipeline sets `true`) |
| `EXPLICIT_WAIT_SECONDS` | `10` |
| `STEP_DELAY_MS` | `0` (demo mode: pause after each Gherkin step; not used for synchronization) |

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

| Feature | Scenario | Tags |
|---|---|---|
| Purchase | Buy the cheapest and the most expensive product (`Item total + Tax = Total`) | `@Smoke @blocker` |
| Cart | Remove the most expensive product and try to check out without data | `@Smoke @critical` |
| Cart | Every required checkout field is validated (outline, 3 examples) | `@normal` |
| Cart | Checkout is blocked when the cart is empty (BUG-UI-01) | `@KnownDefect` |
| Login | Valid credentials open the product catalog | `@blocker` |
| Login | Invalid credentials are rejected (outline, 3 examples) | `@normal` |

## Key decisions

- Products are selected by the price read at runtime (`MinBy`/`MaxBy`), never by name or index.
- Money is parsed as `decimal` so the total formula is exact.
- Explicit waits only (`WebDriverWait`); implicit wait is 0 and there is no `Thread.Sleep`.
- One browser per scenario (context injection); features run in parallel.
- Step classes share data through `ShoppingState`, created by Reqnroll once per scenario.
- On failure a screenshot is attached to the test result and the Allure report (`Allure.Reqnroll`).
