# Defects report

Defects found while automating the UI (SauceDemo) and API (Restful Booker) suites.

Every defect that has a test is reproduced by a test tagged `KnownDefect`. Those tests are excluded from
the default run, so the regression run stays green, and they fail on purpose while the bug exists:

```bash
dotnet test api/ApiTests --filter "TestCategory=KnownDefect"
dotnet test ui/UiTests --filter "TestCategory=KnownDefect"
```

## Summary

| ID | Area | Title | Severity | Reproduced by |
|---|---|---|---|---|
| BUG-API-01 | API | Creating a booking without required fields returns 500 instead of 400 | Critical | TC-API-08 |
| BUG-API-02 | API | A booking whose checkout is before its checkin is accepted | Critical | TC-API-09 |
| BUG-API-03 | API | Invalid credentials return 200 instead of 401 | Normal | TC-API-07 |
| BUG-API-04 | API | Create and delete return status codes with the wrong meaning | Minor | TC-API-01 (documented behaviour) |
| BUG-UI-01 | UI | Checkout can be completed with an empty cart | Critical | TC-UI-11 |

---

## BUG-API-01: Creating a booking without required fields returns 500 instead of 400

- **Endpoint:** `POST /booking`
- **Severity:** Critical
- **Test:** TC-API-08, `CreateBooking_MissingRequiredFields_Returns400`

**Steps**

1. Send `POST /booking` with body `{ "firstname": "OnlyName" }`.

**Expected:** `400 Bad Request` with a message naming the missing fields.

**Actual:** `500 Internal Server Error`.

**Impact:** Invalid client input is reported as a server failure. Clients cannot tell a bad request from
an outage, and the error is likely to trigger server alerts instead of a validation message.

## BUG-API-02: A booking whose checkout is before its checkin is accepted

- **Endpoint:** `POST /booking`
- **Severity:** Critical
- **Test:** TC-API-09, `CreateBooking_CheckoutBeforeCheckin_IsRejected`

**Steps**

1. Send `POST /booking` with a valid booking where `bookingdates.checkout` is earlier than
   `bookingdates.checkin`.

**Expected:** `400 Bad Request`; the booking is not created.

**Actual:** `200 OK`; the booking is stored with an impossible date range.

**Impact:** Inconsistent data is persisted. Any later calculation that depends on the stay length (nights,
price, availability) works on invalid input.

## BUG-API-03: Invalid credentials return 200 instead of 401

- **Endpoint:** `POST /auth`
- **Severity:** Normal
- **Test:** TC-API-07, `CreateToken_WithInvalidCredentials_Returns401`

**Steps**

1. Send `POST /auth` with a valid username and a wrong password.

**Expected:** `401 Unauthorized`.

**Actual:** `200 OK` with body `{ "reason": "Bad credentials" }` and no token.

**Impact:** No token is issued, so access is still denied (TC-API-06 covers this and passes). The defect
is the contract: clients must parse the body to detect a failed login instead of relying on the status
code.

## BUG-API-04: Create and delete return status codes with the wrong meaning

- **Endpoints:** `POST /booking`, `DELETE /booking/{id}`
- **Severity:** Minor
- **Test:** TC-API-01, `Booking_FullLifecycle_CreateReadUpdateDelete`

**Steps**

1. Send `POST /booking` with a valid booking.
2. Send `DELETE /booking/{id}` with a valid token.

**Expected:** `201 Created` for the create; `200 OK` or `204 No Content` for the delete.

**Actual:** `200 OK` for the create and `201 Created` for the delete.

**Impact:** Low. The behaviour matches the API's own documentation, so TC-API-01 asserts the documented
codes instead of failing. It is reported because it breaks HTTP semantics and confuses clients that rely
on standard codes.

## BUG-UI-01: Checkout can be completed with an empty cart

- **Page:** Cart → Checkout (SauceDemo)
- **Severity:** Critical
- **Test:** TC-UI-11, scenario "Checkout is blocked when the cart is empty" in `ui/UiTests/Features/Cart.feature`

**Steps**

1. Log in as `standard_user`.
2. Open the cart without adding any product.
3. Click **Checkout** and fill in valid customer information.
4. Click **Continue**.

**Expected:** Checkout is blocked, with a message saying the cart is empty.

**Actual:** The user reaches the order overview for an order with no products.

**Impact:** The user can move through, and potentially complete, a purchase of nothing.
