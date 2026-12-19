# System & Database Diagrams — Catering Management and Online Booking System

All 14 diagrams are generated from the implemented `CateringSystem` codebase (`Models/`, `Data/`, `Services/`, `Controllers/`, `Areas/Admin/`). Editable sources live in `source/`, vector outputs in `svg/`, and print-ready raster outputs (300 DPI) in `png/`.

## Render Commands

```powershell
# Render all 12 PlantUML diagrams to SVG and PNG
java -DGRAPHVIZ_DOT=tools/graphviz/Graphviz-12.2.1-win64/bin/dot.exe -jar tools/plantuml.jar -tsvg -o ../svg docs/diagrams/source/*.puml
java -DGRAPHVIZ_DOT=tools/graphviz/Graphviz-12.2.1-win64/bin/dot.exe -jar tools/plantuml.jar -tpng -o ../png docs/diagrams/source/*.puml

# Render both Graphviz DOT Data Flow Diagrams to SVG and PNG
tools/graphviz/Graphviz-12.2.1-win64/bin/dot.exe -Tsvg docs/diagrams/source/04_dfd_level_0.dot -o docs/diagrams/svg/04_dfd_level_0.svg
tools/graphviz/Graphviz-12.2.1-win64/bin/dot.exe -Tpng docs/diagrams/source/04_dfd_level_0.dot -o docs/diagrams/png/04_dfd_level_0.png
tools/graphviz/Graphviz-12.2.1-win64/bin/dot.exe -Tsvg docs/diagrams/source/05_dfd_level_1.dot -o docs/diagrams/svg/05_dfd_level_1.svg
tools/graphviz/Graphviz-12.2.1-win64/bin/dot.exe -Tpng docs/diagrams/source/05_dfd_level_1.dot -o docs/diagrams/png/05_dfd_level_1.png
```

## Diagram Index

1. **System Architecture (`01_system_architecture`)**: Illustrates the three-tier architecture comprising the client browser tier (HTML5/CSS3/Bootstrap 5/Chart.js), the ASP.NET Core 8.0 MVC application tier (middleware, controllers, Razor views, DI services, EF Core, static files, and configuration), and the Microsoft SQL Server data tier (`CateringDB`).
2. **MVC Architecture (`02_mvc_architecture`)**: Traces the numbered 9-step HTTP request lifecycle through routing/middleware, thin controllers (`BookingController`, `HomeController`, `BookingsController`), validated ViewModels, injected services, `ApplicationDbContext`, and Razor views.
3. **ER Diagram (`03_er_diagram`)**: Crow's-foot Entity-Relationship diagram showing all 8 singular entities (`Admin`, `Customer`, `Category`, `MenuItem`, `Package`, `Service`, `Booking`, `ContactMessage`) and only the three real `DeleteBehavior.Restrict` relationships.
4. **DFD Level 0 (`04_dfd_level_0`)**: Context-level Data Flow Diagram depicting external entities (`Customer`, `Administrator`), central process `0.0 Catering Management and Online Booking System`, and data store `D1 CateringDB`.
5. **DFD Level 1 (`05_dfd_level_1`)**: Balanced decomposition of process `0.0` into processes `1.0` through `7.0` connected to data stores `D1` (`Admin`) through `D7` (`ContactMessage`).
6. **Use Case Diagram (`06_use_case`)**: Captures Customer and Administrator interactions, including the `<<include>>` relationship for live booking cost estimation, `<<extend>>` for CSV/print export, and the `[Authorize]` prerequisite for admin actions.
7. **Activity Diagram: Customer Booking (`07_activity_booking`)**: Swimlane activity flow across `Customer`, `Web Application`, and `SQL Server`, covering live estimate display, honeypot/rate-limit checks, transactional customer find-or-create, reference generation, and PRG confirmation.
8. **Sequence Diagram: Booking (`08_sequence_booking`)**: Time-ordered message exchange between Browser, `BookingController`, `BookingService`, `ApplicationDbContext`, and SQL Server, including validation, inactive-package fallback, and reference collision-loop alternatives.
9. **Sequence Diagram: Admin Login (`09_sequence_admin_login`)**: Details unauthenticated redirect to `/Account/Login`, `IMemoryCache` 5-failure 10-minute lockout, PBKDF2 `PasswordHasher<Admin>` verification, `LastLoginAt` update, cookie issuance, and POST logout.
10. **Class Diagram (`10_class_diagram`)**: Models the 8 domain entities, `BookingStatus` enum, `ApplicationDbContext`, all 7 service interfaces, `BookingStatusRules`, and key ViewModels with accurate navigation multiplicities.
11. **Database Schema Diagram (`11_database_schema`)**: Physical SQL Server schema showing exact column types, `IDENTITY(1,1)` PKs, `FK_*` constraints with `ON DELETE NO ACTION`, `IX_*` unique/non-unique indexes, `CK_*` check constraints, and `ROWVERSION`.
12. **Booking Workflow Flowchart (`12_booking_workflow`)**: State diagram of `BookingStatusRules` showing allowed transitions (`Pending → Confirmed/Rejected`, `Confirmed → Completed/Rejected`) and final states (`Rejected`, `Completed`) guarded by `RowVersion`.
13. **Admin Management Workflow (`13_admin_workflow`)**: End-to-end administrative workflow from authentication and dashboard analytics through parallel management of bookings, catalog items, customer histories, and contact messages.
14. **Application Navigation Flowchart (`14_navigation_flowchart`)**: Complete sitemap of all implemented public routes (`/`, `/Home/*`, `/Booking/*`, `/Contact`) and authenticated Admin routes (`/Account/*`, `/Admin/*`).
