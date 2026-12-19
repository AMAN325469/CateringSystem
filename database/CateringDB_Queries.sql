-- ============================================================================
-- CateringDB_Queries.sql
-- Rasoi Royale Catering (MCA Mini Project BMC-353)
-- Representative CRUD, JOIN, Dashboard, and Status-Update Queries
-- ============================================================================
USE CateringDB;
GO

-- 1. Dashboard Summary Counters
SELECT
    (SELECT COUNT(*) FROM [Booking]) AS TotalBookings,
    (SELECT COUNT(*) FROM [Booking] WHERE [Status] = 'Pending') AS PendingBookings,
    (SELECT COUNT(*) FROM [Booking] WHERE [Status] = 'Confirmed') AS ConfirmedBookings,
    (SELECT COUNT(*) FROM [Booking] WHERE [Status] = 'Completed') AS CompletedBookings,
    (SELECT COUNT(*) FROM [Customer]) AS TotalCustomers,
    (SELECT COUNT(*) FROM [ContactMessage] WHERE [IsRead] = 0) AS UnreadMessages;
GO

-- 2. Recent Bookings with Customer & Package Details (JOIN)
SELECT TOP (6)
    b.[BookingId],
    b.[BookingReference],
    c.[Name] AS CustomerName,
    c.[Email] AS CustomerEmail,
    c.[Phone] AS CustomerPhone,
    p.[PackageName],
    p.[Price] AS PricePerPlate,
    (b.[Guests] * p.[Price]) AS EstimatedAmount,
    b.[EventType],
    b.[EventDate],
    b.[Guests],
    b.[Status],
    b.[CreatedAt]
FROM [Booking] b
INNER JOIN [Customer] c ON b.[CustomerId] = c.[CustomerId]
INNER JOIN [Package] p ON b.[PackageId] = p.[PackageId]
ORDER BY b.[CreatedAt] DESC;
GO

-- 3. Active Menu Items Grouped by Category (JOIN)
SELECT
    cat.[CategoryName],
    m.[ItemName],
    m.[Price],
    m.[IsAvailable]
FROM [MenuItem] m
INNER JOIN [Category] cat ON m.[CategoryId] = cat.[CategoryId]
ORDER BY cat.[CategoryName], m.[ItemName];
GO

-- 4. Customer Booking History Summary (LEFT JOIN + GROUP BY)
SELECT
    c.[CustomerId],
    c.[Name],
    c.[Email],
    c.[Phone],
    COUNT(b.[BookingId]) AS BookingCount,
    MAX(b.[EventDate]) AS LatestEventDate
FROM [Customer] c
LEFT JOIN [Booking] b ON c.[CustomerId] = b.[CustomerId]
GROUP BY c.[CustomerId], c.[Name], c.[Email], c.[Phone]
ORDER BY BookingCount DESC, c.[Name];
GO

-- 5. Guarded Booking Status Update (Pending -> Confirmed)
UPDATE [Booking]
SET [Status] = 'Confirmed',
    [UpdatedAt] = SYSUTCDATETIME()
WHERE [BookingReference] = 'BMC-20261219-1001'
  AND [Status] = 'Pending';
GO

-- 6. Schema Verification Query (Tables, Columns, Constraints, Indexes)
SELECT
    t.name AS TableName,
    COUNT(c.column_id) AS ColumnCount
FROM sys.tables t
INNER JOIN sys.columns c ON t.object_id = c.object_id
WHERE t.is_ms_shipped = 0
GROUP BY t.name
ORDER BY t.name;
GO
