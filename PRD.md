# Product Requirements Document: Mini Learning Management System

## Purpose

The Mini Learning Management System that allows a teacher to log in and manage and edit student records.

## Language, Framework, Version, and Application Type

* **Language:** C#
* **Framework:** .NET 10
* **Application Type:** Windows Forms desktop application
* **Development Environment:** Microsoft Visual Studio

## Custom Data Types

### Student Class

The `Student` class represents one student record and implicitly inherits from the C# `object` class.

The class contains:

* `StudentId` — integer containing the student's identification number
* `StudentName` — string containing the student's name
* `GPA` — double containing the student's grade point average

### Generic List

A generic `List<Student>` stores student records while the application is running.

## Preliminary Solution Structure

```text
Assignment 4.2
├── Program.cs
├── LoginForm.cs
├── LoginForm.Designer.cs
├── TeacherForm.cs
├── TeacherForm.Designer.cs
├── Student.cs
├── HighestGPAStudent.txt
└── PRD.md
```

The `LoginForm` checks the user ID 

The `TeacherForm` allows the teacher to add, display, and delete student records. 

## External Resources Required

No database, Azure service, or external API is required.

Required software:

* Microsoft Visual Studio
* .NET 10 SDK

## Planned Development Time

**Total planned development time: 8 hours**
