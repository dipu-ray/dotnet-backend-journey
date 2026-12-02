# Education ERP Architecture Study, C# OOP Recap, and Issue Resolution

**Date:** 2 December 2026

Today's work:

1. **Education ERP:** understanding the **architecture, data flow, and business logic**
2. **C# OOP recap:** the basics and the four pillars
3. **Education ERP issues:** report sent to the senior software engineer, solved together, and retested

> **Note:** I do not have the platform's source code or database, so Part 1 explains the **standard architecture** used by multi-tenant SaaS platforms, and marks what must be **confirmed** against the real system. Parts marked `[ ... ]` are for your own findings. The same applies to the fixes in Part 3.

## Table of Contents
- [Daily Summary](#daily-summary)
- [Part 1: Education ERP Architecture, Data Flow, and Business Logic](#part-1-education-erp-architecture-data-flow-and-business-logic)
  - [1. Multi-Tenancy Architecture](#1-multi-tenancy-architecture)
  - [2. Data Flow in the Modules (Entity Relationships)](#2-data-flow-in-the-modules-entity-relationships)
  - [3. Role-Based Access Control (RBAC) and Middleware](#3-role-based-access-control-rbac-and-middleware)
  - [4. Frontend to Backend Connection (Network Tab)](#4-frontend-to-backend-connection-network-tab)
  - [5. How the Pieces Fit Together](#5-how-the-pieces-fit-together)
- [Part 2: C# OOP Recap](#part-2-c-oop-recap)
  - [1. The Basics](#1-the-basics)
  - [2. The Four Pillars](#2-the-four-pillars)
  - [3. All Together](#3-all-together)
- [Part 3: Education ERP Issue Resolution](#part-3-education-erp-issue-resolution)
  - [1. Report Sent to the Senior Engineer](#1-report-sent-to-the-senior-engineer)
  - [2. Discussion and Solving Together](#2-discussion-and-solving-together)
  - [3. Testing After the Fixes](#3-testing-after-the-fixes)
  - [4. Lessons Learned](#4-lessons-learned)
- [Summary](#summary)

---

## Daily Summary

| # | Area | Work |
|---|------|------|
| 1 | Education ERP | Studied **multi-tenancy**, **data flow and entity relationships**, **RBAC and middleware**, and the **frontend to backend connection** using the Network tab |
| 2 | C# OOP | Recap of **class and object, fields and properties, methods, constructors and destructors, `this`**, and the **four pillars** |
| 3 | Education ERP | Sent the **previous issue report** to the senior engineer, **solved the issues together**, and **retested** |

---

# Part 1: Education ERP Architecture, Data Flow, and Business Logic

## 1. Multi-Tenancy Architecture

### What is multi-tenancy?

In a **multi-tenant** system, **one running application serves many customers**. Each customer is a **tenant** (here, one **institute** such as a school or a college). The tenants **share the software**, but each tenant's **data is kept separate** and invisible to the others.

| Term | Meaning |
|------|---------|
| **Tenant** | One customer organization (one institute) |
| **TenantAdmin (Owner)** | The main administrator of **one tenant**, created at signup |
| **Tenant isolation** | A tenant can **only see its own data** |
| **Tenant ID** | The identifier attached to a tenant's records and requests |

```
                 One application
        ┌─────────────┬─────────────┬─────────────┐
        │  Tenant A   │  Tenant B   │  Tenant C   │
        │ (School 1)  │ (College 2) │ (School 3)  │
        └─────────────┴─────────────┴─────────────┘
          data kept separate for each tenant
```

### Common data models

| Model | How data is stored | Isolation | Cost and effort |
|-------|--------------------|-----------|-----------------|
| **Shared database, shared tables** | All tenants in the **same tables**, with a **`TenantId`** column on every row | Logical (by `TenantId`) | **Lowest** |
| **Shared database, separate schema** | One **schema** per tenant in the same database | Stronger | Medium |
| **Separate database per tenant** | One **database** per tenant | **Strongest** | **Highest** |

**Which one this platform uses:** [Confirm with the senior engineer or the database]

### How a request knows its tenant

| Way | Example |
|-----|---------|
| **Subdomain** | `schoolname.platform.com` |
| **Token claim** | The login token (JWT) contains the tenant ID |
| **Request header** | A header such as `X-Tenant-Id` |
| **Path** | `/t/schoolname/...` |

### How isolation is enforced (shared tables model)

Every query must be limited to the current tenant.

```sql
SELECT * FROM Students
WHERE TenantId = @TenantId;          -- only the current tenant's students
```

In code, this is usually done **once, globally**, so that no query can forget it. For example, in Entity Framework Core:

```csharp
modelBuilder.Entity<Student>()
            .HasQueryFilter(s => s.TenantId == _currentTenantId);
```

### What multi-tenancy means for testing

| Check | Expected |
|-------|----------|
| Create two tenants and add a student to each | Each tenant sees **only its own** student |
| Open a record of another tenant by changing the ID in the URL or the API | **Not found** or **forbidden** |
| A TenantAdmin's actions | Affect **only their own tenant** |
| Unique values (for example, a roll number) | Unique **within a tenant**, so two tenants can use the same value |

---

## 2. Data Flow in the Modules (Entity Relationships)

### The entities by area

> **Typical design.** Confirm the exact table and column names against the real database.

| Area | Entities | Key links |
|------|----------|-----------|
| **Tenant and security** | `Tenants`, `Users`, `Roles`, `Permissions` | `Users.TenantId`, `Users.RoleId` |
| **Academic structure** | `Programs`, `Classes`, `Batches`, `Sections`, `Subjects` (curriculum) | `Classes.ProgramId`, `Sections.ClassId` and `BatchId`, `Subjects.ClassId` |
| **People** | `Students`, `Employees` (HR and Payroll) | `Students.SectionId`, `Employees.UserId` |
| **Teaching** | `ClassRoutines`, `Attendance` | `ClassRoutines.SectionId`, `SubjectId`, `EmployeeId` |
| **Exams and results** | `Exams`, `Marks` | `Marks.ExamId`, `StudentId`, `SubjectId` |
| **Fees and accounts** | `FeeHeads`, `FeeStructures`, `Invoices`, `Payments`, `ChartOfAccounts`, `AccountingPeriods` | `Invoices.StudentId`, `Payments.InvoiceId` |
| **Communication** | `Notices`, `Documents` | `Notices.TenantId` |
| **Audit** | `AuditLogs` | `AuditLogs.UserId`, `TenantId` |

> **Every table carries a `TenantId`**, so that each row belongs to exactly one tenant.

### Relationships

```
Tenants (1) ----< Users (1) >---- Roles
Programs (1) ----< Classes (1) ----< Subjects
Classes  (1) ----< Sections >---- (1) Batches
Sections (1) ----< Students
Users    (1) ---- (1) Employees            (a teacher is a User and an Employee)
Sections / Subjects / Employees  ----<  ClassRoutines
Exams (1) ----< Marks >---- (1) Students, (1) Subjects
FeeHeads (1) ----< FeeStructures ----> Invoices (1) ----< Payments
```

### Data flow of the main processes

**1. Setup (the base for everything)**
```
Signup -> Tenant + TenantAdmin user -> Programs -> Classes -> Batches -> Sections -> Subjects (curriculum)
```

**2. Teacher, routine, and marks**
```
Employee (HR and Payroll, designation Teacher) + User account (role Teacher)
      -> ClassRoutine (class, subject, teacher)
      -> Mark entry (teacher enters marks for an exam)
      -> Result / Marksheet
```
This is the flow behind the earlier finding: a teacher must be registered as an **employee** to appear in the class routine and mark entry.

**3. Student and result**
```
Student record (program, class, batch, section) + User account (role Student)
      -> Attendance
      -> Marks (per exam and subject)
      -> Result and marksheet (viewed by the student)
```

**4. Fees and accounts**
```
Fee heads -> Fee structure -> Invoice for a student -> Payment received -> Accounts (chart of accounts, accounting period)
```
The **accounting period** and the **onboarding status** are checked before saving, which relates to the earlier "Save period" issue.

**5. Audit**
```
Any create, update, or delete action -> AuditLogs (who, what, when, in which tenant)
```

### Business logic rules seen so far

| Rule | Meaning |
|------|---------|
| A **class** needs a **program** | Parent before child |
| A **section** needs a **class** and a **batch** | Parent before child |
| A **teacher** must be an **employee** to be assigned | User account alone is not enough |
| **Marks** need a **student**, a **subject**, and an **exam** | The result is calculated from the marks |
| An **invoice** needs a **fee structure** | Fee heads must be configured first |
| An **accounting period** needs a **completed onboarding** | Validated before saving |

---

## 3. Role-Based Access Control (RBAC) and Middleware

### RBAC

**RBAC** controls **what each user may see and do**, based on the user's **role**.

```
User  ->  has a Role  ->  has Permissions  ->  allowed actions
```

| Term | Meaning | Example |
|------|---------|---------|
| **Role** | A named group of permissions | `TenantAdmin`, `Teacher`, `Student` |
| **Permission** | One allowed action | `Marks.Enter`, `Students.View` |
| **Authentication** | **Who are you?** (login) | Email and password, token |
| **Authorization** | **What may you do?** (access) | Teacher may enter marks, Student may not |

| Role | Typically allowed |
|------|-------------------|
| **TenantAdmin (Owner)** | Setup, users, HR, fees, reports, all of the tenant's data |
| **Teacher** | Own classes, attendance, mark entry |
| **Student** | Own profile, routine, results, fees |

### Where access is controlled

| Layer | What it does | Reliable? |
|-------|--------------|-----------|
| **Frontend** | **Hides** menus and buttons the role should not use | **No.** It is only for convenience |
| **Backend** | **Checks every request** and rejects it when the role is not allowed | **Yes.** This is the real protection |

> **Hiding a button is not security.** The backend must always check the permission, because anyone can call an API directly.

### Middleware

**Middleware** is code that sits **in the request pipeline**. Every request **passes through it, in order**, before it reaches the endpoint, and the response passes back through it.

```
Request
  │
  ▼
HTTPS redirection  ->  Routing  ->  Authentication  ->  Tenant resolution  ->  Authorization  ->  Endpoint (controller)
  │                                                                                                       │
  ◄──────────────── Response (with logging and exception handling around the whole pipeline) ◄────────────┘
```

| Middleware | Job |
|------------|-----|
| **Exception handling** | Catches errors and returns a clean response |
| **Authentication** | Reads the token and identifies the user |
| **Tenant resolution** | Finds the **tenant** of the request (subdomain, token, or header) |
| **Authorization** | Checks the **role or permission** |
| **Logging and audit** | Records what happened |

**A simple tenant middleware (ASP.NET Core, illustrative)**
```csharp
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();

        if (string.IsNullOrEmpty(tenantId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Tenant not found.");
            return;                                   // stop the pipeline
        }

        context.Items["TenantId"] = tenantId;         // available to later steps
        await _next(context);                         // continue to the next middleware
    }
}

// In Program.cs:
// app.UseMiddleware<TenantMiddleware>();
```

**A role check on an endpoint (illustrative)**
```csharp
[Authorize(Roles = "TenantAdmin")]
[HttpPost("periods")]
public IActionResult SavePeriod(PeriodDto dto)
{
    // only a TenantAdmin reaches this code
}
```

### HTTP status codes for access problems

| Code | Meaning | When |
|------|---------|------|
| **401 Unauthorized** | **Not logged in** (or the token is invalid) | No or expired token |
| **403 Forbidden** | **Logged in, but not allowed** | A Student calls a TenantAdmin action |
| **404 Not Found** | The record does not exist (or belongs to another tenant) | Wrong ID |

### How to test RBAC

| Test | Expected |
|------|----------|
| Log in as each role and compare the **menus** | Each role sees only its own modules |
| As a Student, open a **TenantAdmin URL** directly | Redirected or **403** |
| As a Teacher, call a **TenantAdmin API** (Network tab or an API tool) | **403** |
| Call an API **without a token** | **401** |
| Use one tenant's token to read **another tenant's** record | **404 or 403**, never the data |

---

## 4. Frontend to Backend Connection (Network Tab)

### How the frontend talks to the backend

```
Browser (frontend)  --HTTP request-->  Backend API  --query-->  Database
Browser (frontend)  <--HTTP response--  Backend API  <--data---  Database
```

The **Network tab** of the browser's developer tools shows **every request** the page makes. It is the best place to see **what the frontend sends** and **what the backend returns**.

### Opening and using the Network tab

1. Press **`F12`** (or right-click, then **Inspect**) and open the **Network** tab.
2. Tick **Preserve log**, so the list is not cleared when the page changes.
3. Filter by **Fetch/XHR** to see the API calls.
4. **Perform an action** in the application (for example, click **Save**).
5. **Click a request** to inspect it.

| Tab of a request | What it shows |
|------------------|---------------|
| **Headers** | URL, **method**, **status code**, and headers such as **Authorization** and the **tenant header** |
| **Payload** | The **data sent** by the frontend |
| **Preview / Response** | The **data returned** by the backend |
| **Timing** | How long the request took |

### What to check

| Item | Question |
|------|----------|
| **URL and method** | Which endpoint is called, and with `GET`, `POST`, `PUT`, or `DELETE`? |
| **Authorization header** | Is the **token** sent? |
| **Tenant information** | Is the **tenant** sent (header, token, or subdomain)? |
| **Payload** | Is the **correct data** sent? |
| **Status code** | Did it succeed? |
| **Response body** | What **message or data** came back? |

| Status code | Meaning |
|-------------|---------|
| **200 / 201** | Success (OK / created) |
| **400** | Bad request: invalid data |
| **401** | Not authenticated |
| **403** | Not allowed (role) |
| **404** | Not found |
| **500** | **Server error**: a bug or failure on the backend |

### Tracing one action from the screen to the database

| Step | What happens |
|------|--------------|
| 1 | The user clicks **Save** in the frontend |
| 2 | The frontend sends an **HTTP request** (method, URL, token, payload) |
| 3 | **Middleware** runs: authentication, tenant resolution, authorization |
| 4 | The **controller** receives the request |
| 5 | The **service** applies the **business rules** (validation) |
| 6 | The **database** is read or updated (filtered by `TenantId`) |
| 7 | The backend returns a **response** (status code and data) |
| 8 | The frontend **updates the screen** or shows the **error message** |

**Tracing table (fill in for each action studied)**

| Action | Request (method and URL) | Status | Payload (summary) | Response (summary) |
|--------|--------------------------|--------|-------------------|--------------------|
| [For example, mark entry] | [ ] | [ ] | [ ] | [ ] |
| [For example, save period] | [ ] | [ ] | [ ] | [ ] |
| [For example, fee heads configure] | [ ] | [ ] | [ ] | [ ] |

### Using the Network tab for the issues found earlier

| Issue | What to look for |
|-------|------------------|
| **Save period** shows "Unable to validate onboarding status right now" | The **request that fails** (status and response body) when **Save period** is clicked |
| **Fee heads Configure** loads an endless preview | **Repeating requests** (the same document or API called again and again), which points to a redirect loop |
| Teacher not available in the routine | The **response of the teacher-list request**: does it return employees only? |

---

## 5. How the Pieces Fit Together

One request, from the user to the database and back:

```
1. User (role: Teacher) clicks "Save marks"
2. Frontend sends  POST /api/marks   (Authorization token + tenant + payload)
3. Middleware:     authentication -> tenant resolution -> authorization (Teacher allowed?)
4. Service:        business rules (the teacher is assigned to this class and subject? the exam exists?)
5. Database:       INSERT into Marks ... WHERE TenantId = current tenant
6. AuditLogs:      record who saved what and when
7. Response:       200 OK  ->  the screen shows "Saved"
```

| Concept | Role in the request |
|---------|---------------------|
| **Multi-tenancy** | Keeps the data of each institute separate (`TenantId`) |
| **RBAC** | Decides who may perform the action |
| **Middleware** | Runs the checks **before** the endpoint |
| **Data model** | Defines how the entities are linked |
| **Network tab** | Lets us **see** the request and the response |

---

# Part 2: C# OOP Recap

## 1. The Basics

### Class and object

| Term | Meaning |
|------|---------|
| **Class** | A **blueprint** that describes data and actions |
| **Object** | A real **instance** created from the class with `new` |

```csharp
class Student { }

Student s1 = new Student();     // object 1
Student s2 = new Student();     // object 2 (separate data)
```

### Fields and properties

| | Field | Property |
|---|-------|----------|
| What it is | A **variable** inside a class that stores data | **Controlled access** to a field (`get` and `set`) |
| Visibility | Usually **`private`** | Usually **`public`** |
| Validation | No | **Yes**, inside `set` |

```csharp
private decimal marks;                    // field

public decimal Marks                      // property
{
    get { return marks; }
    set { if (value >= 0 && value <= 100) marks = value; }
}

public string City { get; set; }          // auto-property
```

### Methods

A **method** is a **named block of code** that does one task. It has a **return type**, a **name**, and **parameters**.

```csharp
public string GetGrade()
{
    if (marks >= 80) return "A+";
    return "Pass";
}
```

### Constructors and destructors

| | Constructor | Destructor (finalizer) |
|---|-------------|------------------------|
| Purpose | **Sets up** a new object | **Cleans up** before the object is removed from memory |
| Name | Same as the class | `~ClassName()` |
| When it runs | **Automatically at `new`** | **Called by the garbage collector**, at a time **you cannot predict** |
| Parameters | Allowed | **None** |
| Access modifier | Allowed | **None** |
| Can be overloaded | Yes | **No** (one per class) |
| Called manually | No | **No** |

```csharp
class Student
{
    public string Name { get; }

    public Student(string name)            // constructor
    {
        Name = name;
    }

    ~Student()                             // destructor (finalizer)
    {
        // cleanup of unmanaged resources, if any
    }
}
```

**Good to know**
- A destructor is rarely needed. The **garbage collector** frees normal objects automatically.
- Because the destructor runs **at an unpredictable time**, do **not** use it for work that must happen at a certain moment. For **deterministic cleanup** (files, connections), implement **`IDisposable`** and use a **`using`** block.

### The `this` keyword

`this` refers to **the current object**.

```csharp
class Student
{
    private string name;

    public Student(string name)
    {
        this.name = name;                  // 1. separate the field from the parameter
    }

    public Student() : this("Unknown") { } // 2. call another constructor

    public Student Rename(string newName)
    {
        name = newName;
        return this;                       // 3. return the current object (method chaining)
    }
}
```

| Use of `this` | Purpose |
|---------------|---------|
| `this.name = name;` | Tell the field from the parameter with the same name |
| `: this(...)` | **Constructor chaining** |
| `return this;` / `Logger.Print(this);` | Return or pass the current object |

`this` cannot be used in a `static` method.

---

## 2. The Four Pillars

| Pillar | Meaning | Key C# words | Example |
|--------|---------|--------------|---------|
| **Encapsulation** | **Hide the data** and allow access only through controlled members | `private`, properties | `private decimal marks;` with a validated `Marks` property |
| **Inheritance** | A class **reuses** the members of another class (**"is-a"**) | `:`, `base`, `protected` | `class Developer : Employee` |
| **Polymorphism** | The **same call behaves differently** for different objects | `virtual`, `override`, overloading | `employee.CalculateBonus()` |
| **Abstraction** | **Hide details**, show only what is needed | `abstract`, `interface` | `abstract class Employee` |

```
Encapsulation  ->  protect the data inside the class
Inheritance    ->  build new classes from existing ones
Polymorphism   ->  one method name, many behaviors
Abstraction    ->  define WHAT must be done, not HOW
```

---

## 3. All Together

```csharp
using System;
using System.Collections.Generic;

// ABSTRACTION: the base class says WHAT every employee must provide
abstract class Employee
{
    // ENCAPSULATION: private field, controlled by a property
    private decimal baseSalary;

    public string Name { get; }

    public decimal BaseSalary
    {
        get { return baseSalary; }
        protected set { baseSalary = value > 0 ? value : 0; }
    }

    // Constructor
    protected Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    public abstract decimal CalculateBonus();

    public void Display()
    {
        Console.WriteLine($"{Name} | {GetType().Name} | Salary: {BaseSalary} | Bonus: {CalculateBonus()}");
    }
}

// INHERITANCE: Developer and Manager inherit from Employee
class Developer : Employee
{
    public Developer(string name, decimal baseSalary) : base(name, baseSalary) { }

    // POLYMORPHISM: each class has its own bonus rule
    public override decimal CalculateBonus()
    {
        return BaseSalary * 0.20m;
    }
}

class Manager : Employee
{
    public Manager(string name, decimal baseSalary) : base(name, baseSalary) { }

    public override decimal CalculateBonus()
    {
        return BaseSalary * 0.30m;
    }
}

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new Developer("Rahim", 50000m),
            new Manager("Karim", 80000m)
        };

        foreach (Employee e in employees)
        {
            e.Display();               // same call, different behavior
        }
    }
}
```

**Output**
```
Rahim | Developer | Salary: 50000 | Bonus: 10000.00
Karim | Manager | Salary: 80000 | Bonus: 24000.00
```

| Concept | Where |
|---------|-------|
| **Class and objects** | `Employee`, `Developer`, `Manager`, and the objects in the list |
| **Field and property** | `baseSalary` and `BaseSalary` (a salary of `0` or less is stored as `0`) |
| **Constructor and `base(...)`** | `Employee(...)`, and `: base(name, baseSalary)` in the child classes |
| **Method** | `Display()` and `CalculateBonus()` |
| **Encapsulation** | The private field and the `protected set` |
| **Inheritance** | `Developer : Employee` and `Manager : Employee` |
| **Polymorphism** | `e.Display()` prints a different bonus for each type |
| **Abstraction** | `abstract class Employee` with `abstract CalculateBonus()` |

---

# Part 3: Education ERP Issue Resolution

## 1. Report Sent to the Senior Engineer

The **previous issues** were written in a report and **sent to the senior software engineer**.

| Item | Details |
|------|---------|
| Sent to | [Senior software engineer's name] |
| Date sent | [Date] |
| Sent by | [Your name] |
| Channel | [Email / chat / ticket] |
| Attachments | [Screenshots, Network tab details, test report] |

**Issues in the report**

| ID | Issue | Area | Severity |
|----|-------|------|----------|
| ISSUE-01 | **Fee heads "Configure (1)"** loads a live preview (iframe) in an **infinite loop**, instead of the configuration form | Smart Institution Setup | High |
| ISSUE-02 | **"Unable to validate onboarding status right now"** when saving an accounting period | Fees & Accounts, Institution COA & Periods | High |
| ISSUE-03 | **Header layout breaks** at Tablet and Desktop sizes because of `display: flex` | UI / Responsive layout | Medium |
| ISSUE-04 | A **Teacher** account is not available in **class routine and mark entry** until the teacher is **registered as an employee** in HR and Payroll | User management, HR and Payroll | Medium |

---

## 2. Discussion and Solving Together

The issues were **discussed with the senior engineer** and **solved together**.

| Issue | Root cause (found in the discussion) | Solution applied | Done by |
|-------|--------------------------------------|------------------|---------|
| ISSUE-01 | [ ] | [ ] | [ ] |
| ISSUE-02 | [ ] | [ ] | [ ] |
| ISSUE-03 | [ ] | [ ] | [ ] |
| ISSUE-04 | [ ] | [ ] | [ ] |

**Discussion notes**

| Topic | Notes |
|-------|-------|
| How the issue was reproduced | [ ] |
| What the senior engineer checked (code, API, database, Network tab) | [ ] |
| Why it happened | [ ] |
| How it was fixed | [ ] |
| Anything decided about the design (for example, the teacher and employee registration) | [ ] |
| What I learned from the discussion | [ ] |

---

## 3. Testing After the Fixes

After the fixes, each issue was **retested**.

| ID | Retest | Expected result | Actual result | Status |
|----|--------|-----------------|---------------|--------|
| ISSUE-01 | Click **Configure (1)** for **Fee heads** | The **configuration form** opens, with no endless preview or repeated warning | [ ] | [Pass / Fail] |
| ISSUE-01 | Configure and **save** the fee heads | The configuration is saved | [ ] | [ ] |
| ISSUE-02 | **Save period** in Institution COA & Periods | The period is saved, **without** the onboarding error | [ ] | [ ] |
| ISSUE-03 | Check the **header** at **Tablet** size | The layout is correct | [ ] | [ ] |
| ISSUE-03 | Check the **header** at **Desktop** size | The layout is correct | [ ] | [ ] |
| ISSUE-04 | Register the teacher in **HR and Payroll**, then open **class routine** | The teacher can be selected | [ ] | [ ] |
| ISSUE-04 | Open **mark entry** as the teacher | The teacher can enter marks | [ ] | [ ] |

**Regression check** (the modules that worked before must still work)

| Module | Result |
|--------|--------|
| Attendance & Classes (take attendance) | [ ] |
| Exams & Results (marks entry) | [ ] |
| Fees & Accounts (setup, invoices) | [ ] |
| Audit & Reporting (audit logs) | [ ] |
| Communication & Documents (notices, circulars) | [ ] |

**Result:** [All issues fixed / Some issues remain: ...]

---

## 4. Lessons Learned

| Lesson | Detail |
|--------|--------|
| **Report clearly** | Steps, expected and actual result, and evidence (screenshots and the Network tab) help the engineer solve the issue faster |
| **Find the root cause** | Understanding **why** it happened (architecture, data flow, and rules) matters more than the symptom |
| **Work with the senior engineer** | Discussing the issue together teaches the design and the reasons behind it |
| **Always retest** | Test the fix **and** check that nothing else broke (regression) |
| **Know the architecture** | Multi-tenancy, RBAC, middleware, and the data flow explain **why** the platform behaves the way it does |
| [Your own lessons] | [ ] |

---

# Summary

**Education ERP: architecture, data flow, and business logic**
- **Multi-tenancy:** one application serves many institutes (**tenants**). Their data is separated, usually by a **`TenantId`** on every row, and **isolation** is enforced centrally.
- **Data flow:** setup (program, class, batch, section, curriculum), then **people** (students, and employees who are teachers), then **routine, marks, and results**, and the **fees to accounts** flow. Every step depends on the previous one.
- **RBAC:** access depends on the **role** (TenantAdmin, Teacher, Student). The **backend must enforce it** (401 and 403), because hiding a menu in the frontend is **not** security.
- **Middleware:** code in the **request pipeline** (authentication, tenant resolution, authorization, logging) that runs **before** the endpoint.
- **Network tab:** shows the **request, the response, the status code, and the headers**, and is the main tool to trace the **frontend to backend connection** and to debug issues.

**C# OOP recap**
- **Basics:** class and object, fields (`private` data) and properties (controlled access), methods, constructors (set up an object) and destructors (cleanup by the garbage collector, rarely needed, `IDisposable` for predictable cleanup), and `this` (the current object).
- **Four pillars:** **Encapsulation** (hide data), **Inheritance** (reuse), **Polymorphism** (one call, many behaviors), **Abstraction** (hide details).

**Education ERP issue resolution**
- The **issue report** was sent to the senior software engineer, the issues were **solved together**, and the fixes were **retested** (with a **regression check**).
- Reporting clearly, finding the **root cause**, and **retesting** are the key steps.