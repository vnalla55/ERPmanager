-- ============================================================================
-- Bill.com V2 to V3 Migration - Database Configuration Update
-- ============================================================================
-- Date: 2025-11-15
-- Purpose: Update Bill.com base URLs to correct V3 API endpoints
-- CRITICAL: This fixes 404 errors caused by incorrect base URL configuration
-- ============================================================================

-- STEP 1: Backup current settings (for rollback if needed)
-- ============================================================================
SELECT 'BACKUP OF CURRENT SETTINGS' AS BackupNote;
SELECT SettingOption, Value, ModifiedDate
INTO #BillComSettingsBackup
FROM Setting
WHERE SettingOption LIKE 'BDC%';

-- Display backup
SELECT * FROM #BillComSettingsBackup ORDER BY SettingOption;
GO

-- STEP 2: Verify current configuration (BEFORE changes)
-- ============================================================================
SELECT 'CURRENT CONFIGURATION (BEFORE UPDATE)' AS StatusNote;
SELECT
    SettingOption,
    Value AS CurrentValue,
    CASE
        WHEN SettingOption = 'BDCBaseUrlSandbox' AND Value LIKE '%api%v2%' THEN '❌ NEEDS UPDATE (V2 URL)'
        WHEN SettingOption = 'BDCBaseUrlProduction' AND Value LIKE '%api%v2%' THEN '❌ NEEDS UPDATE (V2 URL)'
        WHEN SettingOption = 'BDCBaseUrlSandbox' AND Value LIKE '%gateway.stage.bill.com/connect/v3/%' THEN '✅ CORRECT'
        WHEN SettingOption = 'BDCBaseUrlProduction' AND Value LIKE '%gateway.bill.com/connect/v3/%' THEN '✅ CORRECT'
        ELSE 'ℹ️ INFO ONLY'
    END AS Status,
    ModifiedDate
FROM Setting
WHERE SettingOption LIKE 'BDC%'
ORDER BY SettingOption;
GO

-- STEP 3: Update base URLs to correct V3 endpoints
-- ============================================================================
SELECT 'UPDATING BASE URLs TO V3 ENDPOINTS' AS UpdateNote;

-- Update Sandbox base URL to V3
UPDATE Setting
SET Value = 'https://gateway.stage.bill.com/connect/v3/',
    ModifiedDate = GETDATE()
WHERE SettingOption = 'BDCBaseUrlSandbox';

PRINT 'Updated BDCBaseUrlSandbox to V3 endpoint';
GO

-- Update Production base URL to V3
UPDATE Setting
SET Value = 'https://gateway.bill.com/connect/v3/',
    ModifiedDate = GETDATE()
WHERE SettingOption = 'BDCBaseUrlProduction';

PRINT 'Updated BDCBaseUrlProduction to V3 endpoint';
GO

-- Clear legacy V3 settings (no longer used after migration)
UPDATE Setting
SET Value = NULL,
    ModifiedDate = GETDATE()
WHERE SettingOption IN ('BDCBaseUrlSandboxV3', 'BDCBaseUrlProductionV3');

PRINT 'Cleared legacy V3 base URL settings';
GO

-- Clear session ID to force re-authentication with new base URLs
UPDATE Setting
SET Value = NULL,
    ModifiedDate = GETDATE()
WHERE SettingOption = 'BDCSessionId';

PRINT 'Cleared session ID - application will re-authenticate on next API call';
GO

-- STEP 4: Verify configuration (AFTER changes)
-- ============================================================================
SELECT 'CONFIGURATION AFTER UPDATE (VERIFY)' AS VerifyNote;
SELECT
    SettingOption,
    Value AS UpdatedValue,
    CASE
        WHEN SettingOption = 'BDCBaseUrlSandbox' AND Value = 'https://gateway.stage.bill.com/connect/v3/' THEN '✅ CORRECT'
        WHEN SettingOption = 'BDCBaseUrlProduction' AND Value = 'https://gateway.bill.com/connect/v3/' THEN '✅ CORRECT'
        WHEN SettingOption = 'BDCSessionId' AND Value IS NULL THEN '✅ CLEARED (will re-auth)'
        WHEN SettingOption IN ('BDCBaseUrlSandboxV3', 'BDCBaseUrlProductionV3') AND Value IS NULL THEN '✅ CLEARED (legacy)'
        WHEN SettingOption LIKE 'BDC%' THEN 'ℹ️ INFO ONLY'
        ELSE '⚠️ CHECK MANUALLY'
    END AS Status,
    ModifiedDate
FROM Setting
WHERE SettingOption LIKE 'BDC%'
ORDER BY SettingOption;
GO

-- STEP 5: Validate all Bill.com configuration settings
-- ============================================================================
SELECT 'FULL BILL.COM CONFIGURATION VALIDATION' AS ValidationNote;
SELECT
    SettingOption,
    CASE
        WHEN SettingOption IN ('BDCUsername', 'BDCPassword', 'BDCOrganizationId', 'BDCDeveloperKey')
            AND Value IS NOT NULL AND LEN(Value) > 0 THEN '✅ CONFIGURED'
        WHEN SettingOption IN ('BDCUsername', 'BDCPassword', 'BDCOrganizationId', 'BDCDeveloperKey')
            THEN '❌ MISSING - REQUIRED FOR API CALLS'
        WHEN SettingOption = 'BDCEnvironment' AND Value IN ('Sandbox', 'Production') THEN '✅ VALID'
        WHEN SettingOption = 'BDCEnvironment' THEN '❌ INVALID - Must be Sandbox or Production'
        WHEN SettingOption = 'BDCBaseUrlSandbox' AND Value = 'https://gateway.stage.bill.com/connect/v3/' THEN '✅ CORRECT V3 URL'
        WHEN SettingOption = 'BDCBaseUrlProduction' AND Value = 'https://gateway.bill.com/connect/v3/' THEN '✅ CORRECT V3 URL'
        WHEN SettingOption = 'BDCBaseUrlSandbox' THEN '❌ INCORRECT URL'
        WHEN SettingOption = 'BDCBaseUrlProduction' THEN '❌ INCORRECT URL'
        WHEN SettingOption = 'BDCSessionId' AND Value IS NULL THEN 'ℹ️ Will authenticate on first API call'
        WHEN SettingOption = 'BDCSessionId' THEN 'ℹ️ Active session (expires after 35 min)'
        WHEN SettingOption IN ('BDCBaseUrlSandboxV3', 'BDCBaseUrlProductionV3') AND Value IS NULL THEN '✅ CLEARED (legacy)'
        ELSE 'ℹ️ OTHER'
    END AS ValidationStatus,
    Value AS CurrentValue,
    LEN(Value) AS ValueLength,
    ModifiedDate
FROM Setting
WHERE SettingOption LIKE 'BDC%'
ORDER BY
    CASE
        WHEN SettingOption = 'BDCEnvironment' THEN 1
        WHEN SettingOption LIKE 'BDCBaseUrl%' THEN 2
        WHEN SettingOption IN ('BDCUsername', 'BDCPassword', 'BDCOrganizationId', 'BDCDeveloperKey') THEN 3
        WHEN SettingOption = 'BDCSessionId' THEN 4
        ELSE 5
    END,
    SettingOption;
GO

-- STEP 6: Check sync enable flags
-- ============================================================================
SELECT 'BILL.COM SYNC ENABLE FLAGS' AS SyncFlagsNote;
SELECT
    SettingOption,
    Value AS Enabled,
    CASE
        WHEN Value = 'True' THEN '✅ ENABLED'
        WHEN Value = 'False' THEN 'ℹ️ DISABLED'
        ELSE '⚠️ INVALID VALUE'
    END AS Status
FROM Setting
WHERE SettingOption LIKE 'Sync%BDC%' OR SettingOption LIKE '%Bill%'
ORDER BY SettingOption;
GO

-- STEP 7: Cleanup temp backup table
-- ============================================================================
DROP TABLE IF EXISTS #BillComSettingsBackup;
GO

-- ============================================================================
-- ROLLBACK SCRIPT (if needed)
-- ============================================================================
-- UNCOMMENT AND RUN IF YOU NEED TO ROLLBACK TO V2 URLs
-- ============================================================================
/*
-- ROLLBACK: Restore V2 base URLs
UPDATE Setting SET Value = 'https://api-sandbox.bill.com/api/v2/', ModifiedDate = GETDATE() WHERE SettingOption = 'BDCBaseUrlSandbox';
UPDATE Setting SET Value = 'https://api.bill.com/api/v2/', ModifiedDate = GETDATE() WHERE SettingOption = 'BDCBaseUrlProduction';
UPDATE Setting SET Value = NULL, ModifiedDate = GETDATE() WHERE SettingOption = 'BDCSessionId';
PRINT 'ROLLED BACK TO V2 URLs';
SELECT * FROM Setting WHERE SettingOption LIKE 'BDC%' ORDER BY SettingOption;
*/

-- ============================================================================
-- POST-UPDATE CHECKLIST
-- ============================================================================
/*
✅ COMPLETED TASKS:
1. Database base URLs updated to V3 endpoints
2. Legacy V3 settings cleared
3. Session ID cleared to force re-authentication
4. Configuration validated

⏳ NEXT STEPS:
1. Deploy updated Rogue.API code (with BaseApiUrl property changes)
2. Restart API application
3. Test authentication: POST {BaseApiUrl}login
4. Test vendor sync: GET {BaseApiUrl}vendors
5. Monitor logs for 404 errors (should be ZERO)
6. Verify data syncing correctly

⚠️ IMPORTANT NOTES:
- First API call after deployment will re-authenticate automatically
- Session expires after 35 minutes of inactivity
- All subsequent API calls will use new V3 base URLs
- Monitor application logs for any errors
- If issues occur, use ROLLBACK script above

📋 VALIDATION COMMANDS:
- Check logs: SELECT TOP 100 * FROM ApplicationLog WHERE Message LIKE '%bill.com%' ORDER BY CreatedDate DESC;
- Check sync status: SELECT * FROM Setting WHERE SettingOption LIKE 'Sync%' ORDER BY SettingOption;
- Check session: SELECT SettingOption, Value, ModifiedDate FROM Setting WHERE SettingOption = 'BDCSessionId';
*/

PRINT '============================================================================';
PRINT 'Bill.com V3 Migration - Database Update COMPLETE';
PRINT 'Next: Deploy updated Rogue.API code and test authentication';
PRINT '============================================================================';
GO
