# Embedded QA Copilot — Agents and Workflow Only

This package contains only the GitHub Copilot custom agents, shared repository instructions, reusable PR analysis prompt, workflow document and QA report template.

It intentionally excludes:
- MCP server configuration and integrations.
- GitHub Actions or Azure DevOps pipeline definitions.
- Automated PR triggers.
- Deployment or build installation automation.

## Install
1. Extract this ZIP.
2. Copy `.github/` and `docs/` into the root of your repository.
3. Open the repository in VS Code.
4. Open GitHub Copilot Chat in Agent mode.
5. Select `PR Orchestrator`.
6. Provide a PR URL/number and ask it to run the Embedded QA PR workflow.

## Included agents
- PR Orchestrator
- Jira Requirement
- Code Review
- Pipeline Analysis
- Artifact Verification
- Test Impact
- QA Decision & Report

Agent access to Jira, GitHub PR data, pipeline logs and artifacts depends on the tools and integrations already available in your Copilot environment. Without those connections, provide the relevant information as context.

The agents analyze and draft recommendations. Human QA remains responsible for actual installation, validation video and final GitHub review decision.
