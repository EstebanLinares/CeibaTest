# Performance tests: GET /booking

Load test for `GET /booking` on Restful Booker with **k6**.

## Requirements

- [k6](https://grafana.com/docs/k6/latest/set-up/install-k6/) v0.43 or later
- Internet access (the script imports the k6 summary helper from jslib.k6.io)

## Run

From the repository root:

```bash
k6 run performance/booking-load-test.js
```

The run takes about 2 minutes. The results are written to `performance/results/` (ignored by git):

| File | Content |
|---|---|
| `summary.md` | Table with average, median, P90, P95, throughput, error rate and threshold verdicts |
| `summary.json` | Full k6 summary |

k6 exits with a non-zero code when a threshold fails.

## Configuration

| Variable | Default | Meaning |
|---|---|---|
| `BASE_URL` | `https://restful-booker.herokuapp.com` | Service under test |
| `VUS` | `10` | Virtual users |
| `RAMP_UP` | `30s` | Time to go from 0 to `VUS` users |
| `STEADY` | `90s` | Time at `VUS` users after the ramp-up |
| `THINK_TIME` | `1` | Seconds each user waits between requests |
| `RESULTS_DIR` | `performance/results` | Where the summary files are written |

Example: `k6 run -e STEADY=120s performance/booking-load-test.js`

## Design

- **Warm-up:** `setup()` sends 3 requests to wake the Heroku dyno. They are tagged `phase=warmup`;
  every metric and threshold uses the `phase=load` sub-metrics, so the warm-up never skews the results.
- **Thresholds:** error rate < 1 %, P90 < 800 ms, P95 < 1000 ms, checks > 99 %.
- **Checks:** status 200 and a non-empty JSON list of `bookingid` integers.

Results and analysis: [documentation/performance-report.md](../documentation/performance-report.md).
