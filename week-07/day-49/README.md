# Education ERP: Module Testing Report and Issue Log

**Date:** 1 December 2026
**Prepared by:** [Tester name]
**Platform:** Education ERP (SaaS)
**Testing type:** Functional testing and UI inspection

## Table of Contents
- [1. Overview](#1-overview)
- [2. Test Summary](#2-test-summary)
- [3. Modules Tested and Results](#3-modules-tested-and-results)
- [4. Issues Found](#4-issues-found)
  - [Issue 1: Fee Heads "Configure" Opens an Endless Preview](#issue-1-fee-heads-configure-opens-an-endless-preview)
  - [Issue 2: "Unable to validate onboarding status right now" on Save Period](#issue-2-unable-to-validate-onboarding-status-right-now-on-save-period)
  - [Issue 3: Header Layout Breaks at Tablet and Desktop Sizes](#issue-3-header-layout-breaks-at-tablet-and-desktop-sizes)
- [5. Possible Relationship Between the Issues](#5-possible-relationship-between-the-issues)
- [6. Recommendations and Next Steps](#6-recommendations-and-next-steps)
- [7. Retest Checklist](#7-retest-checklist)
- [8. Conclusion](#8-conclusion)

---

## 1. Overview

Testing of the **Education ERP** platform continued today, covering the main operational modules and a visual inspection of the interface in the browser.

| Item | Details |
|------|---------|
| Platform | [Platform name and version] |
| Environment | [Test / Staging / Production] |
| Role used | [TenantAdmin / Teacher / Student] |
| Browser and version | [For example Chrome, version] |
| Operating system | [ ] |
| Screen sizes inspected | Tablet and Desktop (browser Inspect tool) |

**Objective:** verify that the core modules work end to end, and record the problems found.

---

## 2. Test Summary

| Result | Count |
|--------|-------|
| Modules tested successfully | **5** |
| Issues found | **3** |

| Issue | Title | Area | Suggested severity |
|-------|-------|------|--------------------|
| 1 | Fee heads "Configure" opens a live preview that loops endlessly | Smart Institution Setup | **High** |
| 2 | "Unable to validate onboarding status right now" error when saving an accounting period | Fees & Accounts, Institution COA & Periods | **High** |
| 3 | Header layout breaks at Tablet and Desktop screen sizes | UI / Responsive layout | **Medium** |

**Severity guide:** **High** = blocks an important task. **Medium** = the feature works, but the quality or usability is affected. **Low** = a minor cosmetic problem.

---

## 3. Modules Tested and Results

| # | Module | Function tested | Result |
|---|--------|-----------------|--------|
| 1 | **Attendance & Classes** | Taking attendance | **Pass**: attendance can be taken |
| 2 | **Exams & Results** | Marks entry | **Pass**: marks can be entered |
| 3 | **Fees & Accounts** | Setup and invoicing | **Pass**: setup and invoices can be done |
| 4 | **Audit & Reporting** | Audit Logs | **Pass**: Audit Logs work correctly |
| 5 | **Communication & Documents** | Notices, circulars, and documents | **Pass**: notices, circulars, and documents can be created and sent |

**Notes**
- The modules above work for their main flows.
- Two parts of the setup and accounting area did not work as expected (Issues 1 and 2), and the header layout has a display problem (Issue 3).

---

## 4. Issues Found

### Issue 1: Fee Heads "Configure" Opens an Endless Preview

| Field | Details |
|-------|---------|
| **ID** | ISSUE-01 |
| **Title** | Clicking **Configure (1)** for **Fee heads** loads a live preview (iframe) instead of the configuration form, and the same setup warning keeps repeating |
| **Module** | Smart Institution Setup |
| **Suggested severity** | **High** (the fee heads cannot be configured) |
| **Type** | Functional / Navigation |

**Steps to reproduce**
1. Open **Smart Institution Setup**.
2. Find **Fee heads** and click the **Configure (1)** button.
3. Observe what loads.

**Expected result**
The **main configuration form** for fee heads opens, so the fee heads can be configured.

**Actual result**
The configuration form does **not** open. A **live preview (iframe)** loads instead, and inside it the **same setup warning appears again and again**, forming an **infinite loop**.

**Impact**
- Fee heads **cannot be configured** from the setup screen.
- The setup stays incomplete, and the user sees the warning repeatedly with no way forward.

**Possible cause (to be confirmed)**
- The **Configure** button points to the wrong route or component, and loads the page **preview** instead of the **form**.
- The preview page **checks the setup status** and **redirects back** to the same warning, because the setup is not complete, which creates a **redirect loop**.

**Suggested fix**
- Make **Configure** open the **configuration form** directly.
- Do not show the setup warning or the redirect **inside the preview**, and add a **guard** so that the page cannot redirect to itself repeatedly.

**Evidence:** [Screenshot or screen recording]

---

### Issue 2: "Unable to validate onboarding status right now" on Save Period

| Field | Details |
|-------|---------|
| **ID** | ISSUE-02 |
| **Title** | Saving an accounting period shows the error **"Unable to validate onboarding status right now"** |
| **Module** | Fees & Accounts, **Institution COA & Periods** |
| **Suggested severity** | **High** (an accounting period cannot be saved) |
| **Type** | Functional / Validation |

**Steps to reproduce**
1. Open **Fees & Accounts**.
2. Open **Institution COA & Periods**.
3. Enter the accounting period details.
4. Click **Save period**.

**Expected result**
The accounting period is **saved** successfully.

**Actual result**
The period is **not saved**, and the system shows the error: **"Unable to validate onboarding status right now"**.

**Impact**
- The **accounting period cannot be created**, so accounting work that depends on a period is **blocked**.

**Possible cause (to be confirmed)**
- The save action first **checks the onboarding status**, and that **check fails** (a service or API error), or it returns that the onboarding is **not complete**.
- The onboarding may be **incomplete** because a required setup step is unfinished (see [Issue 1](#issue-1-fee-heads-configure-opens-an-endless-preview)).

**Suggested fix**
- Check the **request and response** of the onboarding status validation (browser **Network** tab and server logs) to find the exact failure.
- Show a **clear message** that says **which setup step** is missing, instead of a generic error.

**Evidence:** [Screenshot, and the failing request and response from the Network tab]

---

### Issue 3: Header Layout Breaks at Tablet and Desktop Sizes

| Field | Details |
|-------|---------|
| **ID** | ISSUE-03 |
| **Title** | The **Header** layout breaks at **Tablet** and **Desktop** screen sizes because of the use of `display: flex` |
| **Module** | User interface (header) |
| **Suggested severity** | **Medium** (the software works, but the layout is broken) |
| **Type** | UI / Responsive design |

**Steps to reproduce**
1. Open the software in the browser.
2. Open the browser **Inspect** tool and switch to **responsive (device) mode**.
3. Set the screen size to **Tablet**, then to **Desktop** sizes.
4. Look at the **Header** area.

**Expected result**
The header **adapts** to each screen size, and its items stay **aligned and visible**.

**Actual result**
At **Tablet** and **Desktop** sizes, the **header layout breaks**. The problem is linked to the **`display: flex`** styling used in the header.

**Impact**
- The header looks **broken** and may be **hard to use**, which gives a poor impression of the product.

**Possible cause (to be confirmed)**
- The header's **flex container** has items that **cannot shrink or wrap** (for example fixed widths, no `flex-wrap`, or `white-space: nowrap`), so they **overflow or overlap**.
- **Missing or incorrect responsive rules** (media queries) for the tablet and desktop breakpoints.
- Conflicting **alignment or spacing** properties (`justify-content`, `align-items`, margins).

**Suggested fix (illustrative, adapt to the real class names)**
```css
.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;          /* let items wrap instead of overflowing */
  gap: 12px;
}

.header__item {
  min-width: 0;             /* allow the item to shrink */
  flex: 0 1 auto;
}

@media (max-width: 1024px) {
  .header {
    /* adjust for tablet: for example stack or reduce the spacing */
  }
}
```

**Also check:** the screen widths where the problem starts (for example 768 px, 1024 px, 1280 px), and whether it happens in **other browsers**.

**Evidence:** [Screenshots at the Tablet and Desktop sizes, with the screen width]

---

## 5. Possible Relationship Between the Issues

| Issue | Possible link |
|-------|---------------|
| **Issue 1** and **Issue 2** | The **Fee heads** setup cannot be completed (Issue 1), so the **onboarding may stay incomplete**. The **period save** then fails at the **onboarding validation** (Issue 2) |
| **Issue 3** | Independent. It is a **layout** problem in the header |

> This link is a **hypothesis**. It should be **confirmed** by completing the Fee heads setup (for example through another route, or after a fix) and then saving the accounting period again.

---

## 6. Recommendations and Next Steps

| # | Action | Related issue | Priority |
|---|--------|---------------|----------|
| 1 | Fix the **Configure (1)** button so that it opens the **configuration form**, and remove the redirect loop | Issue 1 | High |
| 2 | Investigate the **onboarding status validation** error on **Save period** (check the Network tab and server logs) | Issue 2 | High |
| 3 | Show a **specific message** about the missing setup step, instead of the generic error | Issue 2 | Medium |
| 4 | Fix the **header flex layout** for Tablet and Desktop (wrapping, shrinking, breakpoints) | Issue 3 | Medium |
| 5 | **Report the issues** to the development team with screenshots and steps | All | High |
| 6 | **Retest** after the fixes | All | High |
| 7 | Continue testing the **remaining modules** and roles | | Normal |

---

## 7. Retest Checklist

| Check | Result |
|-------|--------|
| **Fee heads:** **Configure (1)** opens the configuration form | [ ] |
| **Fee heads:** no endless preview or repeated warning | [ ] |
| **Fee heads:** the configuration can be saved | [ ] |
| **Accounting period:** **Save period** works without the onboarding error | [ ] |
| **Accounting period:** the saved period appears in the list | [ ] |
| **Header:** the layout is correct at **Tablet** size | [ ] |
| **Header:** the layout is correct at **Desktop** size | [ ] |
| **Header:** no problem in **other browsers** | [ ] |
| The five tested modules **still work** after the fixes (regression check) | [ ] |

---

## 8. Conclusion

- **Five modules passed** their tests: **Attendance & Classes**, **Exams & Results**, **Fees & Accounts** (setup and invoices), **Audit & Reporting** (Audit Logs), and **Communication & Documents**.
- **Three issues** were found:
  1. **Fee heads "Configure (1)"** loads a live preview (iframe) in an **infinite loop** instead of the configuration form.
  2. **Save period** in **Institution COA & Periods** fails with **"Unable to validate onboarding status right now"**.
  3. The **Header** layout **breaks at Tablet and Desktop** sizes because of the **`display: flex`** styling.
- Issues **1 and 2 may be connected** through an incomplete onboarding setup, and this should be confirmed.
- The next step is to **report the issues**, **retest after the fixes**, and **continue testing** the remaining modules.