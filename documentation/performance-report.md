# Performance report: GET /booking

Load test of `GET https://restful-booker.herokuapp.com/booking` with k6. Script:
[performance/booking-load-test.js](../performance/booking-load-test.js).

## Test design

| Item | Value |
|---|---|
| Tool | k6 v0.43.1 |
| Virtual users | 10 |
| Ramp-up | 30 s (0 → 10 VUs) |
| Duration | 2 min total: 30 s ramp-up + 90 s steady load at 10 VUs |
| Think time | 1 s between requests per VU |
| Warm-up | 3 requests in `setup()` before the load starts, tagged `phase=warmup` and excluded from the metrics |
| Checks per response | Status 200; body is a non-empty JSON list of `bookingid` integers |
| Acceptance criteria | Error rate < 1 %, P90 < 800 ms, P95 < 1000 ms, checks > 99 % |

**Assumption:** "Duration: 2 minutes" is read as the total test duration, including the ramp-up. It
can be changed with `-e RAMP_UP=30s -e STEADY=120s` if the 2 minutes are meant as steady load only.

The acceptance criteria are not part of the requirement; they are set for a read-only listing endpoint
used interactively, where a response under one second is acceptable to a user.

## Results

Run on 2026-12-03, from a single client machine (Colombia) against the public Heroku instance.

| Metric | Value |
|---|---|
| Requests (load phase) | 917 |
| Average response time | 125 ms |
| Median | 111 ms |
| P90 | 207 ms |
| P95 | 210 ms |
| Min / Max | 103 ms / 524 ms |
| Throughput, whole run | 7.52 req/s |
| Throughput, steady load (31 s – 120 s) | ≈ 8.84 req/s |
| Error rate | 0.00 % (0 of 917) |
| Checks passed | 100 % |
| Data received | 19 MB (≈ 26 KB per response) |

All four acceptance criteria passed.

### Service behaviour

- **Stable under load.** During the 90 s of steady load the service completed 8 to 10 requests every
  second, with no drops, and the spread of response times is narrow (median 111 ms, P95 210 ms). There
  were no errors, timeouts or interrupted iterations.
- **The server is not the bottleneck.** With 10 VUs and 1 s of think time, the maximum possible
  throughput is 10 / (1 s + 0.125 s) ≈ 8.9 req/s. The steady-load throughput (≈ 8.84 req/s) matches it,
  so the server served every request the users generated without queueing.
- **Latency is mostly network.** Server time (`http_req_waiting`) has a median of 106 ms and a P95 of
  126 ms. The jump to ≈ 207 ms at P90 comes from transferring the 26 KB body (`http_req_receiving` P90 =
  101 ms), which depends on the network between the client and Heroku, not on the service.
- **Outliers are rare.** More than 95 % of the requests took 210 ms or less; the slowest one took
  524 ms, still about half of the 1 s criterion.

## Conclusion: does the endpoint support the defined load?

**Yes.** `GET /booking` handles 10 concurrent users with a 30 s ramp-up adequately:

1. **Reliability:** 0 % errors and 100 % of the checks passed across 917 requests.
2. **Speed:** average 125 ms and P95 210 ms, about five times below the 1 s criterion.
3. **Stability:** constant throughput and a narrow latency spread through the whole steady load.
4. **Capacity:** the throughput reached the maximum the load profile can generate, so the service
   absorbed all the demand without saturating.

### Limitations and risks

- One run from one location, against a shared public instance. The numbers show the behaviour under
  this load; they do not establish the service's capacity limit.
- 10 VUs is a light load. A stress test (increasing VUs until errors or latency rise) would be needed to
  find the breaking point.
- The endpoint is **not paginated**: it returns every booking id in one response (≈ 26 KB today). The
  response, and with it the transfer time, grows with the number of bookings. Pagination is
  recommended before the data volume grows.
