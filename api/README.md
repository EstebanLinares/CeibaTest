# API tests: Restful Booker

Functional and contract tests for https://restful-booker.herokuapp.com: **RestSharp** + **NUnit** +
**JsonSchema.Net**, C# / .NET 8.

## Requirements

- .NET SDK 8.0

## Run

```bash
# regression (known defects excluded)
dotnet test api/ApiTests --filter "TestCategory!=KnownDefect"

# smoke only
dotnet test api/ApiTests --filter "TestCategory=Smoke"

# known defects (fail on purpose while the bug exists)
dotnet test api/ApiTests --filter "TestCategory=KnownDefect"

# a single test case
dotnet test api/ApiTests --filter "TestCategory=TC-API-03"
```

## Configuration

| Variable | Default |
|---|---|
| `BOOKER_BASE_URL` | `https://restful-booker.herokuapp.com` |
| `BOOKER_USERNAME` | `admin` |
| `BOOKER_PASSWORD` | `password123` |
| `MAX_RESPONSE_TIME_MS` | `3000` (response time budget asserted on every lifecycle call) |

## Structure

| Folder | Responsibility |
|---|---|
| `Clients/` | `RestfulBookerClient`: one method per endpoint; `ApiResponse` wraps status, body and timing |
| `Models/` | Booking records (value equality: data sent is compared with data received) |
| `Schemas/` | JSON Schemas of the booking and of the create response |
| `Support/` | Test data factory (unique names, future dates) and schema validator |
| `Tests/` | Test fixtures, base class with token and cleanup, warm-up |
| `Config/` | Settings from environment variables |

## Test cases

| Test case | Test | Tags |
|---|---|---|
| TC-API-01 | Full lifecycle: POST → search → GET → PUT → GET → DELETE → GET 404 | `Smoke`, blocker |
| TC-API-02 | GET a booking that does not exist returns 404 | normal |
| TC-API-03 | PUT without a token returns 403 and leaves the booking unchanged | critical |
| TC-API-04 | PUT with an invalid token returns 403 | critical |
| TC-API-05 | DELETE without a token returns 403 and the booking still exists | critical |
| TC-API-06 | Invalid credentials do not produce a token | normal |
| TC-API-07 | Invalid credentials return 401 (BUG-API-03) | `KnownDefect` |
| TC-API-08 | A booking without required fields is rejected with 400 (BUG-API-01) | `KnownDefect` |
| TC-API-09 | A booking whose checkout is before its checkin is rejected (BUG-API-02) | `KnownDefect` |

Steps, expected and actual results for every defect are in
[documentation/defects-report.md](../documentation/defects-report.md).

## Key decisions

- The `bookingid` is never hardcoded: it is read from the create response.
- Every booking a test creates is tracked as soon as its id is known and deleted in `TearDown`,
  even if the test fails halfway.
- Responses are validated against a JSON Schema (structure and types) and by value.
- A warm-up request runs once before the suite, because Heroku puts the service to sleep.
- Fixtures run in parallel; each test creates its own data, so order does not matter.
