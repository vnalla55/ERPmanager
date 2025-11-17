/*
  Purpose: Provide wrapper stored procedure dbo.SP_Datatable_PurchaseOrder over dbo.SP_Datatable_POList.
  Author: Instance-2 EF/SQL Modernizer
  Date: 2025-09-26
  Ticket: Instance-2 / DB & Data Access
*/

SET NOCOUNT ON;

-- Idempotent and updatable definition of the wrapper proc
CREATE OR ALTER PROCEDURE dbo.SP_Datatable_PurchaseOrder
AS
BEGIN
  SET NOCOUNT ON;
  -- Delegate to the underlying PO list procedure
  EXEC dbo.SP_Datatable_POList;
END

GO
