# Education ERP (SaaS): Tenant Isolation, Access Control, Validation, and Campus Operations Test Report

**Date:** 6 December 2026
**Prepared by:** [Tester name]
**Platform:** Education ERP (SaaS)
**Testing type:** Security, validation, and functional testing

## Table of Contents
- [1. Overview](#1-overview)
- [2. Test Summary](#2-test-summary)
- [3. Test Results](#3-test-results)
- [4. Issue Found](#4-issue-found)
  - [Bug 1: Library "Configure (1)" and "Full Settings" Lead to a 404 Page](#bug-1-library-configure-1-and-full-settings-lead-to-a-404-page)
- [5. Observations](#5-observations)
- [6. Recommendations and Next Steps](#6-recommendations-and-next-steps)
- [7. Retest Checklist](#7-retest-checklist)
- [8. Conclusion](#8-conclusion)

---

## 1. Overview

Testing of the **Education ERP** platform continued today. The focus was on **security** (tenant isolation and access control), **input validation**, and the **campus operations** modules.

| Item | Details |
|------|---------|
| Platform | [Platform name and version] |
| Environment | [Test / Staging] |
| Roles used | TenantAdmin, Student, Teacher |
| Browser and version | [ ] |

**Objectives**
1. Verify that **one institution cannot see another institution's data** (tenant isolation).
2. Verify that **users cannot open pages that their role is not allowed to use**.
3. Verify the **Transport & Hostel** module.
4. Verify **validation** of invalid values and empty required fields.
5. Record the **problems** found.

---

## 2. Test Summary

| Result | Count |
|--------|-------|
| Areas tested successfully | **5** |
| Bugs found | **1** |

| Bug | Title | Area | Suggested severity |
|-----|-------|------|--------------------|
| **Bug 1** | In **Smart Institution Setup**, the **Library** buttons **Configure (1)** and **Full Settings** open a **404 Page not found** (`/LibraryBranches/Index`) instead of the campus library branch configuration page | Institution & Settings > Smart Institution Setup > Library | **Medium** |

**Severity guide:** **High** = blocks an important task. **Medium** = a feature or setup page is unusable, but the rest of the platform works. **Low** = a minor cosmetic problem.

---

## 3. Test Results

| # | Test | Area | Result |
|---|------|------|--------|
| 1 | **Tenant Isolation** | Security | **Pass** |
| 2 | **URL Manipulation** (access control check) | Security | **Pass** |
| 3 | **Transport & Hostel** (Campus Operations) | Functional | **Pass** |
| 4 | **Invalid Data Input** | Validation | **Pass** |
| 5 | **Empty Required Fields** | Validation | **Pass** |

### 3.1 Tenant Isolation

| Item | Details |
|------|---------|
| **Goal** | Make sure **one institution's data is never visible to another institution** |
| **Method** | A **completely separate school or institution** was created with a **new email address** |
| **Checked** | In the new institution: **students**, **teachers**, and **fee information** of the **previous school** |
| **Expected** | **None** of the previous school's data appears |
| **Result** | **Pass.** No student, teacher, or fee data of the previous school is visible. No problem found |

**Why it matters:** the platform is **multi-tenant**: many institutions share one application, so a failure here would be a **serious data leak**.

### 3.2 URL Manipulation (Access Control Check)

| Item | Details |
|------|---------|
| **Goal** | Make sure a user **cannot open pages that belong to a higher role** by typing or pasting the URL |
| **Method** | Logged in as a **Student** and as a **Teacher**, then **pasted the URL of an admin page** directly into the browser |
| **Expected** | The system **blocks** the request |
| **Result** | **Pass.** The system blocks the access with **403 Forbidden**, or **redirects to the login page** |

| Logged in as | Pasted | Behavior |
|--------------|--------|----------|
| Student | An **admin page URL** | **Blocked** (403 Forbidden, or redirect to the login page) |
| Teacher | An **admin page URL** | **Blocked** (403 Forbidden, or redirect to the login page) |

> This test checks **access to pages by role** (forced browsing). A complete **IDOR** (insecure direct object reference) check also **changes record IDs** in URLs and API calls. See the [next steps](#6-recommendations-and-next-steps).

### 3.3 Transport & Hostel (Campus Operations)

| Item | Details |
|------|---------|
| **Tested** | **Route setup**, **vehicle information**, and **assigning students** |
| **Result** | **Pass.** The options work correctly |

### 3.4 Invalid Data Input

| Item | Details |
|------|---------|
| **Fields tested** | **Fee collection**, **marks entry**, and **salary** fields |
| **Invalid values** | A **negative number** (for example `-500`) and **letters** (for example `abc`) |
| **Expected** | The value is **rejected** and a **clear validation message** is shown |
| **Result** | **Pass.** The system shows the **correct validation error messages** |

| Field | Value entered | Result |
|-------|---------------|--------|
| Fee collection amount | `-500` | Rejected with a validation message |
| Fee collection amount | `abc` | Rejected with a validation message |
| Marks | `-500` | Rejected with a validation message |
| Marks | `abc` | Rejected with a validation message |
| Salary | `-500` | Rejected with a validation message |
| Salary | `abc` | Rejected with a validation message |

### 3.5 Empty Required Fields

| Item | Details |
|------|---------|
| **Tested** | Submitting forms with the **required fields left empty** |
| **Verified** | The system's **behavior** and its **error handling** |
| **Result** | **Pass.** The required-field check works correctly |

### Summary of the security and validation checks

```
Security      Tenant isolation      ->  one institution cannot see another institution's data
              URL manipulation      ->  a lower role cannot open admin pages (403 or login redirect)

Validation    Invalid input         ->  negative numbers and letters are rejected with a message
              Empty required fields ->  the form is not submitted, and an error is shown
```

---

## 4. Issue Found

### Bug 1: Library "Configure (1)" and "Full Settings" Lead to a 404 Page

| Field | Details |
|-------|---------|
| **ID** | BUG-01 |
| **Title** | In **Smart Institution Setup**, the **Library** buttons **Configure (1)** and **Full Settings** do not open the **campus library branch configuration page**. The system goes to **`/LibraryBranches/Index`** and shows **404 Page not found** |
| **Module** | **Institution & Settings > Smart Institution Setup > Library** section |
| **Suggested severity** | **Medium** (the Library branch setup cannot be reached). It becomes **High** if the institution needs the Library module |
| **Type** | Functional / Navigation / Routing |

**Steps to reproduce**
1. Open **Institution & Settings > Smart Institution Setup**.
2. Go to the **Library** section.
3. Click **Configure (1)**.
4. Go back, and click **Full Settings**.

**Expected result**
The **campus library branch configuration page** opens, and the branches can be configured.

**Actual result**

| Button | What happens |
|--------|--------------|
| **Full Settings** | The browser goes to **`/LibraryBranches/Index`** and shows **404 Page not found** |
| **Configure (1)** | The same **404 error loads inside the page itself**, with a **double header** (the page header and the error page's header appear together) |

**Impact**
- The **Library branches cannot be configured**, so the **Library** setup stays **incomplete**.
- The **double header** and the **404 page inside the page** make the platform look **broken**.

**Possible causes (to be confirmed)**

| # | Possible cause | How to check |
|---|----------------|--------------|
| 1 | The **link points to a route that does not exist**: for example the **`LibraryBranches` page or controller is missing**, **not deployed**, or has a **different name or path** | Check the routes and the controller or page for `LibraryBranches` |
| 2 | The page exists under a **different area or prefix**, so the **link is missing the prefix** | Compare the real route with the link in the button |
| 3 | The **Library module is not enabled** or not available for this institution | Check the module or feature settings |
| 4 | The **link is typed by hand** (hard-coded) instead of being generated from the routes | Review how the button URL is created |

**Why the double header?**
The **Configure** button appears to **load the target page inside the current page** (as an embedded preview). When the target is a **404 page** that has its **own full layout**, the page header and the error page's header **both appear**. This is the **same embedded-preview behavior** seen earlier with the **Fee heads Configure** button, so the **Configure mechanism** may be shared by all sections of Smart Institution Setup.

**Investigation checklist**
- Open the **Network tab**, click the button, and check the **requested URL** and the **404 status**.
- Check that **`/LibraryBranches/Index`** exists in the application (controller or page, route, and area).
- Check the **other sections** of **Smart Institution Setup** (Fee heads, Payroll, and the rest) and their **Configure** and **Full Settings** buttons for the same problem.

**Suggested fix**
- Point the buttons to the **correct existing route**, or **create the missing Library branch page**.
- If the module is **not available**, **disable or hide** the buttons, or show a clear message (for example "Library module is not enabled").
- For the embedded **Configure** view, **do not render the full page layout** for errors, so there is **no double header**. Show a **short, clean error message** instead.
- Generate button links from the **route definitions**, not by typing the URLs by hand.

**Evidence:** [Screenshot of the 404 page and the double header, and the Network tab request]

---

## 5. Observations

| # | Observation | Comment |
|---|-------------|---------|
| 1 | **Tenant isolation** works for the data checked (students, teachers, fees) | Also check **other data** (for example employees, payroll, invoices, documents) and **API-level** access |
| 2 | **Role-based page blocking** works (403 Forbidden or redirect to login) | The platform uses **two behaviors** (403 and a redirect). Check that they are used **consistently** |
| 3 | **Validation** works for negative numbers and letters | Test **other invalid values** too (very large numbers, decimals, special characters, and very long text) |
| 4 | **Bug 1** is in the same area (**Smart Institution Setup > Configure**) as the earlier **Fee heads Configure** issue | The **Configure** and **Full Settings** buttons should be **reviewed as a group** |
| 5 | Missing pages are shown as a raw **404 Page not found** | A **friendly custom error page** would be better |

---

## 6. Recommendations and Next Steps

| # | Action | Related | Priority |
|---|--------|---------|----------|
| 1 | **Report Bug 1** with the URL, the 404 response, and screenshots | Bug 1 | Medium |
| 2 | Ask the team to **check every Configure and Full Settings button** in **Smart Institution Setup** | Bug 1, earlier Configure issue | Medium |
| 3 | After the fix, **retest** the Library buttons | Bug 1 | Medium |
| 4 | Do a full **IDOR check**: while logged in, **change a record ID** in a URL or an API call (another student, another employee, another tenant's record) and confirm the system **returns not found or forbidden** | Security | High |
| 5 | Test **API-level access** in the Network tab or an API tool: call an admin API with a **Student or Teacher token** (expect 403), and **without a token** (expect 401) | Security | High |
| 6 | Extend **validation testing**: boundary values, decimals, very large numbers, special characters, and very long text | Validation | Medium |
| 7 | Test **tenant isolation** for the **remaining modules** | Security | Medium |
| 8 | Test **Transport & Hostel** further (editing and removing routes, vehicles, and assignments, and over-capacity) | Campus Operations | Normal |

---

## 7. Retest Checklist

| Check | Result |
|-------|--------|
| **Bug 1:** **Configure (1)** opens the **Library branch configuration** page | [ ] |
| **Bug 1:** **Full Settings** opens the **Library branch configuration** page (no 404) | [ ] |
| **Bug 1:** no **double header** or error page inside the page | [ ] |
| **Bug 1:** a library branch can be **configured and saved** | [ ] |
| Other **Configure / Full Settings** buttons in **Smart Institution Setup** work | [ ] |
| **Tenant isolation** is still correct (regression) | [ ] |
| **Role-based blocking** is still correct (regression) | [ ] |
| **Validation** messages are still correct (regression) | [ ] |

---

## 8. Conclusion

- **Five areas passed**:
  1. **Tenant Isolation:** a separate institution created with a new email cannot see any student, teacher, or fee data of the previous school.
  2. **URL Manipulation:** with a **Student** or **Teacher** account, pasting an **admin page URL** is **blocked** (403 Forbidden or a redirect to the login page).
  3. **Transport & Hostel:** route setup, vehicle information, and student assignment work correctly.
  4. **Invalid Data Input:** negative numbers (for example `-500`) and letters (for example `abc`) are rejected with correct messages in fee collection, marks entry, and salary fields.
  5. **Empty Required Fields:** the behavior and the error handling are correct.
- **One bug** was found:
  - **BUG-01:** in **Smart Institution Setup > Library**, **Configure (1)** and **Full Settings** lead to **`/LibraryBranches/Index`** with a **404 Page not found** (and **Configure** shows it **inside the page with a double header**).
- The next steps are to **report the bug**, **review all Configure buttons**, **retest after the fix**, and extend the **security checks** (full IDOR and API-level access) and the **validation checks**.