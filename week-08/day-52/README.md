# Education ERP (SaaS): Certificates, Promotion, Retake, Attendance, and Fee Collection Test Report

**Date:** 5 December 2026

## Table of Contents
- [1. Test Summary](#1-test-summary)
- [2. Test Results](#2-test-results)
- [3. Issues Found](#3-issues-found)
  - [Bug 1: "Active employee profile not found." in the Teacher Panel](#bug-1-active-employee-profile-not-found-in-the-teacher-panel)
  - [Bug 2: Remaining Balance Cannot Be Collected After a Partial Payment](#bug-2-remaining-balance-cannot-be-collected-after-a-partial-payment)
- [4. Conclusion](#4-conclusion)

---

## 1. Test Summary

| Result | Count |
|--------|-------|
| Areas tested successfully | **5** |
| Bugs found | **2** |

| Bug | Title | Area | Suggested severity |
|-----|-------|------|--------------------|
| **Bug 1** | The teacher panel shows **"Active employee profile not found."** even though the employee profile is linked, the campus is assigned, and the leave entitlements are set. The **EmployeePortal** endpoints return **404 Not Found** | Employee Portal (teacher panel) | **High** |
| **Bug 2** | After a **partial payment**, the **remaining balance cannot be collected**. The **"Collect cash"** button is active, but submitting shows **"A paid student invoice is immutable"** | Fees & Accounts, Student Ledger & Cash Collection | **High** |

---

## 2. Test Results

| # | Area | What was verified | Result |
|---|------|-------------------|--------|
| 1 | **Certificates and Transcripts** | Generating certificates and transcripts for passed students | **Pass** |
| 2 | **Promotion** | Promoting a passed student from Class 2 to Class 3 | **Pass** |
| 3 | **Retake & Improvement** | Retake assessment and eligibility of failed students | **Pass** |
| 4 | **Teacher Attendance** | Taking daily attendance as a teacher | **Pass** |
| 5 | **Fee Collection** | Generating monthly invoices and receiving payment | **Pass** |

### 2.1 Certificates and Transcripts

| Item | Details |
|------|---------|
| Pages | **Certificate Issue Register** and **Transcript Issue Register** |
| Tested | Generating **certificates** and **transcripts** for **passed students** |
| Result | **Pass.** Both are generated correctly, and the feature works as expected |

### 2.2 Promotion from Class 2 to Class 3

| Item | Details |
|------|---------|
| Tested | Promoting a **passed student** from **Class 2** to **Class 3** |
| Result | **Pass.** The promotion was completed successfully |
| Note | When the **session ends**, the option to **update the Subject Completion Register** becomes available |

### 2.3 Retake & Improvement

| Item | Details |
|------|---------|
| Tested | The **Retake & Improvement** feature for **failed students** |
| Verified | It correctly **loads the retake assessment**, and it **checks each student's eligibility** using the **previous credit-based result** and the **rules** |
| Result | **Pass** |

### 2.4 Teacher Attendance

| Item | Details |
|------|---------|
| Login | A **teacher's account** |
| Page | **Attendance & Classes > Attendance Register** |
| Tested | Taking the students' **daily attendance** (**Present / Absent**) |
| Result | **Pass.** It works correctly |

### 2.5 Fee Collection

| Item | Details |
|------|---------|
| Pages | **Fees & Accounts > Generate Monthly Invoices**, and **Student Ledger & Cash Collection** |
| Tested | **Generating a student's monthly tuition invoice** and **receiving a payment** |
| Result | **Pass.** Both work correctly |
| Related issue | Collecting the **remaining balance after a partial payment** fails (see [Bug 2](#bug-2-remaining-balance-cannot-be-collected-after-a-partial-payment)) |

---

## 3. Issues Found

### Bug 1: "Active employee profile not found." in the Teacher Panel

| Field | Details |
|-------|---------|
| **ID** | BUG-01 |
| **Title** | The **teacher panel** shows **"Active employee profile not found."** although the employee profile is **linked** (Account: Linked), the **campus is assigned**, and the **leave entitlements** are set |
| **Module** | **Employee Portal** (teacher panel), HR self-service |
| **Suggested severity** | **High** (the teacher cannot use the Employee Portal) |
| **Type** | Functional / Backend / Data linking |

**Steps to reproduce**
1. In the **admin panel**, open the teacher's employee record.
2. **Link the employee profile to the teacher's user account** (the account status shows **Linked**).
3. **Assign the campus**.
4. **Set the leave entitlements** (**Leave Entitlements**).
5. **Log in to the teacher panel** with the teacher's account.
6. Open the **Employee Portal** pages (profile, attendance, balances, requests).

**Expected result**
The teacher sees the **own employee profile**, **attendance**, **leave balances**, and **requests**.

**Actual result**
The teacher panel shows the error **"Active employee profile not found."** The backend **EmployeePortal** endpoints (**profile, attendance, balances, requests**) return **404 Not Found**, because they **cannot find an employee record for the current users**.

---

### Bug 2: Remaining Balance Cannot Be Collected After a Partial Payment

| Field | Details |
|-------|---------|
| **ID** | BUG-02 |
| **Title** | After a **partial payment**, the invoice still has an **outstanding** balance, but the **remaining amount cannot be collected**. The **"Collect cash"** button looks active, but submitting the payment shows **"A paid student invoice is immutable"** |
| **Module** | **Fees & Accounts > Student Ledger & Cash Collection** |
| **Suggested severity** | **High** (outstanding fees cannot be collected) |
| **Type** | Functional / Business rule |

**Steps to reproduce**
1. Open **Fees & Accounts > Student Ledger & Cash Collection**.
2. Select a student's invoice with a **total amount** (for example 1000).
3. **Collect a partial payment** (for example 400).
4. Check that the invoice shows an **outstanding balance** (600).
5. Click **Collect cash** and **submit** a payment for the remaining amount.

**Expected result**
The remaining payment is **accepted**, the **outstanding balance decreases**, and the invoice becomes **Paid** when the balance reaches zero.

**Actual result**
The **"Collect cash"** button is **active**, but when the payment is submitted the system shows **"A paid student invoice is immutable"** and **blocks the payment**. The outstanding balance **cannot be collected**.

---

## 4. Conclusion

- **Five areas passed**: **certificates and transcripts** for passed students, **promotion** from Class 2 to Class 3 (and the **Subject Completion Register** update at the end of the session), **Retake & Improvement** for failed students, the teacher's **daily attendance**, and **monthly invoices with payment collection**.
- **Two bugs** were found:
  1. **BUG-01:** the teacher panel shows **"Active employee profile not found."** even after the profile is linked, the campus is assigned, and the leave entitlements are set. The **EmployeePortal** endpoints (profile, attendance, balances, requests) return **404 Not Found**.
  2. **BUG-02:** after a **partial payment**, the **remaining balance cannot be collected**. The **"Collect cash"** button is active, but the payment is rejected with **"A paid student invoice is immutable"**.
- Both bugs are **High** priority. They should be **reported**, **fixed**, and **retested**, and the platform should be tested further for the **remaining roles** and the **end of the session**.