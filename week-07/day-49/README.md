# Education ERP (SaaS): Module Testing Report and Issue Log

**Date:** 1 December 2026

## Table of Contents
- [1. Test Summary](#1-test-summary)
- [2. Modules Tested and Results](#2-modules-tested-and-results)
- [3. Issues Found](#3-issues-found)
  - [Issue 1: Fee Heads "Configure" Opens an Endless Preview](#issue-1-fee-heads-configure-opens-an-endless-preview)
  - [Issue 2: "Unable to validate onboarding status right now" on Save Period](#issue-2-unable-to-validate-onboarding-status-right-now-on-save-period)
  - [Issue 3: Header Layout Breaks at Tablet and Desktop Sizes](#issue-3-header-layout-breaks-at-tablet-and-desktop-sizes)
- [4. Conclusion](#4-conclusion)

---

## 1. Test Summary

| Result | Count |
|--------|-------|
| Modules tested successfully | **5** |
| Issues found | **3** |

---

## 2. Modules Tested and Results

| # | Module | Function tested | Result |
|---|--------|-----------------|--------|
| 1 | **Attendance & Classes** | Taking attendance | **Pass**: attendance can be taken |
| 2 | **Exams & Results** | Marks entry | **Pass**: marks can be entered |
| 3 | **Fees & Accounts** | Setup and invoicing | **Pass**: setup and invoices can be done |
| 4 | **Audit & Reporting** | Audit Logs | **Pass**: Audit Logs work correctly |
| 5 | **Communication & Documents** | Notices, circulars, and documents | **Pass**: notices, circulars, and documents can be created and sent |


---

## 3. Issues Found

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

---

## 4. Conclusion

- **Five modules passed** their tests: **Attendance & Classes**, **Exams & Results**, **Fees & Accounts** (setup and invoices), **Audit & Reporting** (Audit Logs), and **Communication & Documents**.
- **Three issues** were found:
  1. **Fee heads "Configure (1)"** loads a live preview (iframe) in an **infinite loop** instead of the configuration form.
  2. **Save period** in **Institution COA & Periods** fails with **"Unable to validate onboarding status right now"**.
  3. The **Header** layout **breaks at Tablet and Desktop** sizes because of the **`display: flex`** styling.