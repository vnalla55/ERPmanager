#!/usr/bin/env dotnet-script
#r "nuget: System.Data.SqlClient, 4.8.6"

using System;
using System.Data.SqlClient;

var connectionString = "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;";

Console.WriteLine("=== LEASE LOCATION SALVAGE INVESTIGATION ===\n");

try
{
    using (var connection = new SqlConnection(connectionString))
    {
        connection.Open();

        // Check for LeaseLocationSalvage (the CORRECT target name)
        var query = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'LeaseLocationSalvage'";
        using (var cmd = new SqlCommand(query, connection))
        {
            var exists = (int)cmd.ExecuteScalar() > 0;
            Console.WriteLine($"LeaseLocationSalvage (CORRECT name): {(exists ? "EXISTS ✓" : "NOT FOUND ✗")}");

            if (exists)
            {
                // Get row count
                var countQuery = "SELECT COUNT(*) FROM LeaseLocationSalvage";
                using (var countCmd = new SqlCommand(countQuery, connection))
                {
                    var rowCount = countCmd.ExecuteScalar();
                    Console.WriteLine($"  Row count: {rowCount}");
                }

                // Get schema
                Console.WriteLine("\n  Column schema:");
                var schemaQuery = @"
                    SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_NAME = 'LeaseLocationSalvage'
                    ORDER BY ORDINAL_POSITION";

                using (var schemaCmd = new SqlCommand(schemaQuery, connection))
                using (var reader = schemaCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"    - {reader.GetString(0)} ({reader.GetString(1)}, {reader.GetString(2)})");
                    }
                }
            }
        }

        Console.WriteLine("\n=== CONCLUSION ===");
        Console.WriteLine("The documentation shows the target name was:");
        Console.WriteLine("  LeaseLocaionSavage → LeaseLocationSalvage (not 'Savage', but 'Salvage')");
        Console.WriteLine("\nThis was a TWO-part correction:");
        Console.WriteLine("  1. Fix 'Locaion' → 'Location' (typo in 'Location')");
        Console.WriteLine("  2. Fix 'Savage' → 'Salvage' (typo in 'Salvage')");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\nERROR: {ex.Message}");
}
