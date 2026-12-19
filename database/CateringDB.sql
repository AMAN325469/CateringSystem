IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [Admin] (
        [AdminId] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [PasswordHash] nvarchar(256) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2(0) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [LastLoginAt] datetime2(0) NULL,
        CONSTRAINT [PK_Admin] PRIMARY KEY ([AdminId]),
        CONSTRAINT [CK_Admin_Email] CHECK ([Email] LIKE '_%@_%._%')
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [Category] (
        [CategoryId] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(60) NOT NULL,
        CONSTRAINT [PK_Category] PRIMARY KEY ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [ContactMessage] (
        [MessageId] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [Phone] nvarchar(10) NULL,
        [Message] nvarchar(2000) NOT NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2(0) NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_ContactMessage] PRIMARY KEY ([MessageId]),
        CONSTRAINT [CK_ContactMessage_Email] CHECK ([Email] LIKE '_%@_%._%'),
        CONSTRAINT [CK_ContactMessage_Phone] CHECK ([Phone] IS NULL OR (LEN([Phone]) = 10 AND [Phone] NOT LIKE '%[^0-9]%'))
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [Customer] (
        [CustomerId] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [Phone] nvarchar(10) NOT NULL,
        [Address] nvarchar(300) NULL,
        [CreatedAt] datetime2(0) NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_Customer] PRIMARY KEY ([CustomerId]),
        CONSTRAINT [CK_Customer_Email] CHECK ([Email] LIKE '_%@_%._%'),
        CONSTRAINT [CK_Customer_Phone] CHECK (LEN([Phone]) = 10 AND [Phone] NOT LIKE '%[^0-9]%')
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [Package] (
        [PackageId] int NOT NULL IDENTITY,
        [PackageName] nvarchar(60) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [Price] decimal(10,2) NOT NULL,
        [MinGuests] int NOT NULL,
        [MaxGuests] int NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Package] PRIMARY KEY ([PackageId]),
        CONSTRAINT [CK_Package_MaxGuests] CHECK ([MaxGuests] >= [MinGuests]),
        CONSTRAINT [CK_Package_MinGuests] CHECK ([MinGuests] >= 1),
        CONSTRAINT [CK_Package_Price] CHECK ([Price] > 0)
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [Service] (
        [ServiceId] int NOT NULL IDENTITY,
        [ServiceName] nvarchar(80) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [ImagePath] nvarchar(260) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Service] PRIMARY KEY ([ServiceId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [MenuItem] (
        [MenuItemId] int NOT NULL IDENTITY,
        [CategoryId] int NOT NULL,
        [ItemName] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [Price] decimal(10,2) NOT NULL,
        [ImagePath] nvarchar(260) NULL,
        [IsAvailable] bit NOT NULL,
        CONSTRAINT [PK_MenuItem] PRIMARY KEY ([MenuItemId]),
        CONSTRAINT [CK_MenuItem_Price] CHECK ([Price] > 0),
        CONSTRAINT [FK_MenuItem_Category_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Category] ([CategoryId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE TABLE [Booking] (
        [BookingId] int NOT NULL IDENTITY,
        [BookingReference] nvarchar(30) NOT NULL,
        [CustomerId] int NOT NULL,
        [PackageId] int NOT NULL,
        [EventType] nvarchar(50) NOT NULL,
        [EventDate] date NOT NULL,
        [Guests] int NOT NULL,
        [Address] nvarchar(300) NOT NULL,
        [AdditionalRequirements] nvarchar(1000) NULL,
        [Status] nvarchar(20) NOT NULL,
        [CreatedAt] datetime2(0) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UpdatedAt] datetime2(0) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Booking] PRIMARY KEY ([BookingId]),
        CONSTRAINT [CK_Booking_Guests] CHECK ([Guests] >= 10 AND [Guests] <= 5000),
        CONSTRAINT [CK_Booking_Status] CHECK ([Status] IN ('Pending', 'Confirmed', 'Rejected', 'Completed')),
        CONSTRAINT [FK_Booking_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustomerId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Booking_Package_PackageId] FOREIGN KEY ([PackageId]) REFERENCES [Package] ([PackageId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName') AND [object_id] = OBJECT_ID(N'[Category]'))
        SET IDENTITY_INSERT [Category] ON;
    EXEC(N'INSERT INTO [Category] ([CategoryId], [CategoryName])
    VALUES (1, N''Starters''),
    (2, N''Main Course''),
    (3, N''Breads & Rice''),
    (4, N''Desserts''),
    (5, N''Beverages'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName') AND [object_id] = OBJECT_ID(N'[Category]'))
        SET IDENTITY_INSERT [Category] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PackageId', N'Description', N'IsActive', N'MaxGuests', N'MinGuests', N'PackageName', N'Price') AND [object_id] = OBJECT_ID(N'[Package]'))
        SET IDENTITY_INSERT [Package] ON;
    EXEC(N'INSERT INTO [Package] ([PackageId], [Description], [IsActive], [MaxGuests], [MinGuests], [PackageName], [Price])
    VALUES (1, N''2 Starters, 2 Main Course Dishes, 1 Dal Preparation, Assorted Breads & Jeera Rice, 1 Dessert, Welcome Beverage, Buffet Setup & Service Staff'', CAST(1 AS bit), 150, 50, N''Silver'', 450.0),
    (2, N''4 Starters, 3 Main Course Dishes, Dal Makhani, Assorted Tandoori Breads, Veg Biryani & Pulao, 2 Desserts, 2 Welcome Beverages, 1 Live Chaat Counter, Uniformed Service Team'', CAST(1 AS bit), 300, 100, N''Gold'', 750.0),
    (3, N''6 Artisanal Starters, 4 Signature Main Course Dishes, Dal Makhani & Kadhi, Full Bread & Dum Biryani Bar, 3 Royal Desserts, Mocktail & Masala Chai Bar, 3 Live Counters, Dedicated Event Supervisor & Full Table Service'', CAST(1 AS bit), 1000, 200, N''Platinum'', 1200.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PackageId', N'Description', N'IsActive', N'MaxGuests', N'MinGuests', N'PackageName', N'Price') AND [object_id] = OBJECT_ID(N'[Package]'))
        SET IDENTITY_INSERT [Package] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ServiceId', N'Description', N'ImagePath', N'IsActive', N'ServiceName') AND [object_id] = OBJECT_ID(N'[Service]'))
        SET IDENTITY_INSERT [Service] ON;
    EXEC(N'INSERT INTO [Service] ([ServiceId], [Description], [ImagePath], [IsActive], [ServiceName])
    VALUES (1, N''Grand multi-course wedding banquets, sangeet dinners, and reception hospitality crafted with royal presentation.'', N''/images/services/wedding-catering.svg'', CAST(1 AS bit), N''Wedding catering''),
    (2, N''Punctual, refined buffet and boxed-meal catering for conferences, annual galas, and executive offsites.'', N''/images/services/corporate-events.svg'', CAST(1 AS bit), N''Corporate events''),
    (3, N''Warm, customizable menus for milestone birthdays, anniversaries, and intimate home celebrations.'', N''/images/services/house-parties.svg'', CAST(1 AS bit), N''Birthday and house parties''),
    (4, N''Interactive chef-manned chaat, tandoor, dosa, and dessert stations prepared fresh for your guests.'', N''/images/services/live-counters.svg'', CAST(1 AS bit), N''Live counters'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ServiceId', N'Description', N'ImagePath', N'IsActive', N'ServiceName') AND [object_id] = OBJECT_ID(N'[Service]'))
        SET IDENTITY_INSERT [Service] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuItemId', N'CategoryId', N'Description', N'ImagePath', N'IsAvailable', N'ItemName', N'Price') AND [object_id] = OBJECT_ID(N'[MenuItem]'))
        SET IDENTITY_INSERT [MenuItem] ON;
    EXEC(N'INSERT INTO [MenuItem] ([MenuItemId], [CategoryId], [Description], [ImagePath], [IsAvailable], [ItemName], [Price])
    VALUES (1, 1, N''Char-grilled cottage cheese cubes marinated in spiced yogurt, bell peppers, and aromatic herbs.'', N''/images/menu/paneer-tikka.svg'', CAST(1 AS bit), N''Paneer Tikka'', 180.0),
    (2, 1, N''Crisp golden pastry rolls stuffed with julienned garden vegetables and toasted sesame.'', N''/images/menu/spring-rolls.svg'', CAST(1 AS bit), N''Veg Spring Rolls'', 140.0),
    (3, 2, N''Whole black lentils slow-simmered overnight with tomatoes, butter, and velvety cream.'', N''/images/menu/dal-makhani.svg'', CAST(1 AS bit), N''Dal Makhani'', 210.0),
    (4, 2, N''Soft paneer medallions simmered in a rich cashew, saffron, and cardamom tomato gravy.'', N''/images/menu/shahi-paneer.svg'', CAST(1 AS bit), N''Shahi Paneer'', 260.0),
    (5, 2, N''Seasonal farm-fresh vegetables tossed in a homestyle roasted onion and coriander masala.'', N''/images/menu/mix-veg.svg'', CAST(1 AS bit), N''Mix Veg Curry'', 190.0),
    (6, 3, N''Hand-stretched tandoor-baked flatbread brushed generously with clarified butter.'', N''/images/menu/butter-naan.svg'', CAST(1 AS bit), N''Butter Naan'', 45.0),
    (7, 3, N''Long-grain aged basmati rice layered with spiced vegetables, mint, and saffron steam.'', N''/images/menu/veg-biryani.svg'', CAST(1 AS bit), N''Veg Biryani'', 230.0),
    (8, 4, N''Warm milk-solid dumplings steeped in rose and green-cardamom sugar syrup.'', N''/images/menu/gulab-jamun.svg'', CAST(1 AS bit), N''Gulab Jamun'', 80.0),
    (9, 4, N''Delicate chhena patties soaked in chilled saffron milk garnished with pistachios.'', N''/images/menu/rasmalai.svg'', CAST(1 AS bit), N''Rasmalai'', 110.0),
    (10, 5, N''Freshly brewed Assam tea infused with crushed ginger, cardamom, and whole spices.'', N''/images/menu/masala-chai.svg'', CAST(1 AS bit), N''Masala Chai'', 30.0),
    (11, 5, N''Traditional churned yogurt cooler finished with rose water and toasted almond slivers.'', N''/images/menu/sweet-lassi.svg'', CAST(1 AS bit), N''Sweet Lassi'', 70.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuItemId', N'CategoryId', N'Description', N'ImagePath', N'IsAvailable', N'ItemName', N'Price') AND [object_id] = OBJECT_ID(N'[MenuItem]'))
        SET IDENTITY_INSERT [MenuItem] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Admin_Email] ON [Admin] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Admin_Username] ON [Admin] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Booking_BookingReference] ON [Booking] ([BookingReference]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Booking_CustomerId] ON [Booking] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Booking_EventDate] ON [Booking] ([EventDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Booking_PackageId] ON [Booking] ([PackageId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Booking_Status] ON [Booking] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Category_CategoryName] ON [Category] ([CategoryName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ContactMessage_IsRead] ON [ContactMessage] ([IsRead]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customer_Email] ON [Customer] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MenuItem_CategoryId_ItemName] ON [MenuItem] ([CategoryId], [ItemName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Package_PackageName] ON [Package] ([PackageName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Service_ServiceName] ON [Service] ([ServiceName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219131435_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219131435_InitialCreate', N'8.0.34');
END;
GO

COMMIT;
GO


-- ============================================================================
-- Optional Demo Data Block (Development / Evaluation Only)
-- Uncomment to populate sample customers, bookings, and a contact message
-- when running purely via SQL script without DemoDataSeeder.
-- ============================================================================
/*
IF NOT EXISTS (SELECT 1 FROM [Customer])
BEGIN
    INSERT INTO [Customer] ([Name], [Email], [Phone], [Address]) VALUES
    (N'Demo Customer One', N'customer1@example.com', N'9000000001', N'14 Civil Lines, Ghaziabad, UP'),
    (N'Demo Customer Two', N'customer2@example.com', N'9000000002', N'88 Raj Nagar, Ghaziabad, UP'),
    (N'Demo Customer Three', N'customer3@example.com', N'9000000003', N'22 Indirapuram, Ghaziabad, UP');

    DECLARE @c1 INT = (SELECT [CustomerId] FROM [Customer] WHERE [Email] = N'customer1@example.com');
    DECLARE @c2 INT = (SELECT [CustomerId] FROM [Customer] WHERE [Email] = N'customer2@example.com');
    DECLARE @c3 INT = (SELECT [CustomerId] FROM [Customer] WHERE [Email] = N'customer3@example.com');

    INSERT INTO [Booking] ([BookingReference], [CustomerId], [PackageId], [EventType], [EventDate], [Guests], [Address], [AdditionalRequirements], [Status]) VALUES
    (N'BMC-20261219-1001', @c1, 2, N'Wedding', DATEADD(DAY, 21, CAST(SYSUTCDATETIME() AS DATE)), 220, N'Grand Lawn Banquet, NH-24, Ghaziabad', N'Jain counter required for 25 guests.', N'Pending'),
    (N'BMC-20261219-1002', @c2, 1, N'Corporate event', DATEADD(DAY, 10, CAST(SYSUTCDATETIME() AS DATE)), 90, N'Tech Park Auditorium, Sector 62, Noida', N'Tea & snacks service at 11:00 AM.', N'Confirmed'),
    (N'BMC-20261219-1003', @c3, 3, N'Anniversary', DATEADD(DAY, 5, CAST(SYSUTCDATETIME() AS DATE)), 350, N'Royal Courtyard, Kaushambi, Ghaziabad', N'Live chaat and kulfi counter.', N'Completed'),
    (N'BMC-20261219-1004', @c1, 1, N'Birthday', DATEADD(DAY, 40, CAST(SYSUTCDATETIME() AS DATE)), 60, N'14 Civil Lines, Ghaziabad, UP', N'Evening garden setup.', N'Rejected');

    INSERT INTO [ContactMessage] ([Name], [Email], [Phone], [Message], [IsRead]) VALUES
    (N'Demo Visitor', N'visitor@example.com', N'9000000004', N'Could you share tasting availability for a 250-guest wedding reception next month?', 0);
END
GO
*/

-- ============================================================================
-- Verification Query: Confirm all 8 tables and seeded lookup counts
-- ============================================================================
SELECT N'Category' AS TableName, COUNT(*) AS RowCount FROM [Category]
UNION ALL SELECT N'MenuItem', COUNT(*) FROM [MenuItem]
UNION ALL SELECT N'Package', COUNT(*) FROM [Package]
UNION ALL SELECT N'Service', COUNT(*) FROM [Service]
UNION ALL SELECT N'Admin', COUNT(*) FROM [Admin]
UNION ALL SELECT N'Customer', COUNT(*) FROM [Customer]
UNION ALL SELECT N'Booking', COUNT(*) FROM [Booking]
UNION ALL SELECT N'ContactMessage', COUNT(*) FROM [ContactMessage];
GO
