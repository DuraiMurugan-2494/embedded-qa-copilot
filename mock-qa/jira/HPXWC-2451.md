# [SIMULATED JIRA] HPXWC-2451 — Fix discount calculation

**Issue type:** Story  
**Component:** Product Pricing

## User story
As a shopper, I want discounts calculated accurately so that the final product price is correct.

## Acceptance criteria
1. Discount amount = `price * percentage / 100`.
2. Discount percentage must be between 0 and 100 inclusive.
3. Negative prices must be rejected.
4. A 0% discount preserves the original price.
5. A 100% discount produces a final price of zero.

## Clarifications required
- Currency rounding/decimal precision is unspecified.
- Invalid-input error contract (exception vs validation result) is unspecified.

This is simulated Jira content, not a real Jira Cloud issue.
