# Education ERP (SaaS): Certificates, Promotion, Retake, Attendance, and Fee Collection Test Report

**Date:** 5 December 2026
**Prepared by:** [Tester name]
**Platform:** Education ERP (SaaS)
**Testing type:** Functional and end-to-end workflow testing

## Table of Contents
- [1. Overview](#1-overview)
- [2. Test Summary](#2-test-summary)
- [3. Test Results](#3-test-results)
- [4. Issues Found](#4-issues-found)
  - [Bug 1: "Active employee profile not found." in the Teacher Panel](#bug-1-active-employee-profile-not-found-in-the-teacher-panel)
  - [Bug 2: Remaining Balance Cannot Be Collected After a Partial Payment](#bug-2-remaining-balance-cannot-be-collected-after-a-partial-payment)
- [5. Observations](#5-observations)
- [6. Recommendations and Next Steps](#6-recommendations-and-next-steps)
- [7. Retest Checklist](#7-retest-checklist)
- [8. Conclusion](#8-conclusion)

---

## 1. Overview

Testing of the **Education ERP** platform continued today. The work covered the **end of the academic cycle** (certificates, transcripts, promotion, and retakes), the **teacher's daily attendance**, and the **fee collection** process.

| Item | Details |
|------|---------|
| Platform | [Platform name and version] |
| Environment | [Test / Staging] |
| Roles used | Admin panel, Teacher account |
| Browser and version | [ ] |

**Objectives**
1. Verify **certificates and transcripts** for passed students.
2. Verify **promotion** to the next class, and the **retake and improvement** process for failed students.
3. Verify the **teacher's daily attendance**.
4. Verify **monthly invoice generation** and **payment collection**.
5. Record the **problems** found.

---

## 2. Test Summary

| Result | Count |
|--------|-------|
| Areas tested successfully | **5** |
| Bugs found | **2** |

| Bug | Title | Area | Suggested severity |
|-----|-------|------|--------------------|
| **Bug 1** | The teacher panel shows **"Active employee profile not found."** even though the employee profile is linked, the campus is assigned, and the leave entitlements are set. The **EmployeePortal** endpoints return **404 Not Found** | Employee Portal (teacher panel) | **High** |
| **Bug 2** | After a **partial payment**, the **remaining balance cannot be collected**. The **"Collect cash"** button is active, but submitting shows **"A paid student invoice is immutable"** | Fees & Accounts, Student Ledger & Cash Collection | **High** |

**Severity guide:** **High** = blocks an important task. **Medium** = the feature works but usability is affected. **Low** = a minor cosmetic problem.

---

## 3. Test Results

| # | Area | What was verified | Result |
|---|------|-------------------|--------|
| 1 | **Certificates and Transcripts** | Generating certificates and transcripts for passed students | **Pass** |
| 2 | **Promotion** | Promoting a passed student from Class 2 to Class 3 | **Pass** |
| 3 | **Retake & Improvement** | Retake assessment and eligibility of failed students | **Pass** |
| 4 | **Teacher Attendance** | Taking daily attendance as a teacher | **Pass** |
| 5 | **Fee Collection** | Generating monthly invoices and receiving payment | **Pass** |

### 3.1 Certificates and Transcripts

| Item | Details |
|------|---------|
| Pages | **Certificate Issue Register** and **Transcript Issue Register** |
| Tested | Generating **certificates** and **transcripts** for **passed students** |
| Result | **Pass.** Both are generated correctly, and the feature works as expected |

### 3.2 Promotion from Class 2 to Class 3

| Item | Details |
|------|---------|
| Tested | Promoting a **passed student** from **Class 2** to **Class 3** |
| Result | **Pass.** The promotion was completed successfully |
| Note | When the **session ends**, the option to **update the Subject Completion Register** becomes available |

### 3.3 Retake & Improvement

| Item | Details |
|------|---------|
| Tested | The **Retake & Improvement** feature for **failed students** |
| Verified | It correctly **loads the retake assessment**, and it **checks each student's eligibility** using the **previous credit-based result** and the **rules** |
| Result | **Pass** |

### 3.4 Teacher Attendance

| Item | Details |
|------|---------|
| Login | A **teacher's account** |
| Page | **Attendance & Classes > Attendance Register** |
| Tested | Taking the students' **daily attendance** (**Present / Absent**) |
| Result | **Pass.** It works correctly |

### 3.5 Fee Collection

| Item | Details |
|------|---------|
| Pages | **Fees & Accounts > Generate Monthly Invoices**, and **Student Ledger & Cash Collection** |
| Tested | **Generating a student's monthly tuition invoice** and **receiving a payment** |
| Result | **Pass.** Both work correctly |
| Related issue | Collecting the **remaining balance after a partial payment** fails (see [Bug 2](#bug-2-remaining-balance-cannot-be-collected-after-a-partial-payment)) |

### The flow tested

```
Result published
   ├── Passed  ->  Certificate and Transcript  ->  Promotion (Class 2 -> Class 3)
   │                                                 └── Session end: update Subject Completion Register
   └── Failed  ->  Retake & Improvement (retake assessment, eligibility check)

Daily:  Teacher  ->  Attendance Register (Present / Absent)

Fees:   Generate Monthly Invoices  ->  Student Ledger & Cash Collection (receive payment)
```

---

## 4. Issues Found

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
The teacher panel shows the error **"Active employee profile not found."** The backend **EmployeePortal** endpoints (**profile, attendance, balances, requests**) return **404 Not Found**, because they **cannot find an employee record for the current user**.

**Impact**
- The teacher **cannot see the own profile, attendance, leave balances, or requests**, and cannot submit requests.
- The HR self-service part of the teacher panel is **unusable**.

**Possible causes (to be confirmed)**

| # | Possible cause | How to check |
|---|----------------|--------------|
| 1 | The portal looks up the employee by a **different key** than the one used when the link was saved (for example the **user ID**, **email**, or **employee ID**) | Compare the lookup in the code with the link saved in the database |
| 2 | The employee record is **not "active"** according to the portal's rule (for example the **status**, a **joining or effective date**, or an **active flag**) | Check the employee's status and dates |
| 3 | The **tenant or campus** of the employee record does not match the **tenant or campus of the logged-in user** | Compare `TenantId` and the campus of the user and the employee |
| 4 | The employee record is **marked deleted** (soft delete) or belongs to an **old user** (the previous teacher was set to **Left** and a **new user was invited**) | Check the delete flag and the `UserId` stored on the employee |
| 5 | The link is saved in **one place** (for example the admin screen), while the portal reads **another** | Check which table or column each side uses |

**Investigation checklist**
- In the **Network tab**, open the failing **EmployeePortal** request and copy the **URL, token details, status, and response body**.
- Check the database for the **link between the user and the employee** (illustrative query, adjust the names):

```sql
SELECT
    u.Id            AS UserId,
    u.Email,
    u.TenantId      AS UserTenant,
    e.Id            AS EmployeeId,
    e.UserId        AS EmployeeUserId,
    e.TenantId      AS EmployeeTenant,
    e.Status,
    e.IsDelete
FROM Users u
LEFT JOIN Employees e ON e.UserId = u.Id
WHERE u.Email = 'teacher@example.com';
```

If `EmployeeId` is `NULL`, the link was not saved. If it exists, compare the **status, tenant, and delete flag** with the portal's rule.

**Suggested fix**
- Make the **portal lookup use the same key and the same "active" rule** as the admin link.
- Return a **clear, helpful message** and an appropriate response when no profile exists, and explain what to do (for example "Contact HR to link your profile").

**Note:** the same teacher account can take attendance in **Attendance & Classes** (test 4). The failure is in the **Employee Portal** (HR self-service) endpoints. It continues the pattern of **user account and profile linking** problems seen earlier.

**Evidence:** [Screenshot of the error, and the Network tab request and response]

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

**Impact**
- A student who paid **part** of an invoice **cannot pay the rest**, so the invoice **stays outstanding**.
- **Fee collection and the student ledger** are blocked for partial payments, which affects the **accounts and income reports**.

**Possible causes (to be confirmed)**

| # | Possible cause | Explanation |
|---|----------------|-------------|
| 1 | The invoice is marked **"Paid"** (or locked) **after the first payment**, even though only **part** was paid | The "paid invoice is immutable" rule then blocks every later payment |
| 2 | The **immutability rule** checks whether **any payment exists**, instead of checking whether the invoice is **fully paid** | A partial payment triggers the lock |
| 3 | **Front end and backend disagree**: the button is enabled because **Outstanding > 0**, while the backend checks the **status** | The user sees an active button, but the backend rejects the request |

**Intended status flow of an invoice**

```
Unpaid  ->  Partially Paid  ->  Paid (immutable)
              ^
              |  more payments are allowed here, until the balance is zero
```

| Status | Payments allowed? | Invoice editable? |
|--------|-------------------|-------------------|
| **Unpaid** | Yes | Yes (per the rules) |
| **Partially Paid** | **Yes** | Locked (the amount) |
| **Paid** | **No** (nothing is left to pay) | **No** (immutable) |

**Investigation checklist**
- Check the invoice's **status**, **paid amount**, and **outstanding amount** after the partial payment (illustrative query, adjust the names):

```sql
SELECT
    Id,
    InvoiceNo,
    TotalAmount,
    PaidAmount,
    TotalAmount - PaidAmount AS Outstanding,
    Status
FROM StudentInvoices
WHERE Id = 0;        -- the invoice id
```

- In the **Network tab**, copy the **failing payment request** and the **response** (status code and message).
- Find the code that throws **"A paid student invoice is immutable"** and check the **condition** it uses.

**Suggested fix**
- Set the status to **Partially Paid** after a partial payment, and to **Paid** only when the **outstanding amount is zero**.
- Apply the **immutability rule only to fully paid invoices** (and keep the **amount fields** locked for partially paid ones), while still **allowing new payments**.
- Keep the **button state and the backend rule consistent**: the button should be enabled only when the backend would accept the payment.

**Evidence:** [Screenshot of the active button and the error, the invoice details, and the Network tab request and response]

---

## 5. Observations

| # | Observation | Comment |
|---|-------------|---------|
| 1 | The **Subject Completion Register** update becomes available **when the session ends** | Confirm the exact **session end** step, and test the register update after it |
| 2 | **Retake & Improvement** checks eligibility from **previous credit-based results and rules** | The rules should be **documented** for the institutes |
| 3 | The **teacher account** works for **Attendance Register**, but the **Employee Portal** fails (Bug 1) | The problem is limited to the **HR self-service** part |
| 4 | Both bugs involve a **state or link that the UI shows as correct, while the backend disagrees** | Bug 1: the account shows **Linked**, but the portal cannot find the profile. Bug 2: the button shows **active**, but the backend rejects the payment |
| 5 | Error messages **"Active employee profile not found."** and **"A paid student invoice is immutable"** are **technical** | Clearer messages that **explain what to do** would help users |

---

## 6. Recommendations and Next Steps

| # | Action | Related | Priority |
|---|--------|---------|----------|
| 1 | **Report Bug 1** with the Network tab details and the user and employee link data | Bug 1 | High |
| 2 | **Report Bug 2** with the invoice status, the payment request, and the response | Bug 2 | High |
| 3 | Ask the backend team to **review the invoice status flow** (**Unpaid, Partially Paid, Paid**) and the immutability rule | Bug 2 | High |
| 4 | Ask the backend team to **review the Employee Portal lookup** (key, active rule, tenant, and campus) | Bug 1 | High |
| 5 | After the fixes, **retest** both bugs | Bugs 1 and 2 | High |
| 6 | **Test the end of the session**: the **Subject Completion Register** update, and the next academic cycle | Observation 1 | Medium |
| 7 | Test the **Student and Guardian portals** and the **Accountant** role | Remaining roles | Normal |
| 8 | Test **full payment, multiple partial payments, and overpayment** after the fix | Bug 2 | Medium |

---

## 7. Retest Checklist

| Check | Result |
|-------|--------|
| **Bug 1:** the teacher panel loads the **profile** without the "Active employee profile not found." error | [ ] |
| **Bug 1:** **attendance, balances, and requests** open in the Employee Portal | [ ] |
| **Bug 1:** the endpoints no longer return **404** for a linked and active employee | [ ] |
| **Bug 1:** a teacher **without** a profile gets a **clear message** | [ ] |
| **Bug 2:** after a **partial payment**, the invoice status is **Partially Paid** | [ ] |
| **Bug 2:** the **remaining balance** can be collected | [ ] |
| **Bug 2:** the outstanding balance **decreases correctly** | [ ] |
| **Bug 2:** the invoice becomes **Paid** at zero balance, and further payment is **blocked** with a clear message | [ ] |
| **Bug 2:** the **Student Ledger** shows every payment | [ ] |
| The five tested areas **still work** (regression) | [ ] |

---

## 8. Conclusion

- **Five areas passed**: **certificates and transcripts** for passed students, **promotion** from Class 2 to Class 3 (and the **Subject Completion Register** update at the end of the session), **Retake & Improvement** for failed students, the teacher's **daily attendance**, and **monthly invoices with payment collection**.
- **Two bugs** were found:
  1. **BUG-01:** the teacher panel shows **"Active employee profile not found."** even after the profile is linked, the campus is assigned, and the leave entitlements are set. The **EmployeePortal** endpoints (profile, attendance, balances, requests) return **404 Not Found**.
  2. **BUG-02:** after a **partial payment**, the **remaining balance cannot be collected**. The **"Collect cash"** button is active, but the payment is rejected with **"A paid student invoice is immutable"**.
- Both bugs are **High** priority. They should be **reported**, **fixed**, and **retested**, and the platform should be tested further for the **remaining roles** and the **end of the session**.