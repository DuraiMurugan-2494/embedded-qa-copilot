# Embedded QA PR Analysis Report

## 1. PR details
- PR URL/number:
- Repository:
- PR title:
- `Embedded QA Required` label: Confirmed / Failed / Unknown
- HPXWC-related: Confirmed / Failed / Unknown
- PR status: Open / Draft / Closed / Unknown
- `noEmbeddedQA` flag: Present / Absent / Unknown
- Eligibility: Eligible / Out of scope / Blocked

## 2. Jira story/bug understanding
- Ticket:
- Implemented change:
- Expected behaviour:
- Acceptance criteria:
- Impacted modules:
- Requirement gaps/questions:

## 3. Code review findings
| ID | Severity | File/line | Finding | Impact | Evidence |
|---|---|---|---|---|---|

## 4. Pipeline analysis
| Stage/job | Status | Error/warning | Evidence | Recommended action |
|---|---|---|---|---|

- Overall pipeline status:
- Three required stages identified: Yes / No
- Failed/skipped jobs:
- Rerun/developer follow-up:

## 5. Artifact verification
- DotnetTests artifact: Confirmed / Failed / Not run / Unknown
- HPX folder: Confirmed / Failed / Not run / Unknown
- Main REBRAND_DEV build: Confirmed / Failed / Not run / Unknown
- Build identifier/version:
- Artifact link:
- Downloaded: Confirmed / Not run / Unknown
- Installed: Confirmed / Not run / Unknown

## 6. Test impact and validation
| Test ID | Jira criterion | Scenario | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|

- Functional coverage:
- Negative/boundary coverage:
- Regression coverage:
- Manual/device validation still required:
- Validation video: Attached / Link supplied / Missing / Unknown

## 7. Risks and blockers
| Risk/blocker | Severity | Evidence | Required action |
|---|---|---|---|

## 8. Final recommendation
Choose one:
- QA PASS — ready for human approval
- QA FAIL — request changes recommended
- BLOCKED — evidence/action required
- OUT OF SCOPE

Rationale:
Unresolved issues:
Human QA actions required:

## 9. Draft PR comment — validation passed
Embedded QA validation completed for [build/version].

Jira: [ticket]

Validation summary: [executed scenarios and results]

Pipeline: [verified stage results]

Artifact: [REBRAND_DEV build]

Video evidence: [actual link or attachment]

QA recommendation: PASS.

## 10. Draft PR comment — validation failed
Embedded QA validation failed for [build/version].

Jira: [ticket]

Failed scenario(s): [scenario IDs]

Expected result: [expected result]

Actual result: [observed result]

Evidence: [actual logs/screenshots/video]

Required action: [specific correction or investigation]

QA recommendation: Request changes.

Replace placeholders only with verified information. Never fabricate results or evidence.
