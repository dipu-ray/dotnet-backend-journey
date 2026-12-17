# Education ERP Architecture Study, C# OOP Recap, and Issue Resolution

**Date:** 2 December 2026

Today's work:

1. **Education ERP:** understanding the **architecture, data flow, and business logic**
2. **C# OOP recap:** the basics and the four pillars
3. **Education ERP issues:** report sent to the senior software engineer, solved together, and retested

> **Note:** I do not have the platform's source code or database, so Part 1 explains the **standard architecture** used by multi-tenant SaaS platforms, and marks what must be **confirmed** against the real system.

## Table of Contents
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
- [Summary](#summary)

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

---

## 2. Data Flow in the Modules (Entity Relationships)

### The entities by area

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

| Status code | Meaning |
|-------------|---------|
| **200 / 201** | Success (OK / created) |
| **400** | Bad request: invalid data |
| **401** | Not authenticated |
| **403** | Not allowed (role) |
| **404** | Not found |
| **500** | **Server error**: a bug or failure on the backend |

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

---

# Part 3: Education ERP Issue Resolution

## 1. Report Sent to the Senior Engineer

The **previous issues** were written in a report and **sent to the senior software engineer**.

| Item | Details |
|------|---------|
| Sent to | Sr. Software Engineer |
| Date sent | 2 December 2026 |
| Sent by | Dipu Ray |
| Channel | Email |
| Attachments | Screenshots with test report |

**Issues in the report**

| ID | Issue | Area | Severity |
|----|-------|------|----------|
| ISSUE-01 | **Fee heads "Configure (1)"** loads a live preview (iframe) in an **infinite loop**, instead of the configuration form | Smart Institution Setup | High |
| ISSUE-02 | **"Unable to validate onboarding status right now"** when saving an accounting period | Fees & Accounts, Institution COA & Periods | High |
| ISSUE-03 | **Header layout breaks** at Tablet and Desktop sizes because of `display: flex` | UI / Responsive layout | Medium |
| ISSUE-04 | A **Teacher** account is not available in **class routine and mark entry** until the teacher is **registered as an employee** in HR and Payroll | User management, HR and Payroll | Medium |

Discussion and solving together and testing after the fixes all modules.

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