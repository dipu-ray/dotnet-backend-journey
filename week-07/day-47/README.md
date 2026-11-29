# C# OOP Recap and Education ERP (SaaS) Platform Testing

**Date:** 29 November 2026

Today's work:

1. **Short recap of C# OOP:** class, method, fields, properties, and constructor
2. **Education ERP and SaaS platform:** testing and understanding how it works, from signup to the student result

> **Note:** I do not have the name of the platform or the exact screens, so Part 2 explains how an education ERP is organized, and has **fill-in spaces** (`[ ... ]`) for what you saw and entered. The table names in the SQL example are **assumptions**.

## Table of Contents
- [Part 1: C# OOP Recap in Short](#part-1-c-oop-recap-in-short)
- [Part 2: Education ERP and SaaS Platform](#part-2-education-erp-and-saas-platform)
  - [1. Overview](#1-overview)
  - [2. What Was Tested](#2-what-was-tested)
  - [3. The Academic Structure](#3-the-academic-structure)
  - [4. Step-by-Step Workflow](#4-step-by-step-workflow)
  - [5. Marksheet and Student Result](#5-marksheet-and-student-result)
  - [6. How the Data Is Connected](#6-how-the-data-is-connected)
  - [7. Observations, Questions, and Next Steps](#7-observations-questions-and-next-steps)
- [Summary](#summary)

---

# Part 1: C# OOP Recap in Short

## The Terms

| Term | Meaning | Example |
|------|---------|---------|
| **Class** | A **blueprint** that describes data and actions | `Student` |
| **Object** | A real **instance** made from the class with `new` | `new Student("Rahim", 85)` |
| **Field** | A **variable inside a class** that stores data (usually `private`) | `private decimal marks;` |
| **Property** | **Controlled access** to a field, with `get` and `set` | `public decimal Marks { get; set; }` |
| **Method** | A **named block of code** that does an action | `GetGrade()` |
| **Constructor** | A special method that **runs when an object is created** and sets the starting values | `public Student(string name, decimal marks)` |

## Method vs Constructor

| | Method | Constructor |
|---|--------|-------------|
| Name | **Any name** | **Same as the class** |
| Return type | Has one (`void`, `int`, ...) | **None** |
| When it runs | When you **call** it | **Automatically** at `new` |
| Purpose | Do an action | **Set up** the new object |
| Calls | As many as needed | Once for each object |

## Field vs Property

| | Field | Property |
|---|-------|----------|
| What it is | A variable that stores the data | A **gate** to the data |
| Visibility | Usually **`private`** | Usually **`public`** |
| Can validate the value? | No | **Yes**, inside `set` |
| Example | `private decimal marks;` | `public decimal Marks { get; set; }` |

## All Together

```csharp
using System;

class Student
{
    // Fields (private data)
    private string name;
    private decimal marks;

    // Properties (controlled access to the fields)
    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                name = value;
            }
        }
    }

    public decimal Marks
    {
        get { return marks; }
        set
        {
            if (value >= 0 && value <= 100)
            {
                marks = value;
            }
        }
    }

    // Constructor (sets the starting values)
    public Student(string name, decimal marks)
    {
        Name = name;
        Marks = marks;
    }

    // Methods (actions)
    public string GetGrade()
    {
        if (marks >= 80) return "A+";
        if (marks >= 70) return "A";
        if (marks >= 40) return "Pass";
        return "Fail";
    }

    public void Display()
    {
        Console.WriteLine($"{Name}: {Marks} ({GetGrade()})");
    }
}

class Program
{
    static void Main()
    {
        Student s1 = new Student("Rahim", 85);     // constructor runs
        s1.Display();

        s1.Marks = 150;                            // rejected by the property
        s1.Display();

        s1.Marks = 72;                             // accepted
        s1.Display();

        Student s2 = new Student("Karim", 35);
        s2.Display();
    }
}
```

**Output**
```
Rahim: 85 (A+)
Rahim: 85 (A+)
Rahim: 72 (A)
Karim: 35 (Fail)
```

| Concept | Where |
|---------|-------|
| **Class** | `class Student` |
| **Fields** | `private string name;` and `private decimal marks;` |
| **Properties** | `Name` and `Marks`, with validation in `set` (marks outside 0 to 100 are rejected) |
| **Constructor** | `Student(string name, decimal marks)`, which runs at `new` and uses the properties |
| **Methods** | `GetGrade()` and `Display()` |
| **Objects** | `s1` and `s2`, each with its own data |

---

# Part 2: Education ERP and SaaS Platform

## 1. Overview

| Field | Details |
|-------|---------|
| Platform | [Name of the Education ERP] |
| Type | **SaaS**: used in the browser, with a subscription, and each institute's data is kept separate |
| Date tested | 29 November 2026 |
| Plan used | [Free trial / Demo / Paid] |
| Purpose | Test and understand how the platform works: from signup to the **student result** |

**What an Education ERP does:** it manages an institute's **academic structure** (programs, classes, batches, sections, subjects), its **students**, and the work that follows (attendance, fees, exams, **results and marksheets**) in **one system**.

---

## 2. What Was Tested

| # | Task | Status | Notes |
|---|------|--------|-------|
| 1 | **Signup** | [Done] | [ ] |
| 2 | **Initial setup** | [Done] | [ ] |
| 3 | **Add program** | [Done] | [ ] |
| 4 | **Add class** | [Done] | [ ] |
| 5 | **Add batches** | [Done] | [ ] |
| 6 | **Add section** | [Done] | [ ] |
| 7 | **Create curriculum** | [Done] | [ ] |
| 8 | **Add student** | [Done] | [ ] |
| 9 | **Find marksheet or student result** | [Done] | [ ] |

---

## 3. The Academic Structure

The platform builds the institute **from the top down**. Each level lives inside the one above it.

```
Institute (the account created at signup)
   └── Program
         └── Class
               ├── Batch
               │     └── Section
               └── Curriculum (the subjects of the class)

Student  ->  belongs to a Program, Class, Batch, and Section
```

| Term | Meaning | Example |
|------|---------|---------|
| **Program** | The main course or stream of study | `BSc in CSE`, `Science`, `Primary` |
| **Class** | A level inside a program (a class, year, or semester) | `Class 9`, `1st Semester` |
| **Batch** | The group of students who start in the **same year or session** | `Batch 2026` |
| **Section** | A smaller division of a class or batch, to keep groups manageable | `Section A`, `Section B` |
| **Curriculum** | The **subjects or courses** taught in a class, with their details | Bangla, English, Math |
| **Student** | The person who is **admitted** into a program, class, batch, and section | Rahim, Roll 1 |

> Names differ between institutes. A school says **class**, a university says **semester** or **year**. The **hierarchy** is the same.

**Why the order matters**

| To create | You first need |
|-----------|----------------|
| A **class** | A **program** |
| A **batch** | A **program** (and class, depending on the platform) |
| A **section** | A **class** and a **batch** |
| A **curriculum** | A **class** (to attach the subjects to) |
| A **student** | The program, class, batch, and section to place the student in |
| A **marksheet** | **Students**, a **curriculum**, and **entered marks** |

---

## 4. Step-by-Step Workflow

### Step 1: Signup

| Item | Details |
|------|---------|
| What it is | Creating the **institute's account** on the platform |
| Usual fields | Institute name, your name, email or phone, password |
| Checks | Email or phone **verification**, accepting the terms |
| After signup | A **dashboard** or a **setup wizard** appears |
| What I saw | [ ] |

### Step 2: Initial setup

| Item | Details |
|------|---------|
| What it is | The **basic settings** of the institute |
| Usual items | Institute profile (name, logo, address, contact), **academic year or session**, **grading scale**, **users and roles**, preferences |
| What I set | [ ] |

### Step 3: Add program

| Item | Details |
|------|---------|
| What it is | Creating a **program** (for example `BSc in CSE`) |
| Usual fields | Program name, code, duration, description |
| What I added | [ ] |

### Step 4: Add class

| Item | Details |
|------|---------|
| What it is | Creating the **classes** (or years, or semesters) **inside** the program |
| Usual fields | Class name, program, order or level |
| What I added | [ ] |

### Step 5: Add batches

| Item | Details |
|------|---------|
| What it is | Creating a **batch**: the group that starts in a given year or session |
| Usual fields | Batch name, year or session, start and end dates |
| What I added | [ ] |

### Step 6: Add section

| Item | Details |
|------|---------|
| What it is | Dividing a class or batch into **sections** (`A`, `B`, ...) |
| Usual fields | Section name, class, batch, capacity, class teacher |
| What I added | [ ] |

### Step 7: Create curriculum

| Item | Details |
|------|---------|
| What it is | Defining the **subjects or courses** of each class |
| Usual fields | Subject name, code, **credit or full marks**, pass marks, teacher, type (theory, practical) |
| Result | Every class has its **list of subjects**, which is later used for **marks entry and the marksheet** |
| What I added | [ ] |

### Step 8: Add student

| Item | Details |
|------|---------|
| What it is | **Admitting a student** and placing them in the structure |
| Usual fields | Name, date of birth, gender, contact, **guardian information**, address, photo, documents |
| **Academic placement** | **Program, class, batch, section**, and **roll or ID number** |
| Ways to add | One by one with a **form**, or in bulk with an **import file** (CSV or Excel) |
| Checks | Required fields, a **unique** ID or roll, and no duplicates |
| What I added | [Number of students and how] |

---

## 5. Marksheet and Student Result

After the students and the curriculum exist, the result is found from the **marks**.

### How a result is produced

```
Curriculum (subjects)  +  Students  +  Marks entered for an exam  ->  Marksheet / Result
```

| Stage | What happens |
|-------|--------------|
| 1 | An **exam** is set up (for example a half-yearly exam) for a class |
| 2 | **Marks are entered** for each student, subject by subject |
| 3 | The platform **calculates** totals, percentage, **grade and GPA**, and **pass or fail** |
| 4 | The **marksheet or result** can be viewed, printed, or exported |

### Where to find it

| Item | Details |
|------|---------|
| Module | Usually **Results**, **Marksheet**, or **Exams** |
| Select | **Program, class, batch, section, and exam** |
| Then | Choose a **student** (or the whole section) |
| Options | View, **print**, **download as PDF**, export |
| What I did | [ ] |

### What a marksheet contains

| Part | Details |
|------|---------|
| Student information | Name, roll, program, class, batch, section |
| Exam | Exam name and year or session |
| Subject table | Subjects with **full marks, marks obtained, and grade** |
| Summary | **Total marks, percentage, GPA**, and the **final result** (passed or failed) |
| Extra | Position or rank, attendance, remarks, and signatures |

### Example marksheet (illustrative numbers)

| Student | Roll | Class | Batch | Section | Exam |
|---------|------|-------|-------|---------|------|
| Rahim | 1 | Class 9 | 2026 | A | Half-yearly |

| Subject | Full marks | Marks obtained | Grade |
|---------|-----------:|---------------:|-------|
| Bangla | 100 | 80 | A+ |
| English | 100 | 72 | A |
| Math | 100 | 90 | A+ |
| **Total** | **300** | **242** | |

**Percentage:** `242 / 300 x 100 = 80.67%`. **Result:** Passed.

---

## 6. How the Data Is Connected

Behind the screens is a **database**. The structure above can be seen as tables linked by IDs.

| Table (example name) | Stores | Linked to |
|----------------------|--------|-----------|
| `Programs` | Programs | |
| `Classes` | Classes | `ProgramId` |
| `Batches` | Batches | `ProgramId` |
| `Sections` | Sections | `ClassId`, `BatchId` |
| `Subjects` (curriculum) | Subjects with full marks | `ClassId` |
| `Students` | Students | `ProgramId`, `ClassId`, `BatchId`, `SectionId` |
| `Exams` | Exams | `ClassId` |
| `Marks` | Marks of each student in each subject of an exam | `StudentId`, `SubjectId`, `ExamId` |

```
Programs (1) ----< Classes (1) ----< Subjects
Classes  (1) ----< Sections >---- (1) Batches
Sections (1) ----< Students (1) ----< Marks >---- (1) Subjects
```

### Finding a student's marksheet with SQL

> **Assumption:** the tables and columns are named as in the table above. Replace them with the real names.

```sql
DECLARE @StudentId INT = 0;      -- the student
DECLARE @ExamId    INT = 0;      -- the exam

-- Subject-wise marks
SELECT
    st.RollNo,
    st.Name              AS StudentName,
    sb.SubjectName,
    sb.FullMarks,
    m.MarksObtained
FROM Students st
INNER JOIN Marks    m  ON m.StudentId = st.Id
INNER JOIN Subjects sb ON sb.Id = m.SubjectId
WHERE st.Id = @StudentId
  AND m.ExamId = @ExamId
ORDER BY sb.SubjectName;

-- Total and percentage
SELECT
    SUM(m.MarksObtained) AS TotalObtained,
    SUM(sb.FullMarks)    AS TotalFullMarks,
    CAST(SUM(m.MarksObtained) * 100.0 / SUM(sb.FullMarks) AS DECIMAL(5, 2)) AS Percentage
FROM Marks m
INNER JOIN Subjects sb ON sb.Id = m.SubjectId
WHERE m.StudentId = @StudentId
  AND m.ExamId = @ExamId;
```

For the example above, the second query gives `242`, `300`, and `80.67`.

---

## 7. Observations, Questions, and Next Steps

### Observations

| Area | What I noticed |
|------|----------------|
| Ease of setup | [ ] |
| Order of setup (what must be created first) | [ ] |
| Student add (form and import) | [ ] |
| Marksheet and result features | [ ] |
| Problems or errors | [ ] |
| Good features | [ ] |
| Missing features | [ ] |

### Questions to ask

- [ ] Can the **grading scale** and the **result rules** be changed?
- [ ] Can **students be imported** in bulk, and in which format?
- [ ] Can the **marksheet design** be customized and printed?
- [ ] How are **users and roles** set up (admin, teacher, student, guardian)?
- [ ] Where is the data stored, and how are **backups** handled?
- [ ] [Your question]

### Next steps

- [ ] Enter **marks** for an exam and check the **marksheet** for several students
- [ ] Try the other modules (attendance, fees, exams, reports)
- [ ] Compare the platform with the other systems studied before
- [ ] Write down what is **missing** and what could be **customized**

---

# Summary

**C# OOP recap**
- A **class** is a blueprint, and an **object** is an instance made with `new`.
- **Fields** store data (`private`). **Properties** give **controlled access** with `get` and `set`, and can **validate** values.
- **Methods** are actions. A **constructor** has the **class name**, **no return type**, and runs **automatically** at `new` to set the starting values.

**Education ERP and SaaS platform**
- An Education ERP is built **from the top down**: **Program, Class, Batch, Section, and Curriculum**, and then **Students** are placed in it.
- The **order matters**: each level needs the one above it, and a **marksheet** needs **students**, a **curriculum**, and **entered marks**.
- The workflow tested: **signup, initial setup, add program, add class, add batches, add section, create curriculum, add student, and find the marksheet or student result**.
- A **marksheet** shows the student information, the **subject-wise marks and grades**, the **total, percentage, GPA**, and the **final result**.
- Behind the screens, the data sits in **linked tables**, so the marksheet can also be found with **SQL** (`Students`, `Marks`, `Subjects`).