# CeibaTest
Repository for managing automated tests (UI with Selenium + API with RestSharp), performance testing with K6, and test documentation

## Contents

| Folder | Content |
|---|---|
| [ui/](ui/README.md) | UI tests for SauceDemo: Selenium 4 + Reqnroll (BDD) + NUnit |
| [api/](api/README.md) | API tests for Restful Booker: RestSharp + NUnit + JSON Schema |
| [performance/](performance/README.md) | k6 load test for `GET /booking` |
| [documentation/](documentation/) | Defects report and performance report |
| `.github/workflows/` | CI pipeline |

## CI pipeline

[`.github/workflows/qa-pipeline.yml`](.github/workflows/qa-pipeline.yml) runs on every **push** and on
every **pull request** to `main`:

| Job | Steps |
|---|---|
| UI tests | Get code → set up .NET 8 → restore → build → run tests (headless Chrome) → publish results |
| API tests | Get code → set up .NET 8 → restore → build → run tests → publish results |
| Performance test | Get code → install k6 → run load test → add metrics to the job summary |
| Allure report | Merge the UI and API Allure results and generate the HTML report |
| Pipeline result | Summary table of every job; fails the run if any job failed |

**Reports.** Each run publishes these artifacts:

| Artifact | Content |
|---|---|
| `ui-test-reports`, `api-test-reports` | TRX and JUnit XML results; UI screenshots of failed scenarios |
| `allure-report` | Combined Allure HTML report (open `index.html` after unzipping) |
| `k6-reports` | `summary.md` and `summary.json` of the load test |

The test results are also shown as check runs ("UI test results", "API test results") with the
failed tests listed.

**Successful and failed runs.** Push and pull request runs exclude the tests tagged `KnownDefect`, so
they pass while the product behaves as documented. To see a failed run, start the workflow manually
(Actions → QA pipeline → Run workflow) with **include_known_defects** checked: the known-defect tests
reproduce real bugs, so the UI and API jobs fail and the run is marked as failed.
