# Inventory Management System

A **Windows desktop Inventory Management System** built with **WPF (.NET Framework 4.6.2)** and **SQLite**, designed for **enterprise internal use** and **open-source extensibility**.

The system focuses on **asset accountability**, **employee assignment**, and **immutable asset history tracking**.

---

## ?? Scope & Goals

### Primary Goals
- Centralized inventory control
- Clear ownership of assets
- Full historical traceability
- Simple and reliable UI for enterprise users

### Non-Goals
- Cloud hosting (desktop-first design)
- Real-time distributed synchronization (future roadmap)

---

## ? Key Features

### Asset Management
- **Primary Assets**
  - One unique inventory number per asset
- **Secondary Assets**
  - Multiple identical items share one inventory number  
  - Example: Chairs (22 units > 1 inventory number)

### Employee Management
- Full Name
- Job Title / Position

### Asset Assignment
- Assign assets to employees
- Reassign assets at any time
- Optional transfer notes/comments

### Immutable History Tracking (Enterprise-grade)
Every change is permanently recorded:
- Asset inventory number
- Asset type
- Assignment date
- Previous employee
- New employee
- Comment

> ?? History records are append-only and never deleted

### Search & Audit
- View complete history by:
  - Inventory number
  - Employee
- Audit-ready asset movement tracking

---

## ??? Data Model (High-level)

Core entities:
- Employee
- Asset
- AssetAssignment
- AssignmentHistory

? Normalized schema  
? Referential integrity  
? Audit-friendly design  

### Requirements
- Windows 10+
- Visual Studio 2019+
- .NET Framework 4.6.2
- SQLite

