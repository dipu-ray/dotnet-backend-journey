# Education ERP (SaaS): HR, Payroll, and Result Workflow Test Report

**Date:** 3 December 2026  
**Prepared by:** Dipu Ray  
**Platform:** Education ERP (SaaS)  
**Testing type:** Functional testing and end-to-end workflow testing

## Table of Contents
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

---

## 5. End-to-End Workflow: Result and Marksheet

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

| Stage | Done by | Meaning |
|-------|---------|---------|
| **Entered** | Teacher | Marks are typed and saved |
| **Submitted** | Teacher | The teacher sends the marks for review and finishes the entry |
| **Approved** | Admin | The admin reviews each subject and accepts it |
| **Verified and locked** | Admin | The results are checked and **can no longer change** |
| **Published** | Admin | The results become **visible** and can be printed |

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