// Load test for GET /booking (Restful Booker).
//
// Profile: 10 virtual users, 30 s ramp-up, 2 min total duration (30 s ramp-up + 90 s steady load).
// A warm-up runs in setup() to wake the Heroku dyno; its requests are tagged phase=warmup and are
// excluded from every metric used to judge the endpoint (those use the phase=load sub-metrics).
//
// Run:  k6 run performance/booking-load-test.js
// Env:  BASE_URL, VUS, RAMP_UP, STEADY, THINK_TIME (seconds), RESULTS_DIR

import http from 'k6/http';
import { check, sleep } from 'k6';
import { textSummary } from 'https://jslib.k6.io/k6-summary/0.0.2/index.js';

const BASE_URL = __ENV.BASE_URL || 'https://restful-booker.herokuapp.com';
const VUS = parseInt(__ENV.VUS || '10', 10);
const RAMP_UP = __ENV.RAMP_UP || '30s';
const STEADY = __ENV.STEADY || '90s';
const THINK_TIME = parseFloat(__ENV.THINK_TIME || '1');
const RESULTS_DIR = __ENV.RESULTS_DIR || 'performance/results';

const WARM_UP_REQUESTS = 3;
const LOAD = { phase: 'load' };

export const options = {
  scenarios: {
    booking_list: {
      executor: 'ramping-vus',
      startVUs: 0,
      stages: [
        { duration: RAMP_UP, target: VUS },
        { duration: STEADY, target: VUS },
      ],
      gracefulRampDown: '10s',
    },
  },
  // Acceptance criteria. Each threshold also creates the phase=load sub-metric used in the report.
  thresholds: {
    'http_req_failed{phase:load}': ['rate<0.01'],
    'http_req_duration{phase:load}': ['p(90)<800', 'p(95)<1000'],
    'checks{phase:load}': ['rate>0.99'],
    'http_reqs{phase:load}': ['count>0'],
  },
  summaryTrendStats: ['avg', 'min', 'med', 'max', 'p(90)', 'p(95)'],
};

export function setup() {
  for (let i = 0; i < WARM_UP_REQUESTS; i++) {
    const res = http.get(`${BASE_URL}/booking`, { tags: { phase: 'warmup' }, timeout: '60s' });
    console.log(`Warm-up ${i + 1}/${WARM_UP_REQUESTS}: ${res.status} in ${Math.round(res.timings.duration)} ms`);
  }
}

export default function () {
  const res = http.get(`${BASE_URL}/booking`, {
    headers: { Accept: 'application/json' },
    tags: { phase: 'load', name: 'GET /booking' },
  });

  check(
    res,
    {
      'status is 200': (r) => r.status === 200,
      'body is a non-empty list of booking ids': (r) => {
        try {
          const body = r.json();
          return Array.isArray(body) && body.length > 0 && Number.isInteger(body[0].bookingid);
        } catch (e) {
          return false;
        }
      },
    },
    LOAD,
  );

  sleep(THINK_TIME);
}

export function handleSummary(data) {
  return {
    stdout: textSummary(data, { indent: ' ', enableColors: true }),
    [`${RESULTS_DIR}/summary.json`]: JSON.stringify(data, null, 2),
    [`${RESULTS_DIR}/summary.md`]: markdownReport(data),
  };
}

function markdownReport(data) {
  const m = data.metrics;
  const duration = m['http_req_duration{phase:load}'].values;
  const failed = m['http_req_failed{phase:load}'].values;
  const reqs = m['http_reqs{phase:load}'].values;
  const checks = m['checks{phase:load}'].values;
  const seconds = data.state.testRunDurationMs / 1000;
  const ms = (v) => `${v.toFixed(0)} ms`;
  const verdict = (name, threshold) => (m[name].thresholds[threshold].ok ? 'PASS' : 'FAIL');

  return [
    '# Load test result: GET /booking',
    '',
    `- Profile: ${VUS} VUs, ramp-up ${RAMP_UP}, steady ${STEADY}, think time ${THINK_TIME} s`,
    `- Run duration: ${seconds.toFixed(1)} s (warm-up excluded from the metrics below)`,
    '',
    '| Metric | Value | Threshold |',
    '|---|---|---|',
    `| Requests | ${reqs.count} | |`,
    `| Throughput | ${reqs.rate.toFixed(2)} req/s | |`,
    `| Average response time | ${ms(duration.avg)} | |`,
    `| Median | ${ms(duration.med)} | |`,
    `| Min / Max | ${ms(duration.min)} / ${ms(duration.max)} | |`,
    `| P90 | ${ms(duration['p(90)'])} | < 800 ms: ${verdict('http_req_duration{phase:load}', 'p(90)<800')} |`,
    `| P95 | ${ms(duration['p(95)'])} | < 1000 ms: ${verdict('http_req_duration{phase:load}', 'p(95)<1000')} |`,
    `| Error rate | ${(failed.rate * 100).toFixed(2)} % | < 1 %: ${verdict('http_req_failed{phase:load}', 'rate<0.01')} |`,
    `| Checks passed | ${(checks.rate * 100).toFixed(2)} % | > 99 %: ${verdict('checks{phase:load}', 'rate>0.99')} |`,
    '',
  ].join('\n');
}
