# Education ERP (SaaS): Role-Based Testing and the Teacher Registration Issue

**Date:** 30 November 2026

Documentation of today's work on the **Education ERP and SaaS platform**:

- Testing the platform with **different roles**: **TenantAdmin (Owner)**, **Teacher**, and **Student**
- Finding out **which modules each role has** and **what each role can do**
- An **issue found**: a teacher account **cannot be selected in class routine and mark entry** until the teacher is **registered as an employee in HR and Payroll**

> **Note:** I do not have the exact screens and module names of the platform. The issue, the explanation, and the steps are written from your findings.

## Table of Contents
- [1. Background](#1-background)
- [2. Roles Tested](#2-roles-tested)
- [3. What Was Done Today](#3-what-was-done-today)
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

## Summary

- The platform has **different roles** (**TenantAdmin / Owner**, **Teacher**, **Student**), and each role sees **different modules** and can do **different things**.
- A **user account** (login) and an **employee record** (staff profile in HR and Payroll) are **two separate things**. A student similarly has a **user account** and a **student record**.
- **Issue found:** a **Teacher** account created and activated by the TenantAdmin **cannot be selected in class routine and mark entry** until the teacher is **registered as an employee in HR and Payroll**.