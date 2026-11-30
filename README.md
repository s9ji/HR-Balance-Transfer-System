# HR Balance Transfer System | نظام نقل أرصدة الموارد البشرية وفتح السنوات المالية

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/Language-C%23%2012-green.svg)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server%20(2008--2022%2B)-red.svg)](https://www.microsoft.com/en-us/sql-server)
[![Platform](https://img.shields.io/badge/Platform-Windows%20Forms%20(Desktop)-lightgrey.svg)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![Status](https://img.shields.io/badge/Deployment-Enterprise%20Production%20Active-brightgreen.svg)]()

An enterprise-grade desktop application developed in **C# (.NET 8)** designed for corporate Human Resources and ERP operations. The system automates the annual fiscal year rollover, database replication, and employee vacation balance migration across Microsoft SQL Server databases.

> 🏢 **Production Status**: This software is actively deployed and used in enterprise operations to process yearly HR balance transfers, employee records migration, and opening balance reconciliation.

---

## 📌 Project Overview | نبذة عن النظام

نظام مكتبي مؤسسي مبني بلغة **C#** وإطار عمل **.NET 8** مخصص لشركات ومؤسسات الأعمال لإدارة مرحلة نهاية السنة المالية ونقل أرصدة نظام الموارد البشرية (HRMS). يقوم البرنامج بأتمتة نقل بيانات الموظفين، العقود، البدلات، الجزاءات، واحتساب وترحيل أرصدة الإجازات السنوية بدقة حسابية عالية من قاعدة بيانات السنة المنتهية إلى قاعدة بيانات السنة المالية الجديدة عبر خوادم **Microsoft SQL Server**.

---

## 🚀 Key Features | أبرز مميزات النظام

### 1. نقل أرصدة إجازات الموظفين (Employee Vacation Balances Rollover)
- احتساب الرصيد الافتتاحي المستحق لإجازات الموظفين عن السنة المنقضية بناءً على تاريخ التعيين، سجلات الحضور والانصراف، الإجازات المستنفدة، والإجازات بدون راتب.
- إنشاء وترحيل سجلات الأرصدة الجديدة تلقائياً إلى جدول `tblSPE_EmployeesVacationBalances` للسنة المالية الجديدة.
- تحديث وضبط السنوات المالية لنظام الموارد البشرية في جدول `tblSPE_Years`.

### 2. نقل كامل سجلات وأدلة الموارد البشرية (Comprehensive HR Data Migration)
- نقل وتكامل أكثر من 70 جدولاً من جداول الموارد البشرية تشمل:
  - سجلات الموظفين وبياناتهم الشخصية (`tblSPE_Employees`, `tblSPE_PersonalData`).
  - الهيكل الإداري والأقسام والوظائف (`tblSPE_Management`, `tblSPE_Departments`, `tblSPE_Jobs`).
  - لوائح البدلات والاستقطاعات وسجلات السلف (`tblSPE_EmployeesAllowances_Discounts`, `tblSPE_EmployeesAncestors`).
  - جداول الدوام والورديات وسجلات الأجهزة (`tblSPE_Schedules`, `tblSPE_Devices`).
  - التأمين الطبي والخدمات العائلية والدورات التدريبية (`tblSPE_HealthServices`, `tblSPE_Courses`).

### 3. دعم مرن لإنشاء قاعدة جديدة أو النقل لقاعدة سابقة (Flexible Transfer Modes)
- **وضع إنشاء قاعدة بيانات جديدة (New Database Mode)**:
  - توليد وتطبيق كامل البنية البرمجية (الجداول، العروض Views، الدوال Functions، والإجراءات Stored Procedures).
  - نقل بيانات الأدلة، ترحيل قيود الإقفال، وتوليد أرصدة الإجازات.
  - بناء العلاقات الخارجية (Foreign Keys) والتريجرات (Triggers) لضمان سلامة البيانات.
- **وضع النقل لقاعدة سابقة (Existing Database Mode)**:
  - فحص ذكي للبنية والتأكد من وجود جداول الموارد البشرية وتوليد أي جداول ناقصة تلقائياً (`IF NOT EXISTS`).
  - ترحيل البيانات دون تكرار أو مساس بالبيانات الموجودة مسبقاً.

### 4. التراجع التلقائي وسلامة البيانات (Automatic Rollback & Fault Tolerance)
- في حال إلغاء العملية من قِبل المستخدم أو حدوث أي خطأ قبل الوصول إلى نسبة 100%، يقوم النظام تلقائياً بالتراجع وحذف قاعدة البيانات الهدف غير المكتملة (`Auto-Rollback / Drop Database`) لحماية النظام من وجود بيانات معطوبة أو ناقصة.
- ميزة التحقق الذكي قبل البدء وتنبيه المستخدم في حال وجود قيود غير مرحلة أو تطابق القواعد.

### 5. التوافق العالي مع إصدارات SQL Server (Cross-Version Compatibility)
- دعم كامل للربط والنقل بين مختلف إصدارات **Microsoft SQL Server** من إصدار 2008 وحتى 2022 وما بعدها.
- استعلامات مبنية باستخدام Standard ANSI SQL ومحول ديناميكي لتفادي أي قيود توافق إصدارات.

---

## 🛠️ Architecture & Tech Stack | التقنيات المستخدمة

- **Programming Language**: C# 12
- **Framework**: .NET 8.0 Windows Desktop (WinForms)
- **Database Engine**: Microsoft SQL Server (2008, 2012, 2014, 2016, 2019, 2022)
- **Data Access & Ingestion**: `Microsoft.Data.SqlClient`, `SqlBulkCopy` for high-throughput batch operations.
- **Architecture**: Modular Service-Oriented Architecture (Orchestrator, DataTransferService, HrVacationTransferService, SchemaTransferService, AccountingTransferService).
- **Concurrency & Responsiveness**: Fully asynchronous (`async/await`) pipeline with non-blocking UI and `CancellationToken` support.

---

## 📂 Project Structure | هيكل المشروع

```text
F:\TransferBalanceHR\
├── TransferBalanceHR.sln           # Visual Studio Solution File
├── README.md                       # Documentation & Project Overview
├── .gitignore                      # Git Ignore Configuration
└── TransferBalanceHR.CSharp\       # Core Project Directory
    ├── Forms\                      # UI Forms (MainForm, Dialogs, Pre-checks)
    ├── Services\                   # Business Logic & Migration Pipelines
    │   ├── HrVacationTransferService.cs   # Vacation Balances Calculation & Transfer
    │   ├── DataTransferService.cs         # Master & HR Tables Streaming Transfer
    │   ├── SchemaTransferService.cs       # Dynamic Schema Scripting & DDL Execution
    │   ├── AccountingTransferService.cs   # Fiscal Period & Entries Closure
    │   └── TransferOrchestrator.cs        # Multi-stage Workflow Orchestration
    ├── Models\                     # Configuration, Options & Event Data Models
    └── Resources\                  # Icons & Assets
```

---

## 👨‍💻 Developer & Author | المطوّر

**Osama**  
Software Engineer  
Specialized in ERP Systems, Database Migration & Enterprise .NET Development.
