# 7-Minute Evaluator Demo Script (`Rasoi Royale Catering`)

**Preparation (before evaluator arrives):**
1. Run `.\scripts\setup.ps1` and `dotnet run --project src/CateringSystem/CateringSystem.csproj`.
2. Open the browser to `https://localhost:xxxx/` (or `http://localhost:xxxx/`).

---

## Minute 0:00 – 1:30 | Public Website & Catalog
1. Show the **Home** page (`/`): point out the Rasoi Royale brand palette (`#0F4A40` deep green, `#E3A72F` saffron), featured services, and per-plate packages.
2. Click **Menu** (`/Home/Menu`) and filter by *Starters* and *Main Course*.
3. Click **Packages** (`/Home/Packages`) and click **Choose package** on **Gold** (₹750 / plate).

## Minute 1:30 – 3:00 | Online Booking & Tracking
1. On `/Booking/Create`, show that **Gold** is pre-selected. Enter:
   - Name: `Rohan Verma`
   - Email: `rohan.verma@example.com`
   - Phone: `9811122233`
   - Event Type: `Wedding`
   - Event Date: *(select a date 20 days from today)*
   - Guests: `250` (point out live estimate: `₹1,87,500.00`)
   - Address: `Heritage Lawn, Raj Nagar, Ghaziabad`
2. Submit and show the **Confirmation** page with `BMC-YYYYMMDD-XXXX` and **Pending** status. Copy the reference.
3. Open **Track Booking** (`/Booking/Track`), enter the copied reference + `rohan.verma@example.com`, and verify it shows **Pending**.

## Minute 3:00 – 4:00 | Contact Form & Security Check
1. Open **Contact** (`/Contact`), submit a short inquiry, and show the confirmation alert.
2. Try navigating directly to `/Admin` in a private/unauthenticated window (or before login) to demonstrate automatic redirect to `/Account/Login?ReturnUrl=%2FAdmin`.

## Minute 4:00 – 6:00 | Admin Portal & Booking Workflow
1. Log in as `admin` with the local-dev password.
2. Show the **Dashboard** (`/Admin`): KPI counters, Chart.js status chart, upcoming 30-day events, and recent bookings.
3. Go to **Bookings** (`/Admin/Bookings`), search for `Rohan Verma`, open **Manage**, and click **Mark as Confirmed**.
4. Click **Export CSV** to demonstrate filtered export.
5. Open **Customers** (`/Admin/Customers`) → **History** for `Rohan Verma`, and **Messages** (`/Admin/Messages`) to mark the contact inquiry as Read.

## Minute 6:00 – 7:00 | Persistence & Tests
1. Return to **Track Booking** (`/Booking/Track`) and look up the reference again to show it now reflects **Confirmed**.
2. Mention unit & SQL Server integration tests in `tests/CateringSystem.Tests/` and the 14 UML/ERD/DFD diagrams in `docs/diagrams/png/`.
