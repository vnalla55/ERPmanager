#!/usr/bin/env dotnet-script
#r "nuget: System.Data.SqlClient, 4.8.6"

using System;
using System.Data.SqlClient;

var connectionString = "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;";

Console.WriteLine("=== INVESTIGATING ANOMALIES ===\n");

try
{
    using (var connection = new SqlConnection(connectionString))
    {
        connection.Open();

        // Anomaly 1: Check for LeaseLocationSavage variants
        Console.WriteLine("ANOMALY 1: LeaseLocationSavage investigation");
        var leaseVariants = new[]
        {
            "LeaseLocaionSavage",      // Original typo
            "LeaseLocationSavage",      // Expected new name
            "LeaseLocationSavages",     // Possible plural
            "LeaseLocaionSavages"       // Plural with original typo
        };

        foreach (var variant in leaseVariants)
        {
            var query = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{variant}'";
            using (var cmd = new SqlCommand(query, connection))
            {
                var exists = (int)cmd.ExecuteScalar() > 0;
                Console.WriteLine($"  {variant}: {(exists ? "EXISTS" : "NOT FOUND")}");
            }
        }

        // Check for any table with "Lease" and "Savage" in name
        Console.WriteLine("\n  Tables containing 'Lease' AND 'Savage':");
        var leaseQuery = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%Lease%' AND TABLE_NAME LIKE '%Savage%'";
        using (var cmd = new SqlCommand(leaseQuery, connection))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Console.WriteLine($"    - {reader.GetString(0)}");
            }
        }

        // Anomaly 2: Check for BillLineItemBillCom variants
        Console.WriteLine("\nANOMALY 2: BillLineItemBillCom investigation");
        var billVariants = new[]
        {
            "BIllLineItemBillCom",      // Original typo (capital I)
            "BillLineItemBillCom"       // Expected new name
        };

        foreach (var variant in billVariants)
        {
            var query = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{variant}'";
            using (var cmd = new SqlCommand(query, connection))
            {
                var exists = (int)cmd.ExecuteScalar() > 0;
                Console.WriteLine($"  {variant}: {(exists ? "EXISTS" : "NOT FOUND")}");

                if (exists)
                {
                    // Get row count
                    var countQuery = $"SELECT COUNT(*) FROM [{variant}]";
                    using (var countCmd = new SqlCommand(countQuery, connection))
                    {
                        var rowCount = countCmd.ExecuteScalar();
                        Console.WriteLine($"    Row count: {rowCount}");
                    }
                }
            }
        }

        // Check all tables with "Bill" in name
        Console.WriteLine("\n  Tables containing 'Bill':");
        var billQuery = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%Bill%' ORDER BY TABLE_NAME";
        using (var cmd = new SqlCommand(billQuery, connection))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Console.WriteLine($"    - {reader.GetString(0)}");
            }
        }

        Console.WriteLine("\n=== CONCLUSION ===");
        Console.WriteLine("Checking if Phase 1.0 was actually complete but table names differ from expectations...");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\nERROR: {ex.Message}");
}
