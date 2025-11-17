#!/usr/bin/env dotnet-script
#r "nuget: System.Data.SqlClient, 4.8.6"

using System;
using System.Data.SqlClient;
using System.Collections.Generic;

var connectionString = "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;";

var oldTableNames = new List<string>
{
    "BatchInvoiceMappping",
    "BilingTypeBranchMapping",
    "EmployeeCommisionAndBonus",
    "UserCommisionAndBonus",
    "LeaseLocaionSavage",
    "BIllLineItemBillCom",
    "PurchaseOrderInvoiceAttachement",
    "FieldTicketBilingType"
};

var newTableNames = new List<string>
{
    "BatchInvoiceMapping",
    "BillingTypeBranchMapping",
    "EmployeeCommissionAndBonus",
    "UserCommissionAndBonus",
    "LeaseLocationSavage",
    "BillLineItemBillCom",
    "PurchaseOrderInvoiceAttachment",
    "FieldTicketBillingType"
};

Console.WriteLine("=== PHASE 1.0 SCHEMA STATE VERIFICATION ===\n");

try
{
    using (var connection = new SqlConnection(connectionString))
    {
        connection.Open();

        int oldTablesFound = 0;
        int newTablesFound = 0;

        // Check old table names (should NOT exist)
        Console.WriteLine("OLD TABLE NAMES (should NOT exist):");
        foreach (var tableName in oldTableNames)
        {
            var query = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{tableName}'";
            using (var cmd = new SqlCommand(query, connection))
            {
                var exists = (int)cmd.ExecuteScalar() > 0;
                Console.WriteLine($"  {tableName}: {(exists ? "EXISTS (BAD)" : "NOT FOUND (GOOD)")}");
                if (exists) oldTablesFound++;
            }
        }

        Console.WriteLine("\nNEW TABLE NAMES (should exist):");
        foreach (var tableName in newTableNames)
        {
            var query = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{tableName}'";
            using (var cmd = new SqlCommand(query, connection))
            {
                var exists = (int)cmd.ExecuteScalar() > 0;
                Console.WriteLine($"  {tableName}: {(exists ? "EXISTS (GOOD)" : "NOT FOUND (BAD)")}");
                if (exists) newTablesFound++;
            }
        }

        // Check column rename in FieldTicketBillingType
        Console.WriteLine("\nCOLUMN RENAME CHECK (FieldTicketBillingType):");
        var checkNewColumn = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'FieldTicketBillingType' AND COLUMN_NAME = 'BillingTypeId'";
        var checkOldColumn = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'FieldTicketBillingType' AND COLUMN_NAME = 'BilingTypeId'";

        using (var cmd = new SqlCommand(checkNewColumn, connection))
        {
            var newColExists = (int)cmd.ExecuteScalar() > 0;
            Console.WriteLine($"  BillingTypeId (new): {(newColExists ? "EXISTS (GOOD)" : "NOT FOUND (BAD)")}");
        }

        using (var cmd = new SqlCommand(checkOldColumn, connection))
        {
            var oldColExists = (int)cmd.ExecuteScalar() > 0;
            Console.WriteLine($"  BilingTypeId (old): {(oldColExists ? "EXISTS (BAD)" : "NOT FOUND (GOOD)")}");
        }

        // Summary
        Console.WriteLine("\n=== SUMMARY ===");
        Console.WriteLine($"Old tables still present: {oldTablesFound} of 8");
        Console.WriteLine($"New tables found: {newTablesFound} of 8");
        Console.WriteLine($"Tables renamed: {newTablesFound} of 8");

        string phaseStatus = "NOT EXECUTED";
        string schemaState = "OLD";

        if (newTablesFound == 8 && oldTablesFound == 0)
        {
            phaseStatus = "COMPLETE";
            schemaState = "CLEAN";
        }
        else if (newTablesFound > 0 && oldTablesFound > 0)
        {
            phaseStatus = "PARTIAL";
            schemaState = "MIXED";
        }
        else if (newTablesFound > 0)
        {
            phaseStatus = "PARTIAL";
            schemaState = "MIXED";
        }

        Console.WriteLine($"\nPhase 1.0 execution status: {phaseStatus}");
        Console.WriteLine($"Schema state: {schemaState}");
        Console.WriteLine($"Migration impact: {(newTablesFound == 8 ? "SCOPE REDUCED" : "UNCHANGED")}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\nERROR: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}
