# Database Guide — `CateringDB` (Microsoft SQL Server)

## 1. Entity-Relationship Overview

```mermaid
erDiagram
    Customer ||--o{ Booking : "places (Restrict)"
    Package ||--o{ Booking : "selected in (Restrict)"
    Category ||--o{ MenuItem : "contains (Restrict)"
    Admin {
        int AdminId PK
        nvarchar Username UK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        bit IsActive
        datetime2 CreatedAt
        datetime2 LastLoginAt
    }
    Customer {
        int CustomerId PK
        nvarchar Name
        nvarchar Email UK
        nvarchar Phone
        nvarchar Address
        datetime2 CreatedAt
    }
    Category {
        int CategoryId PK
        nvarchar CategoryName UK
    }
    MenuItem {
        int MenuItemId PK
        int CategoryId FK
        nvarchar ItemName
        nvarchar Description
        decimal Price
        nvarchar ImagePath
        bit IsAvailable
    }
    Package {
        int PackageId PK
        nvarchar PackageName UK
        nvarchar Description
        decimal Price
        int MinGuests
        int MaxGuests
        bit IsActive
    }
    Service {
        int ServiceId PK
        nvarchar ServiceName UK
        nvarchar Description
        nvarchar ImagePath
        bit IsActive
    }
    Booking {
        int BookingId PK
        nvarchar BookingReference UK
        int CustomerId FK
        int PackageId FK
        nvarchar EventType
        date EventDate
        int Guests
        nvarchar Address
        nvarchar AdditionalRequirements
        nvarchar Status
        datetime2 CreatedAt
        datetime2 UpdatedAt
        rowversion RowVersion
    }
    ContactMessage {
        int MessageId PK
        nvarchar Name
        nvarchar Email
        nvarchar Phone
        nvarchar Message
        bit IsRead
        datetime2 CreatedAt
    }
```

## 2. Normalization Note (3NF)
- **1NF:** All columns are atomic; `BookingReference`, `Email`, and `Phone` store single values.
- **2NF:** Every table uses a single-column surrogate key (`INT IDENTITY(1,1)`), eliminating partial dependencies.
- **3NF:** Customer details (`Name`, `Email`, `Phone`) are separated from `Booking`, and `CategoryName` is separated from `MenuItem`, preventing transitive dependencies and update anomalies.

## 3. Data Dictionary & Constraints
All 8 tables use singular names, `DeleteBehavior.Restrict` (`ON DELETE NO ACTION`), and explicit constraint naming:
- **Unique Indexes:** `IX_Admin_Username`, `IX_Admin_Email`, `IX_Customer_Email`, `IX_Category_CategoryName`, `IX_MenuItem_CategoryId_ItemName`, `IX_Package_PackageName`, `IX_Service_ServiceName`, `IX_Booking_BookingReference`.
- **Check Constraints:** `CK_Admin_Email`, `CK_Customer_Email`, `CK_Customer_Phone`, `CK_MenuItem_Price`, `CK_Package_Price`, `CK_Package_MinGuests`, `CK_Package_MaxGuests`, `CK_Booking_Guests` (10–5000), `CK_Booking_Status`, `CK_ContactMessage_Email`, `CK_ContactMessage_Phone`.
- **Concurrency:** `Booking.RowVersion` (`ROWVERSION`) detects concurrent admin status updates.

## 4. Two Equivalent Setup Paths
1. **EF Core Migrations:** `dotnet ef database update --project src/CateringSystem/CateringSystem.csproj`
2. **Idempotent SQL Script:** Execute `database/CateringDB.sql` in SSMS or `sqlcmd`.

## 5. Backup, Restore & Sample Queries
- Backup & restore commands: [`database/CateringDB_Backup_Restore.sql`](../database/CateringDB_Backup_Restore.sql)
- Dashboard, JOIN, CRUD, and verification queries: [`database/CateringDB_Queries.sql`](../database/CateringDB_Queries.sql)
