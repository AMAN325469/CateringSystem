# User Manual — Rasoi Royale Catering

## 1. Customer Walkthrough

### 1.1 Browsing Services, Menu & Packages
1. Open the home page (`/`). Use the top navigation bar to explore **About Us**, **Services**, **Menu**, **Packages**, and **Gallery**.
2. On **Menu** (`/Home/Menu`), click any category tab (*Starters*, *Main Course*, *Breads & Rice*, *Desserts*, *Beverages*) to filter dishes.
3. On **Gallery** (`/Home/Gallery`), click any card to open the keyboard-accessible lightbox preview.
4. On **Packages** (`/Home/Packages`), click **Choose package** to jump directly to the booking form with that package pre-selected.

### 1.2 Submitting an Online Event Booking (`/Booking/Create`)
1. Enter your **Full Name**, **Email Address**, **10-Digit Mobile Number**, **Event Type**, **Event Date** (today or future), **Number of Guests** (10–5000), **Catering Package**, and **Event Venue Address**.
2. As you select a package and enter guest count, the **Estimated Amount** panel updates automatically (`Guests × Price Per Plate`).
3. If your guest count falls outside the selected package's typical range, a soft advisory banner appears without blocking submission.
4. Click **Submit Booking Request** to receive your unique reference (`BMC-YYYYMMDD-XXXX`) in **Pending** status. Use **Print Confirmation** for a clean printout.

### 1.3 Tracking a Booking (`/Booking/Track`)
1. Open **Track Booking** from the navbar.
2. Enter your **Booking Reference** and the **Email Address** used during booking, then click **Check Status**.

### 1.4 Sending a Contact Inquiry (`/Contact`)
1. Open **Contact** from the navbar, fill in your name, email, optional 10-digit phone, and message, and click **Send Message**.

---

## 2. Administrator Walkthrough

### 2.1 Signing In (`/Account/Login`)
1. Click **Admin Portal** in the footer or navigate to `/Account/Login`.
2. Enter your administrator username and password. Five consecutive failed attempts lock the account for 10 minutes.

### 2.2 Dashboard (`/Admin`)
- View KPI counters (Total, Pending, Confirmed, Completed bookings, Total Customers, Unread Messages), the **Bookings by Status** Chart.js doughnut chart, **Upcoming Confirmed Events (Next 30 Days)**, and the **Recent 6 Bookings**.

### 2.3 Managing Bookings (`/Admin/Bookings`)
1. Filter by search term (reference, customer, email, event type), status, or event date range, and sort by created date or event date.
2. Click **Export CSV** to download the current filtered list (spreadsheet formula-injection safe).
3. Click **Manage** on any booking to view full details, open the **Printable View**, or transition status (`Pending → Confirmed/Rejected`, `Confirmed → Completed/Rejected`).

### 2.4 Managing Catalog, Customers & Messages
- **Menu Items / Categories / Packages / Services:** Full CRUD with secure image upload (`.jpg`, `.png`, `.webp`, max 2 MB) and confirmation modals before deletion. Categories with dishes and packages with bookings are protected from accidental deletion.
- **Customers:** Search customers and click **History** to inspect all bookings placed by that customer.
- **Messages:** Filter by unread, toggle Read/Unread, or delete resolved inquiries.
- **Change Password:** Available in the sidebar (`/Account/ChangePassword`).
