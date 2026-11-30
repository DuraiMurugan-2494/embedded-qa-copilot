# Mock HPXWC PR: Fix discount calculation and input validation

**Mock Jira:** HPXWC-2451

## Summary
This change introduces a discount calculator for product prices.

## Acceptance criteria
1. Calculate the discount correctly.
2. Accept discount percentages from 0 through 100 inclusive.
3. Reject negative prices.
4. Preserve the original product price when discount is 0%.
5. A 100% discount produces a final price of zero.

## QA request
Review changed code against the acceptance criteria and inspect the supplied simulated pipeline and artifact evidence.

This is a fictional training PR. Jira, pipeline and artifact evidence are stored as mock files in `mock-qa/`.
