# IT410 Week 8 – Entity Framework Core Relationships

This console application demonstrates the three main relationship types in Entity Framework Core using SQLite.

## Relationship Types Demonstrated

### 1. One-to-One – `Student` ↔ `StudentProfile`
Each `Student` has exactly one `StudentProfile` that stores their major, GPA, and enrollment date.

```
Student ──────── StudentProfile
(StudentId)      (StudentId FK)
```

### 2. One-to-Many – `Course` → `Enrollment[]` and `Student` → `Enrollment[]`
A single `Course` can have many `Enrollment` records.  
A single `Student` can have many `Enrollment` records.

```
Student ─┐
          ├──── Enrollment (join entity with Grade, EnrolledOn)
Course  ─┘
```

### 3. Many-to-Many – `Student` ↔ `Course` (via `Enrollment`)
Students can be enrolled in many courses and courses can have many students.  
The `Enrollment` entity is the explicit join table and carries extra payload data (Grade).

## Project Structure

```
Week8Demo/
├── Models/
│   ├── Student.cs          # One-to-one + one-to-many navigation
│   ├── StudentProfile.cs   # Dependent end of one-to-one
│   ├── Course.cs           # One-to-many navigation
│   └── Enrollment.cs       # Explicit join entity (many-to-many)
├── AppDbContext.cs          # Fluent API configuration + seed data
└── Program.cs              # Demo queries for all relationship types
```

## Running the Demo

```bash
cd Week8Demo
dotnet run
```

The app creates a fresh SQLite database (`week8demo.db`) on each run, seeds it with data, and then executes five demo sections:

1. **One-to-One** – load students with their profiles using `Include`
2. **One-to-Many** – load courses with enrolled students using `Include` / `ThenInclude`
3. **Many-to-Many** – load students with all their courses using `Include` / `ThenInclude`
4. **Insert** – add a new student, profile, and enrollment in one operation
5. **Projection** – LINQ `Select` projection showing course-count per student

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
