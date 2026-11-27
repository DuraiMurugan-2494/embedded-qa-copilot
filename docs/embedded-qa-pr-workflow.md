# Embedded QA PR Analysis Workflow

## Objective
Provide a consistent, AI-assisted analysis process for HPXWC pull requests requiring Embedded QA review. This workflow follows the team's supplied `Embedded QA PR Validation Process`.

## Step 1 — Identify eligible PRs
Filter pull requests using the `Embedded QA Required` label and select only HPXWC-related PRs.

## Step 2 — Check PR status and understand Jira
- Confirm the PR is Open.
- If the PR is Draft, validation is not required.
- If the `noEmbeddedQA` flag is present, validation is not required.
- Open the associated Jira User Story or Bug.
- Understand the implemented change, expected behaviour and impacted modules.

The Jira Requirement Agent extracts the ticket context. The Code Review and Test Impact agents use that context for their analysis.

## Step 3 — Review required pipeline
Open the `Review Required` section and choose `hpi-main.hpx-dev` → `View Details`.

The Pipeline Analysis Agent reviews the available pipeline evidence.

## Step 4 — Analyze errors, warnings and stage status
Review pipeline errors, warnings and stage status. The source process states that three required stages should be in Passed state. The exact stage names must be taken from the actual pipeline/team configuration; do not infer them from an unclear screenshot.

## Step 5 — Handle failed or skipped stages
If stages fail or are skipped, identify the failed/skipped jobs and recommend rerunning jobs or contacting developers. Record the outcome of any rerun only when new execution evidence is available.

## Step 6 — Verify build artifact
Open the `DotnetTests` artifact, expand `HPX`, and identify the main `REBRAND_DEV` build.

The Artifact Verification Agent checks the available artifact evidence. Downloading the build is an execution action and must not be claimed unless confirmed.

## Step 7 — Install and validate
Install and validate the build based on Jira requirements. The Test Impact Agent proposes scenarios and maps them to requirements. A QA engineer or connected test execution system must provide actual execution results.

Record actual results, logs and relevant evidence. Proposed scenarios are not passed tests.

## Step 8 — If validation passes
Prepare an approval comment that summarizes the validation and includes the actual validation video. A human QA reviewer submits Approve.

## Step 9 — If validation fails
Prepare a Request Changes comment that describes the failed validation and includes the actual validation video. A human QA reviewer submits Request changes.

## Agent execution sequence
1. PR Orchestrator: eligibility and coordination.
2. Jira Requirement: story/bug context.
3. Code Review: changed code analysis.
4. Pipeline Analysis: pipeline evidence.
5. Artifact Verification: build artifact evidence.
6. Test Impact: test scenarios and coverage.
7. QA Decision & Report: consolidated outcome.

If multi-agent delegation is unavailable, run the specialist agents sequentially and provide their findings to the orchestrator.

## Evidence rules
Use `Confirmed`, `Failed`, `Not run` and `Unknown`. Missing or inaccessible evidence is not a pass. Distinguish AI analysis from actions performed by a human QA engineer.
