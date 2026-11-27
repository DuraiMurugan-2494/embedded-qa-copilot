---
description: Run the complete Embedded QA PR analysis process for an HPXWC pull request.
---

Analyze this pull request using our Embedded QA PR Validation Process.

PR URL or number: [provide PR]

Follow this sequence:
1. Verify `Embedded QA Required`, HPXWC scope, Open status, not Draft and absence of `noEmbeddedQA`.
2. Read the associated Jira User Story or Bug and understand the expected behaviour and impacted modules.
3. Review `Review Required` → `hpi-main.hpx-dev` → `View Details`.
4. Analyze pipeline errors, warnings, stage status and failed/skipped jobs.
5. Verify `DotnetTests` → `HPX` → main `REBRAND_DEV` build.
6. Map Jira requirements to code changes and test scenarios.
7. Identify actual validation evidence and remaining manual QA work.
8. Coordinate specialist agents where supported.
9. Generate the complete QA report and an appropriate PR comment draft.

Do not assume missing evidence is a pass. Do not guess the names of the three required pipeline stages. Do not approve, merge, request changes, rerun jobs or claim installation/testing/video evidence that is not available.
