USE SystemTourTravel;
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.Users', 'DeletedByAccountId') IS NULL
    BEGIN
        ALTER TABLE dbo.Users
        ADD DeletedByAccountId UNIQUEIDENTIFIER NULL;
    END;

    IF COL_LENGTH('dbo.Users', 'DeletionReason') IS NULL
    BEGIN
        ALTER TABLE dbo.Users
        ADD DeletionReason NVARCHAR(500) NULL;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = 'FK_Users_DeletedByAccount'
          AND parent_object_id = OBJECT_ID('dbo.Users')
    )
    BEGIN
        ALTER TABLE dbo.Users WITH CHECK
        ADD CONSTRAINT FK_Users_DeletedByAccount
            FOREIGN KEY (DeletedByAccountId) REFERENCES dbo.Users(Id);
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'IX_Users_IsDeleted_Status_CreatedAt'
          AND object_id = OBJECT_ID('dbo.Users')
    )
    BEGIN
        CREATE INDEX IX_Users_IsDeleted_Status_CreatedAt
        ON dbo.Users (IsDeleted, Status, Created_At DESC);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO
