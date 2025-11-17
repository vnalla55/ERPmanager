-- Get stored procedure definitions for security audit
SELECT 
    OBJECT_NAME(object_id) AS ProcedureName,
    definition
FROM sys.sql_modules
WHERE OBJECT_NAME(object_id) IN (
    'SP_Get_ChangeOrderBillingList',
    'SP_Get_ProjectBillingList',
    'SP_Get_ProjectBillingList_OLD'
)
ORDER BY ProcedureName;
