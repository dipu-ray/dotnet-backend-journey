# Education ERP (SaaS): HR, Payroll, and Result Workflow Test Report

**Date:** 3 December 2026
**Prepared by:** [Tester name]
**Platform:** Education ERP (SaaS)
**Testing type:** Functional testing and end-to-end workflow testing

## Table of Contents
- [1. Overview](#1-overview)
- [2. Test Summary](#2-test-summary)
- [3. Module Test Results](#3-module-test-results)
- [4. User and Role Setup](#4-user-and-role-setup)
- [5. End-to-End Workflow: Result and Marksheet](#5-end-to-end-workflow-result-and-marksheet)
- [6. Issues Found](#6-issues-found)
  - [Bug 1: Ledger or Account Cannot Be Saved (400 Bad Request)](#bug-1-ledger-or-account-cannot-be-saved-400-bad-request)
  - [Bug 2: Student Profile Not Linked, Student Dropdown Stuck on "Loading linked students..."](#bug-2-student-profile-not-linked-student-dropdown-stuck-on-loading-linked-students)
- [7. Observations](#7-observations)
- [8. Recommendations and Next Steps](#8-recommendations-and-next-steps)
- [9. Retest Checklist](#9-retest-checklist)
- [10. Conclusion](#10-conclusion)

---

## 1. Overview

Testing of the **Education ERP** platform continued today. The work covered the **HR and Payroll modules**, **user and role setup** from the **TenantAdmin** account, and the **complete workflow to publish a result and print a marksheet**.

| Item | Details |
|------|---------|
| Platform | [Platform name and version] |
| Environment | [Test / Staging] |
| Main role used | **TenantAdmin (Owner)**, then Admin, HR, Accountant, Teacher, and Student accounts |
| Browser and version | [ ] |

**Objectives**
1. Verify that the **HR and Payroll** modules work.
2. Set up **fresh users for every role** and log in with them.
3. Document the **step-by-step process** to produce a **result and a marksheet**.
4. Record the **problems** found.

---

## 2. Test Summary

| Result | Count |
|--------|-------|
| Modules tested successfully | **8** |
| User and role setup | Completed, with **1 observation** |
| Workflow documented | **Result and marksheet (9 steps)** |
| Bugs found | **2** |

| Bug | Title | Area | Suggested severity |
|-----|-------|------|--------------------|
| **Bug 1** | A new ledger or account cannot be saved. The backend returns **400 Bad Request** (`SqlServerRetryingExecutionStrategy` transaction conflict) | Fees & Accounts, Institution COA & Periods | **High** |
| **Bug 2** | The user account is **not linked** to the student profile. The Student dropdown stays on **"Loading linked students..."**, so the student cannot see the result | Student / Guardian Portal | **High** |

**Severity guide:** **High** = blocks an important task. **Medium** = the feature works but usability is affected. **Low** = a minor cosmetic problem.

---

## 3. Module Test Results

| # | Module | What was tested | Result |
|---|--------|-----------------|--------|
| 1 | **HR Master Setup** | Adding **departments, designations, and work shifts** | **Pass** |
| 2 | **Employee Registration & Status** | Registering a **new employee** | **Pass** |
| 3 | **Leave Entitlements** | **Leave types**, each employee's **annual entitlement**, and **audited adjustments** | **Pass** |
| 4 | **Employee Attendance** | Recording **attendance** | **Pass** |
| 5 | **Smart Institution Setup** | Completing the **payroll setup** | **Pass** |
| 6 | **Payroll** | **Monthly payroll run**, **load runs**, and **calculated employee payroll snapshots** | **Pass** |
| 7 | **Bonus Register** | Creating **bonuses**, and viewing them with **filters** | **Pass** |
| 8 | **Employee Loans** | Creating a **new loan or advance** | **Pass** |

**Result:** all eight modules work for their main flows.

---

## 4. User and Role Setup

### What was done

| Step | Action | Result |
|------|--------|--------|
| 1 | From **TenantAdmin**, the **previous teacher and student** accounts were set to **Left** | Done |
| 2 | **New users were invited** with the roles **Admin, HR, Accountant, Teacher, and Student** | Done |
| 3 | **Logged in** with each of the new accounts | Done |

### Registration from the HR & Employee module

| Role | Can be registered from **HR & Employee**? |
|------|-------------------------------------------|
| **Teacher** | **Yes** |
| **Admin** | **No** |
| **HR** | **No** |
| **Accountant** | **No** |
| **Student** | **No** |

**Finding:** from the **HR & Employee** module, **only the Teacher role can be registered**. The other roles (Admin, HR, Accountant, and Student) are **not available** there. They are created through the **invitation** from **TenantAdmin**.

> This may be the **intended design** (the module registers teaching staff, and the other users come through invitations). It should be **confirmed** with the senior engineer. See [Observations](#7-observations).

---

## 5. End-to-End Workflow: Result and Marksheet

This is the **complete sequence** to produce a result and a marksheet, as performed and verified today.

### Workflow at a glance

```
1. Designation and teacher
        ↓
2. Subjects (Subject Offerings)
        ↓
3. Assign teachers to subjects (Class Routines)
        ↓
4. Exam setup (Assessment Setup)
        ↓
5. Marks entry (Teacher)
        ↓
6. Marks submission (Teacher)
        ↓
7. Marks approval (Admin)
        ↓
8. Verify and lock, then Publish results (Admin)
        ↓
9. Print or download result sheets and marksheets
```

### Step-by-step

| # | Step | Where (module and page) | Role | What to do |
|---|------|-------------------------|------|------------|
| **1** | **Create the designation and the teacher** | **HR Master Setup**, then **Employee Registration** | Admin / HR | Create the designation (for example **Assistant Teacher**) in **HR Master Setup**. Then open the **teacher account** from **Employee Registration** |
| **2** | **Add the subjects** | **Academic Management > Subject Offerings** | Admin | Select the **class and session**, and add its subjects (for example **Bangla, English, Math**) |
| **3** | **Assign the teachers** | **Attendance & Classes > Class Routines** | Admin | **Load the batch**, and in the **Assigned teachers** section **assign** each subject to a teacher |
| **4** | **Set up the exam** | **Exams & Results > Assessment Setup** | Admin | Enter the **exam name**, the **date**, and the **full marks and pass marks** of each subject. **Activate** the exam |
| **5** | **Enter the marks** | **Exams & Results > Marks Entry** | **Teacher** | **Log in to the teacher's account**, enter the marks for each subject, and click **Save changed marks** |
| **6** | **Submit the marks** | **Marks Submission & Review** page | **Teacher** | **Submit** the marks as final |
| **7** | **Approve the marks** | **Marks Submission & Review** page (admin panel) | **Admin** | Click **Review** next to each subject and **Approve** it |
| **8** | **Lock and publish** | **Result Review & Publication** page | **Admin** | Click **Load assessment**. Then click **Verify and lock** at the top. Finally click the red **Publish results** button |
| **9** | **Print or download the results** | **Published Results & History**, or **Examination & Result Reports** | Admin | After publishing, **print or download** each student's **full result sheet and marksheet** |

### Status of the marks through the workflow

```
Entered (Save changed marks)  ->  Submitted  ->  Approved  ->  Verified and locked  ->  Published
```

| Stage | Done by | Meaning |
|-------|---------|---------|
| **Entered** | Teacher | Marks are typed and saved |
| **Submitted** | Teacher | The teacher sends the marks for review and finishes the entry |
| **Approved** | Admin | The admin reviews each subject and accepts it |
| **Verified and locked** | Admin | The results are checked and **can no longer change** |
| **Published** | Admin | The results become **visible** and can be printed |

### Prerequisites (must exist before the workflow)

| Prerequisite | Why |
|--------------|-----|
| The **academic structure** (program, class, batch, section) | The subjects, routine, and exam attach to it |
| **Students** admitted to the class, batch, and section | Marks are entered **per student** |
| The teacher **registered as an employee** | A teacher appears in the **routine** and **marks entry** only after the employee registration (confirmed again by step 1) |

### What each role does

| Role | Steps |
|------|-------|
| **Admin / HR** | 1 (designation and teacher), 2, 3, 4 (setup) |
| **Teacher** | 5 and 6 (marks entry and submission) |
| **Admin** | 7, 8, and 9 (approval, publication, and reports) |

---

## 6. Issues Found

### Bug 1: Ledger or Account Cannot Be Saved (400 Bad Request)

| Field | Details |
|-------|---------|
| **ID** | BUG-01 |
| **Title** | A new **ledger or account** cannot be saved in **Institution COA & Periods**. The backend returns **400 Bad Request** (`SqlServerRetryingExecutionStrategy` transaction conflict) |
| **Module** | **Fees & Accounts > Institution COA & Periods > Account** section |
| **Suggested severity** | **High** (accounts cannot be created) |
| **Type** | Functional / Backend |

**Steps to reproduce**
1. Open **Fees & Accounts**.
2. Open **Institution COA & Periods**.
3. Go to the **Account** section and enter a **new ledger or account**.
4. Click **Save**.

**Expected result**
The new ledger or account is **saved** and appears in the chart of accounts.

**Actual result**
The account is **not saved**. The backend returns **`400 Bad Request`**, and the error refers to a **`SqlServerRetryingExecutionStrategy` transaction conflict**.

**Impact**
- New **ledgers and accounts cannot be created**, so the chart of accounts cannot be completed.
- Accounting work that depends on these accounts is **blocked**.

**Possible cause (to be confirmed with the full error message)**
- `SqlServerRetryingExecutionStrategy` is the **retry-on-failure (connection resiliency)** setting of **Entity Framework Core** for SQL Server. When it is enabled, a transaction that the code **starts manually** (`BeginTransaction`) must be run **inside the execution strategy**. Otherwise, EF Core raises an error because the retrying strategy **does not support user-initiated transactions**.
- The **Save account** code most likely starts its own transaction **outside** the execution strategy.
- The API also returns **400 (client error)** for what is really a **server-side exception**. A server failure should be a **5xx** response, and the request itself was probably valid.

**Suggested fix (illustrative)**
Run the whole transaction inside the execution strategy, so the operation can be retried safely as one unit:

```csharp
var strategy = _context.Database.CreateExecutionStrategy();

await strategy.ExecuteAsync(async () =>
{
    await using var transaction = await _context.Database.BeginTransactionAsync();

    // create the ledger or account
    _context.Accounts.Add(account);
    await _context.SaveChangesAsync();

    await transaction.CommitAsync();
});
```

Also **map unexpected exceptions to 500**, and keep **400** for invalid input.

**Investigation checklist**
- Open the **Network tab**, click **Save**, and copy the **request payload and the full response body**.
- Check the **server log** for the full exception and stack trace.
- Find the **Save account** code and look for `BeginTransaction`.

**Evidence:** [Screenshot, request payload, and response from the Network tab]

---

### Bug 2: Student Profile Not Linked, Student Dropdown Stuck on "Loading linked students..."

| Field | Details |
|-------|---------|
| **ID** | BUG-02 |
| **Title** | After the **student account is created** and the **email is added to the profile**, the **user account is not linked to the student profile** in the **Student / Guardian Portal**. The Student dropdown stays on **"Loading linked students..."**, and the student **cannot see the result or any information** |
| **Module** | **Student / Guardian Portal**, user and student profile linking |
| **Suggested severity** | **High** (the student cannot see the result, which is the end goal of the workflow) |
| **Type** | Functional / Data linking / UI state |

**Steps to reproduce**
1. Create the **student user account** (invite the student).
2. Open the **student profile** and **add the email address**.
3. Log in as the **student** and open the **Student / Guardian Portal**.
4. Look at the **Student dropdown**.

**Expected result**
The user account is **linked** to the student profile. The dropdown shows the **linked student**, and the student can see the **result and personal information**.

**Actual result**
The link is **not created**. The Student dropdown shows **"Loading linked students..."** **permanently**. The student sees **no result and no information**.

**Impact**
- A student **cannot view the published result**, so the **final step** of the result workflow is blocked.
- A **guardian** is likely affected in the same way.

**Possible causes (to be confirmed)**
- **Linking rule:** the platform may link the user to the student profile by **matching the email**, or by a **separate link action**. The email on the profile may not match the user's email exactly (spelling, spaces, or letter case), or the link may only be created at a certain moment (for example during the invitation).
- **Backend:** the request that loads the **linked students** may **fail** (an error status) or **return an empty list**.
- **Frontend:** the dropdown keeps the **loading state** when the request **fails or returns nothing**, because the **error and empty cases are not handled**. This is why the loading message never goes away.

**Suggested fix**
- Make sure the **user account and the student profile are linked reliably** (when the invitation is accepted, when the email is saved, or through a **manual link option** for the admin).
- Show a **clear message** when no student is linked (for example "No linked student found. Contact the institute"), and show an **error message** when the request fails. **Never leave the loading state on forever.**

**Investigation checklist**
- In the **Network tab**, find the request that loads the **linked students** and check its **status code and response**.
- In the database, check whether a **link between the user and the student** exists.
- Compare the **email on the student profile** with the **user's email**.

**Note:** this is the same type of problem as the earlier **teacher** finding: a **user account** is not enough, and a **linked profile** is also needed (an **employee** for a teacher, a **student profile** for a student).

**Evidence:** [Screenshot of the dropdown, and the Network tab request and response]

---

## 7. Observations

| # | Observation | Comment |
|---|-------------|---------|
| 1 | Only the **Teacher** role can be registered from **HR & Employee** | May be by design. **Confirm** that the other roles (Admin, HR, Accountant, Student) are meant to be created only through the **invitation** from TenantAdmin |
| 2 | A **teacher** is created from **Employee Registration** (step 1 of the workflow) | This confirms the earlier finding: a teacher must be an **employee** to be assigned in the routine and mark entry |
| 3 | The result needs **seven user steps** before publishing (setup, assignment, exam, entry, submission, approval, publication) | A **guided checklist** or **status indicator** in the platform would help users |
| 4 | **Bug 2** is similar to the earlier **teacher registration** issue | Both are cases of a **user account without a linked profile** |
| 5 | Bug 1 is in **Institution COA & Periods**, the same area as the earlier **Save period** issue | The module may deserve a **focused review** |

---

## 8. Recommendations and Next Steps

| # | Action | Related | Priority |
|---|--------|---------|----------|
| 1 | **Report Bug 1** with the request, response, and server log, and ask the backend team to wrap the transaction in the **execution strategy** | Bug 1 | High |
| 2 | **Report Bug 2** with the Network tab details, and find out how the **user and student link** is created | Bug 2 | High |
| 3 | **Confirm with the senior engineer** that **only Teacher** registration in **HR & Employee** is the intended behavior | Observation 1 | Medium |
| 4 | After the fixes, **retest** Bug 1 and Bug 2 | Bugs 1 and 2 | High |
| 5 | After Bug 2 is fixed, **test the student view**: log in as the student and open the **published result** | End-to-end | High |
| 6 | Test the **Accountant** role (accounts, fees) and the **Guardian** portal | Remaining roles | Normal |
| 7 | Keep the **result and marksheet workflow** as a **user guide** | Documentation | Normal |

---

## 9. Retest Checklist

| Check | Result |
|-------|--------|
| **Bug 1:** a new ledger or account is **saved** in **Institution COA & Periods** | [ ] |
| **Bug 1:** the saved account **appears in the list** | [ ] |
| **Bug 1:** no **400 Bad Request** or transaction error | [ ] |
| **Bug 2:** the student user is **linked** to the student profile | [ ] |
| **Bug 2:** the **Student dropdown** shows the linked student (not "Loading linked students...") | [ ] |
| **Bug 2:** the student can **view the published result and information** | [ ] |
| **Bug 2:** an **empty or failed** link shows a **clear message** instead of loading forever | [ ] |
| The eight tested **HR and Payroll modules** still work (regression) | [ ] |

---

## 10. Conclusion

- **Eight modules passed**: **HR Master Setup, Employee Registration & Status, Leave Entitlements, Employee Attendance, Smart Institution Setup (payroll setup), Payroll, Bonus Register, and Employee Loans**.
- The **user and role setup** was done: the previous teacher and student were set to **Left**, and **Admin, HR, Accountant, Teacher, and Student** users were **invited** and logged in. From **HR & Employee**, **only Teacher** can be registered.
- The **complete result and marksheet workflow** was documented in **nine steps**: designation and teacher, subjects, teacher assignment, exam setup, marks entry, submission, approval, **verify and lock then publish**, and **print or download** the results.
- **Two bugs** were found:
  1. **BUG-01:** a new ledger or account **cannot be saved** (**400 Bad Request**, `SqlServerRetryingExecutionStrategy` transaction conflict).
  2. **BUG-02:** the **user account is not linked to the student profile**, so the Student dropdown stays on **"Loading linked students..."** and the student cannot see the result.
- The next steps are to **report the bugs**, **confirm the intended behavior** of the HR registration, **retest after the fixes**, and **test the student view of the published result**.