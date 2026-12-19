-- ============================================================================
-- CateringDB_Backup_Restore.sql
-- Rasoi Royale Catering (MCA Mini Project BMC-353)
-- Full Database Backup and Restore Script for Microsoft SQL Server
-- ============================================================================

-- 1. Create a full backup (adjust path for your SQL Server instance)
BACKUP DATABASE [CateringDB]
TO DISK = N'C:\Backups\CateringDB_Full.bak'
WITH
    FORMAT,
    INIT,
    NAME = N'CateringDB-Full Database Backup',
    COMPRESSION,
    STATS = 10;
GO

-- 2. Verify backup integrity
RESTORE VERIFYONLY
FROM DISK = N'C:\Backups\CateringDB_Full.bak';
GO

-- 3. Restore database (run against master; closes active connections)
USE [master];
GO

IF DB_ID(N'CateringDB') IS NOT NULL
BEGIN
    ALTER DATABASE [CateringDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
END
GO

RESTORE DATABASE [CateringDB]
FROM DISK = N'C:\Backups\CateringDB_Full.bak'
WITH
    REPLACE,
    RECOVERY,
    STATS = 10;
GO

ALTER DATABASE [CateringDB] SET MULTI_USER;
GO
