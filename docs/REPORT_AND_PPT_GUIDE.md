# Project Report & PPT Mapping Guide — MCA Mini Project (BMC-353)

## 1. Report Chapter & PPT Slide Mapping

| Artifact / Diagram | Project Report Chapter | PPT Slide |
|---|---|---|
| Problem Statement, Objectives & Brand (`README.md`) | Chapter 1: Introduction | Slide 2–3 |
| Tech Stack & Environment (`ASSUMPTIONS.md`, `Program.cs`) | Chapter 2: Feasibility Study | Slide 4 |
| Synopsis vs Enhancements Table (`README.md`) | Chapter 3: Software Requirements Specification (SRS) | Slide 5 |
| `01_system_architecture.png`, `02_mvc_architecture.png` | Chapter 4: System Design | Slide 6 |
| `04_dfd_level_0.png`, `05_dfd_level_1.png` | Chapter 4: System Design (DFDs) | Slide 7 |
| `06_use_case.png`, `07_activity_booking.png`, `08_sequence_booking.png`, `09_sequence_admin_login.png` | Chapter 4: System Design (UML) | Slide 8 |
| `10_class_diagram.png`, `12_booking_workflow.png`, `13_admin_workflow.png`, `14_navigation_flowchart.png` | Chapter 4: System Design (Workflows) | Slide 9 |
| `03_er_diagram.png`, `11_database_schema.png`, `DATABASE_GUIDE.md`, `CateringDB.sql` | Chapter 5: Database Design | Slide 10 |
| Controllers, Services, Views, `SECURITY_NOTES.md` | Chapter 6: Implementation & Security | Slide 11 |
| `TEST_REPORT.md`, `tests/CateringSystem.Tests/` | Chapter 7: Testing | Slide 12 |
| `USER_MANUAL.md`, `DEMO_SCRIPT.md` | Chapter 8: User Walkthrough / Screenshots | Slide 13 |
| Conclusion & Future Scope | Chapter 9: Conclusion & Future Scope | Slide 14 |

---

## 2. 14-Slide PPT Outline

1. **Slide 1 — Title Slide:** *Catering Management and Online Booking System (Rasoi Royale Catering)* | MCA Mini Project (BMC-353) | AKTU / Integrated Academy of Management and Technology, Ghaziabad.
2. **Slide 2 — Introduction & Problem Statement:** Challenges of manual catering inquiries, package comparisons, and booking status follow-ups.
3. **Slide 3 — Objectives & Scope:** Seamless online booking for customers; centralized catalog, booking workflow, customer history, and inbox for admins.
4. **Slide 4 — Feasibility & Technology Stack:** ASP.NET Core 8.0 MVC, C#, EF Core 8.0, Microsoft SQL Server, Bootstrap 5 (locally vendored).
5. **Slide 5 — SRS & Feature Breakdown:** 10 core synopsis modules + clearly labelled Enhancements (tracking, live estimate, Chart.js, CSV export, rate limiting).
6. **Slide 6 — System & MVC Architecture:** 3-tier architecture (`01_system_architecture.png`) and thin-controller/DI-service request lifecycle (`02_mvc_architecture.png`).
7. **Slide 7 — Data Flow Diagrams:** Context DFD Level 0 (`04_dfd_level_0.png`) and balanced Level 1 (`05_dfd_level_1.png`).
8. **Slide 8 — UML Behavioral Diagrams:** Use Case (`06_use_case.png`), Booking Sequence (`08_sequence_booking.png`), and Admin Login Sequence (`09_sequence_admin_login.png`).
9. **Slide 9 — Class & Workflow Diagrams:** Class Diagram (`10_class_diagram.png`) and `BookingStatusRules` State Workflow (`12_booking_workflow.png`).
10. **Slide 10 — Database Design (3NF):** ER Diagram (`03_er_diagram.png`) and Physical Schema (`11_database_schema.png`) with 8 singular tables and `DeleteBehavior.Restrict`.
11. **Slide 11 — Security & Implementation Highlights:** PBKDF2 hashing, 5-attempt lockout, global anti-forgery, CSP, magic-byte upload check, CSV formula neutralization.
12. **Slide 12 — Testing & Quality Assurance:** 36/36 xUnit unit tests passing, SQL Server integration test suite (`CateringDB_Test`), `-warnaserror` clean build.
13. **Slide 13 — Live Demo / Application Walkthrough:** Customer booking + tracking flow and Admin Dashboard + status transition walkthrough.
14. **Slide 14 — Conclusion & Future Scope:** Summary of deliverables and planned future enhancements.

---

## 3. Future Scope (5 Concise Lines)
1. **Online Payment Gateway Integration:** Integrate UPI/card checkout for booking advance deposits and automated payment receipts.
2. **Automated Email & SMS Notifications:** Send instant confirmation, status-change, and event-reminder alerts to customers.
3. **Role-Based Multi-Admin Access:** Support separate Manager, Kitchen Coordinator, and Super-Admin roles with audit logs.
4. **Automated GST Invoicing:** Generate downloadable PDF tax invoices with itemized per-plate and live-counter charges.
5. **Event Calendar & Capacity Availability:** Display real-time date availability and kitchen slot limits on the booking calendar.
