# Set up and run the mock PR test

## Add files
Copy the entire `mock-qa/` folder into the root of your local `embedded-qa-copilot` repository.

## Create a branch and push
```bash
git switch main
git pull origin main
git switch -c test/mock-hpxwc-discount-pr
git add mock-qa
git commit -m "Add mock Embedded QA PR test scenario"
git push -u origin test/mock-hpxwc-discount-pr
```

## Open a PR
On GitHub, create a PR:
- Base: `main`
- Compare: `test/mock-hpxwc-discount-pr`
- Title: `Mock HPXWC PR: Fix discount calculation and input validation`
- Body: paste `mock-qa/pr-description.md`
- Label: `Embedded QA Required` (create this label in this test repository if it does not exist).

## Run Copilot
Open the repository in VS Code. Select `PR Orchestrator` and provide the PR URL. Also provide the local mock Jira, pipeline and artifact markdown files as context. These files simulate the external systems; they are not live Jira/Azure integrations.

Ask it to use all six specialists. Require it to disclose if delegation is unavailable and perform a sequential analysis instead.

## Blind test
Do not provide `mock-qa/expected-findings.md` to Copilot until after its report is generated. Compare the report with the answer key afterwards.

Do not merge the mock PR. Close it after testing if desired.
