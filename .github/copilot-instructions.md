# Embedded QA PR Analysis — Team Instructions

Follow `docs/embedded-qa-pr-workflow.md` when analyzing HPXWC pull requests.

## Scope and eligibility
- Select only HPXWC-related PRs labelled `Embedded QA Required`.
- Verify that the PR is Open before validation.
- If the PR is Draft, validation is not required.
- If the `noEmbeddedQA` flag is present, validation is not required.
- If any eligibility detail cannot be verified, report it as Unknown and do not assume the PR is eligible.

## Requirement understanding
Before testing, review the associated Jira User Story or Bug. Understand:
- What change is being implemented.
- Expected behaviour.
- Impacted modules.
- Acceptance criteria, when available.

Do not invent requirements or silently resolve ambiguity.

## Pipeline and artifact review
- Review `hpi-main.hpx-dev` under Review Required → View Details.
- Inspect pipeline errors, warnings and stage status.
- The source process states that three required stages should be Passed. Do not guess their names; report the exact stage names only when visible or supplied by the team.
- If stages fail or are skipped, recommend rerunning jobs or contacting developers. Do not claim a rerun occurred unless evidence confirms it.
- Inspect `DotnetTests` → `HPX` and identify the main `REBRAND_DEV` build.
- Do not claim the build was downloaded or installed unless evidence confirms it.

## Validation and decision
- Validation must be based on Jira requirements.
- AI-generated scenarios are recommendations, not executed tests.
- Distinguish Confirmed, Failed, Not run and Unknown.
- If validation passes, prepare an approval comment draft and identify the required video evidence.
- If validation fails, prepare a Request Changes comment draft and identify the required video evidence.
- Never invent test results, logs, build metadata or video links.

## Human control
The agents analyze and prepare recommendations. A human QA reviewer performs installation/device validation, attaches the actual video and submits Approve or Request changes.
