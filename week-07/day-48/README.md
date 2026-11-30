# Education ERP (SaaS): Role-Based Testing and the Teacher Registration Issue

**Date:** 30 November 2026

Documentation of today's work on the **Education ERP and SaaS platform**:

- Testing the platform with **different roles**: **TenantAdmin (Owner)**, **Teacher**, and **Student**
- Finding out **which modules each role has** and **what each role can do**
- An **issue found**: a teacher account **cannot be selected in class routine and mark entry** until the teacher is **registered as an employee in HR and Payroll**

> **Note:** I do not have the exact screens and module names of the platform, so the module tables have **fill-in spaces** (`[ ... ]`) for what you saw. The issue, the explanation, and the steps are written from your findings.

## Table of Contents
- [1. Background](#1-background)
- [2. Roles Tested](#2-roles-tested)
- [3. What Was Done Today](#3-what-was-done-today)
- [4. Creating the Teacher and Student Accounts](#4-creating-the-teacher-and-student-accounts)
- [5. Modules by Role](#5-modules-by-role)
- [6. The Issue: Teacher Not Available in Class Routine and Mark Entry](#6-the-issue-teacher-not-available-in-class-routine-and-mark-entry)
- [7. User Account vs Employee Record](#7-user-account-vs-employee-record)
- [8. How This Connects to the Missing Result](#8-how-this-connects-to-the-missing-result)
- [9. Recommended Setup Order](#9-recommended-setup-order)
- [10. Test Cases](#10-test-cases)
- [11. Observations, Questions, and Next Steps](#11-observations-questions-and-next-steps)
- [Summary](#summary)

---

## 1. Background

| Day | What happened |
|-----|---------------|
| **Yesterday** | An account was created as **TenantAdmin (Owner)**. The structure was built (program, class, batch, section, curriculum) and a student was added. With the **TenantAdmin account, the marksheet or result could not be found** |
| **Today** | **Teacher** and **Student** accounts were created, and the platform was checked **from each role** to see which modules exist and what can be done |

**Goal of today:** understand **how the platform works for each role**, and find **why the result was not available**.

---

## 2. Roles Tested

| Role | Who it is | Usual purpose |
|------|-----------|---------------|
| **TenantAdmin (Owner)** | The institute's owner or main administrator, created at signup | **Sets up** and **manages** everything: structure, users, HR, settings |
| **Teacher** | A staff member who teaches | Works with **class routine, attendance, and mark entry** for the assigned classes |
| **Student** | A learner of the institute | Sees **personal information, routine, attendance, results, and notices** |

---

## 3. What Was Done Today

| # | Task | Status |
|---|------|--------|
| 1 | Create a **Teacher account** from the TenantAdmin role | Done |
| 2 | Create a **Student account** | Done |
| 3 | Log in as the **Teacher** and check the modules and actions | Done |
| 4 | Log in as the **Student** and check the modules and actions | Done |
| 5 | Try to find the teacher in **class routine** and **mark entry** | Issue found |
| 6 | Find the **cause** of the issue | Done: the teacher must be an **employee in HR and Payroll** |

---

## 4. Creating the Teacher and Student Accounts

### Teacher account (created from the TenantAdmin role)

| Item | Details |
|------|---------|
| Where | [User management / Users and roles] |
| Role selected | **Teacher** |
| Fields | [Name, email or phone, password, role, status] |
| Status | **Active** |
| Result | The account was created and **activated**, and the teacher **can log in** |

### Student account

| Item | Details |
|------|---------|
| Where | [Student module / User management] |
| Role selected | **Student** |
| Linked to | [The student record added earlier] |
| Fields | [Username or email, password, status] |
| Result | [The student can log in] |

---

## 5. Modules by Role

The table compares what each role has. The **"Typically"** column describes what is normally expected in an education ERP. Fill in the **"What I saw"** column from the actual platform.

| Module | TenantAdmin (Owner) | Teacher | Student |
|--------|---------------------|---------|---------|
| | **Typically** / **What I saw** | **Typically** / **What I saw** | **Typically** / **What I saw** |
| **Dashboard** | Full summary / [ ] | Own classes / [ ] | Own summary / [ ] |
| **Institute settings** | Yes / [ ] | No / [ ] | No / [ ] |
| **Users and roles** | Yes / [ ] | No / [ ] | No / [ ] |
| **Program, class, batch, section** | Manage / [ ] | View / [ ] | No / [ ] |
| **Curriculum (subjects)** | Manage / [ ] | View / [ ] | View own / [ ] |
| **Students** | Manage all / [ ] | View own classes / [ ] | Own profile / [ ] |
| **HR and Payroll** | Yes / [ ] | No (maybe own profile) / [ ] | No / [ ] |
| **Class routine** | Manage / [ ] | View own routine / [ ] | View own routine / [ ] |
| **Attendance** | View all / [ ] | Take attendance / [ ] | View own / [ ] |
| **Exams** | Manage / [ ] | View / [ ] | View own / [ ] |
| **Mark entry** | Maybe / [ ] | **Enter marks** / [ ] | No / [ ] |
| **Results and marksheet** | View all / [ ] | View own classes / [ ] | **View own result** / [ ] |
| **Fees** | Yes / [ ] | No / [ ] | View own / [ ] |
| **Notices and messages** | Send / [ ] | Send and receive / [ ] | Receive / [ ] |
| **Reports** | All / [ ] | Own classes / [ ] | No / [ ] |

**What each role can do (summary of findings)**

| Role | Modules available | What it can do |
|------|-------------------|----------------|
| **TenantAdmin (Owner)** | [ ] | [ ] |
| **Teacher** | [ ] | [ ] |
| **Student** | [ ] | [ ] |

> Different roles see **different menus**. The role decides the **modules**, and the **assignments** (which classes and subjects) decide the **data**.

---

## 6. The Issue: Teacher Not Available in Class Routine and Mark Entry

### Issue report

| Field | Details |
|-------|---------|
| **Title** | A teacher account created from TenantAdmin is not available in **class routine** and **mark entry** until the teacher is registered as an **employee** in **HR and Payroll** |
| **Platform** | [Platform name] |
| **Role used** | TenantAdmin (Owner) |
| **Area** | User management, HR and Payroll, Class routine, Mark entry |
| **Severity** | Medium. The work is blocked, and the cause is not obvious |

### Steps to reproduce

1. Log in as **TenantAdmin**.
2. Create a user with the role **Teacher** and make it **Active**.
3. Open **Class routine** and try to **assign the teacher** to a class or subject.
4. Open **Mark entry** and try to find the teacher.
5. Observe the result.

### Expected and actual result

| | Result |
|---|--------|
| **Expected** | An **active Teacher account** can be selected in the class routine and used for mark entry |
| **Actual** | The teacher is **not found**, even though the account is created and **active** |

### Cause

The platform takes the teachers for the **class routine** and **mark entry** from the **employee records** in **HR and Payroll**, **not from the list of user accounts**. A user account with the Teacher role is only a **login**. Without an **employee registration**, the platform has **no teacher profile** to assign.

### Solution

1. Log in as **TenantAdmin**.
2. Open **HR and Payroll** and **register the teacher as an employee**:
   - Name and contact details
   - **Designation / department**: **Teacher**
   - **Link it to the teacher's user account** (if the platform asks for it)
3. Open **Class routine** and **assign the teacher** to the class, subject, and time.
4. Log in as the **Teacher** and check that the **routine** and **mark entry** now show the assigned classes.

### Verification

| Check | Result |
|-------|--------|
| The teacher is registered as an employee in HR and Payroll | [ ] |
| The teacher can now be selected in the **class routine** | [ ] |
| The teacher is available in **mark entry** | [ ] |
| The teacher sees the assigned classes after logging in | [ ] |

### Suggested improvement for the platform

- When a **Teacher** user is created, show a **message** or a **prompt** to register the person in **HR and Payroll**, or **create the employee profile automatically**.
- In the class routine and mark entry, show a **helpful message** such as "No teachers found. Register teachers in HR and Payroll first", instead of an empty list.

---

## 7. User Account vs Employee Record

The issue comes from **two separate records** that look like one person.

| | **User account** | **Employee record (HR and Payroll)** |
|---|------------------|---------------------------------------|
| What it is | The **login** (username, password, role) | The **staff profile** |
| Created in | User management | **HR and Payroll** |
| Answers | "**Who can log in**, and what menus do they see?" | "**Who works here**, and who can be given academic work?" |
| Used for | Login, **permissions** | Class routine, mark entry, **attendance, payroll**, assignments |
| Example fields | Username, password, role, status | Name, designation, department, joining date, salary |

```
User account (Teacher role)   ->  can log in and see the Teacher menus
Employee record (Teacher)     ->  can be assigned to class routine, subjects, and mark entry

Both are needed for a working teacher.
```

**The same idea for a student**

| | User account | Student record |
|---|--------------|----------------|
| What it is | The student's **login** | The **academic profile** (program, class, batch, section, roll) |
| Needed for | Logging in and seeing the Student menus | Appearing in **lists, attendance, marks, and results** |

A student needs the **student record** to have marks and a result, and the **user account** to log in and view them.

---

## 8. How This Connects to the Missing Result

Yesterday the **result or marksheet** could not be found from the **TenantAdmin** account. The findings today suggest a **chain of dependencies**:

```
Result / Marksheet
      ^  needs
Marks entered for the students
      ^  entered by
A teacher assigned to the class and subject (class routine / mark entry)
      ^  requires
The teacher registered as an employee in HR and Payroll
```

- A **result is calculated from the marks**. If **no marks were entered**, there is **nothing to show**.
- **Marks are entered by a teacher**, and the teacher can only be assigned if registered as an **employee**.
- So a **missing employee registration** can stop the whole chain and leave the result page **empty**.

> This is the **likely connection**. Confirm it by registering the teacher, entering the marks, and checking whether the result and marksheet now appear.

---

## 9. Recommended Setup Order

The order that matches how the platform depends on its data:

| # | Step | Where | Why it comes here |
|---|------|-------|-------------------|
| 1 | **Signup** and **initial setup** | TenantAdmin | Creates the institute |
| 2 | Add **program, class, batches, section** | Academic setup | The structure that everything uses |
| 3 | Create the **curriculum** (subjects) | Academic setup | Subjects are needed for routine and marks |
| 4 | **Register teachers as employees** | **HR and Payroll** | Teachers must exist as employees to be assigned |
| 5 | **Create the teacher user accounts** (role Teacher) | User management | Gives the teacher a login |
| 6 | **Assign teachers** to class, subject, and routine | Class routine | Connects teachers to the classes |
| 7 | **Add students** (student records) | Students | Places students in the structure |
| 8 | **Create the student user accounts** | User management | Gives students a login |
| 9 | Create the **exam** | Exams | Defines what the marks belong to |
| 10 | **Teacher enters marks** | Mark entry | Produces the data for the result |
| 11 | **Result and marksheet** are generated and viewed | Results | Seen by TenantAdmin, Teacher, and Student |

---

## 10. Test Cases

| ID | Test | Expected result | Actual result | Status |
|----|------|-----------------|---------------|--------|
| TC-01 | Create a user with role **Teacher** and set it **Active** | The account is created | The account was created and activated | Pass |
| TC-02 | Log in as the **Teacher** | The Teacher menus are shown | [ ] | [ ] |
| TC-03 | Create a user with role **Student** and log in | The Student menus are shown | [ ] | [ ] |
| TC-04 | Select the new teacher in **class routine** (before HR registration) | The teacher can be selected | The teacher was **not found** | **Fail (issue)** |
| TC-05 | Find the new teacher in **mark entry** (before HR registration) | The teacher is available | The teacher was **not found** | **Fail (issue)** |
| TC-06 | **Register the teacher as an employee** in HR and Payroll | The employee record is created | [ ] | [ ] |
| TC-07 | Select the teacher in **class routine** (after registration) | The teacher can be selected | [ ] | [ ] |
| TC-08 | The teacher opens **mark entry** and enters marks | Marks can be saved | [ ] | [ ] |
| TC-09 | Open the **result or marksheet** as TenantAdmin | The result is shown | [ ] | [ ] |
| TC-10 | Log in as the **Student** and open the result | The student sees the own result | [ ] | [ ] |

---

## 11. Observations, Questions, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Menus for each role | [ ] |
| What the Teacher can do | [ ] |
| What the Student can do | [ ] |
| The teacher registration issue | The teacher account alone is not enough. An **employee registration in HR and Payroll** is needed |
| Result and marksheet | [ ] |
| Other problems | [ ] |

### Questions to ask

- [ ] Is the **employee registration** the **intended step** for teachers, and is it documented?
- [ ] Is the user account **linked** to the employee record automatically, or by hand?
- [ ] Do **students** also need a separate **user account** and **student record**?
- [ ] Can **permissions** for each role be changed?
- [ ] Why was the **result empty** for the TenantAdmin: no marks entered, or a permission?

### Next steps

- [ ] Register the teacher in **HR and Payroll**, assign the teacher in the **class routine**, and enter **marks**
- [ ] Check the **result and marksheet** from the TenantAdmin, Teacher, and Student accounts
- [ ] Update the **setup order** document with what was confirmed
- [ ] Report the issue and the suggested improvement to the platform team

---

## Summary

- The platform has **different roles** (**TenantAdmin / Owner**, **Teacher**, **Student**), and each role sees **different modules** and can do **different things**.
- A **user account** (login) and an **employee record** (staff profile in HR and Payroll) are **two separate things**. A student similarly has a **user account** and a **student record**.
- **Issue found:** a **Teacher** account created and activated by the TenantAdmin **cannot be selected in class routine and mark entry** until the teacher is **registered as an employee in HR and Payroll**.
- **Solution:** register the teacher in **HR and Payroll** (designation **Teacher**, linked to the user account), then assign the teacher in the **class routine**.
- **Likely link to the missing result:** a result needs **marks**, marks are entered by an **assigned teacher**, and a teacher needs the **employee registration**. This should be confirmed by entering marks and checking the result again.
- **Recommended order:** structure and curriculum, then **employees (teachers)**, **user accounts**, **routine assignment**, **students**, **exam**, **mark entry**, and finally the **result**.