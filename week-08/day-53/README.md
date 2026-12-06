# Education ERP (SaaS): Tenant Isolation, Access Control, Validation, and Campus Operations Test Report

**Date:** 6 December 2026

## Table of Contents
- [1. Test Summary](#1-test-summary)
- [2. Test Results](#2-test-results)
- [3. Issue Found](#3-issue-found)
  - [Bug 1: Library "Configure (1)" and "Full Settings" Lead to a 404 Page](#bug-1-library-configure-1-and-full-settings-lead-to-a-404-page)
- [4. Conclusion](#4-conclusion)

---

## 1. Test Summary

| Result | Count |
|--------|-------|
| Areas tested successfully | **5** |
| Bugs found | **1** |

| Bug | Title | Area | Suggested severity |
|-----|-------|------|--------------------|
| **Bug 1** | In **Smart Institution Setup**, the **Library** buttons **Configure (1)** and **Full Settings** open a **404 Page not found** (`/LibraryBranches/Index`) instead of the campus library branch configuration page | Institution & Settings > Smart Institution Setup > Library | **Medium** |

---

## 2. Test Results

| # | Test | Area | Result |
|---|------|------|--------|
| 1 | **Tenant Isolation** | Security | **Pass** |
| 2 | **URL Manipulation** (access control check) | Security | **Pass** |
| 3 | **Transport & Hostel** (Campus Operations) | Functional | **Pass** |
| 4 | **Invalid Data Input** | Validation | **Pass** |
| 5 | **Empty Required Fields** | Validation | **Pass** |

### 2.1 Tenant Isolation

| Item | Details |
|------|---------|
| **Goal** | Make sure **one institution's data is never visible to another institution** |
| **Method** | A **completely separate school or institution** was created with a **new email address** |
| **Checked** | In the new institution: **students**, **teachers**, and **fee information** of the **previous school** |
| **Expected** | **None** of the previous school's data appears |
| **Result** | **Pass.** No student, teacher, or fee data of the previous school is visible. No problem found |

### 2.2 URL Manipulation (Access Control Check)

| Item | Details |
|------|---------|
| **Goal** | Make sure a user **cannot open pages that belong to a higher role** by typing or pasting the URL |
| **Method** | Logged in as a **Student** and as a **Teacher**, then **pasted the URL of an admin page** directly into the browser |
| **Expected** | The system **blocks** the request |
| **Result** | **Pass.** The system blocks the access with **403 Forbidden**, or **redirects to the login page** |

### 2.3 Transport & Hostel (Campus Operations)

| Item | Details |
|------|---------|
| **Tested** | **Route setup**, **vehicle information**, and **assigning students** |
| **Result** | **Pass.** The options work correctly |

### 2.4 Invalid Data Input

| Item | Details |
|------|---------|
| **Fields tested** | **Fee collection**, **marks entry**, and **salary** fields |
| **Invalid values** | A **negative number** (for example `-500`) and **letters** (for example `abc`) |
| **Expected** | The value is **rejected** and a **clear validation message** is shown |
| **Result** | **Pass.** The system shows the **correct validation error messages** |

### 2.5 Empty Required Fields

| Item | Details |
|------|---------|
| **Tested** | Submitting forms with the **required fields left empty** |
| **Verified** | The system's **behavior** and its **error handling** |
| **Result** | **Pass.** The required-field check works correctly |

---

## 3. Issue Found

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

---

## 4. Conclusion

- **Five areas passed**:
  1. **Tenant Isolation:** a separate institution created with a new email cannot see any student, teacher, or fee data of the previous school.
  2. **URL Manipulation:** with a **Student** or **Teacher** account, pasting an **admin page URL** is **blocked** (403 Forbidden or a redirect to the login page).
  3. **Transport & Hostel:** route setup, vehicle information, and student assignment work correctly.
  4. **Invalid Data Input:** negative numbers (for example `-500`) and letters (for example `abc`) are rejected with correct messages in fee collection, marks entry, and salary fields.
  5. **Empty Required Fields:** the behavior and the error handling are correct.
- **One bug** was found:
  - **BUG-01:** in **Smart Institution Setup > Library**, **Configure (1)** and **Full Settings** lead to **`/LibraryBranches/Index`** with a **404 Page not found** (and **Configure** shows it **inside the page with a double header**).
- The next steps are to **report the bug**, **review all Configure buttons**, **retest after the fix**, and extend the **security checks** (full IDOR and API-level access) and the **validation checks**.