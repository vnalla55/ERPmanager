-- Get details of stored procedures still containing misspellings
USE SoloManager_Dev;
GO

PRINT '============================================================================';
PRINT 'STORED PROCEDURES WITH MISSPELLINGS - DETAILED ANALYSIS';
PRINT '============================================================================';
PRINT '';

-- List of procedures with misspellings
DECLARE @ProcName NVARCHAR(255);

DECLARE proc_cursor CURSOR FOR
SELECT ROUTINE_NAME
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  )
ORDER BY ROUTINE_NAME;

OPEN proc_cursor;
FETCH NEXT FROM proc_cursor INTO @ProcName;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT '============================================================================';
    PRINT 'Procedure: ' + @ProcName;
    PRINT '============================================================================';

    -- Get the definition
    SELECT ROUTINE_DEFINITION
    FROM INFORMATION_SCHEMA.ROUTINES
    WHERE ROUTINE_NAME = @ProcName
      AND ROUTINE_TYPE = 'PROCEDURE';

    PRINT '';
    PRINT '--- Misspellings found in ' + @ProcName + ' ---';

    -- Check what misspellings are present
    DECLARE @Definition NVARCHAR(MAX);
    SELECT @Definition = ROUTINE_DEFINITION
    FROM INFORMATION_SCHEMA.ROUTINES
    WHERE ROUTINE_NAME = @ProcName
      AND ROUTINE_TYPE = 'PROCEDURE';

    IF @Definition LIKE '%Biling%'
        PRINT '   Contains: Biling (should be Billing)';

    IF @Definition LIKE '%Commision%'
        PRINT '   Contains: Commision (should be Commission)';

    IF @Definition LIKE '%Mappping%'
        PRINT '   Contains: Mappping (should be Mapping)';

    IF @Definition LIKE '%Attachement%'
        PRINT '   Contains: Attachement (should be Attachment)';

    PRINT '';
    PRINT '';

    FETCH NEXT FROM proc_cursor INTO @ProcName;
END;

CLOSE proc_cursor;
DEALLOCATE proc_cursor;

PRINT '============================================================================';
PRINT 'END OF MISSPELLED PROCEDURES ANALYSIS';
PRINT '============================================================================';
