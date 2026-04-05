using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;
using AMS.Model.Dto.ViewDto;
using AMS.Service.Helper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

public class BulkInsertUtility
{
    private readonly string _connectionString;
    private readonly ILogger<BulkInsertUtility> _logger;

    public BulkInsertUtility(IConfiguration configuration, ILogger<BulkInsertUtility> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
        _logger = logger;
    }

    /// <summary>
    /// Performs a bulk insert operation asynchronously.
    /// </summary>
    /// <param name="table">The DataTable containing data to insert.</param>
    /// <param name="destinationTable">The name of the destination table in the database.</param>
    /// <param name="batchSize">The number of rows to process per batch (default: 1000).</param>
    /// <returns>The number of inserted rows.</returns>

    public async Task<int> BulkInsertAsync1(DataTable table, string destinationTable, int batchSize = 1000)
    {
        if (table == null || table.Rows.Count == 0)
        {
            _logger.LogWarning("Attempted to insert empty DataTable into {DestinationTable}", destinationTable);
            return 0;
        }

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null)
            {
                DestinationTableName = destinationTable,
                BatchSize = batchSize
            };

            // 🔹 Trim column names to remove unwanted spaces
            foreach (DataColumn column in table.Columns)
            {
                column.ColumnName = column.ColumnName.Trim();
            }

            // 🔹 Get SQL table columns dynamically
            List<string> sqlColumns = await GetSqlTableColumnsAsync(destinationTable);

            // 🔹 Map only existing columns dynamically
            foreach (DataColumn column in table.Columns)
            {
                string columnName = column.ColumnName;

                if (sqlColumns.Contains(columnName)) // ✅ Map only matching columns
                {
                    bulkCopy.ColumnMappings.Add(columnName, columnName);
                }
                else
                {
                    _logger.LogWarning("Skipping column {Column} - Not found in destination table {DestinationTable}",
                                        columnName, destinationTable);
                }
            }

            // 🔹 Execute bulk insert
            await bulkCopy.WriteToServerAsync(table);
            return table.Rows.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk insert failed for table {DestinationTable}", destinationTable);
            return 0;
        }
    }





    public async Task<int> BulkInsertAsync2(DataTable table, string destinationTable, int batchSize = 1000)
    {
        if (table == null || table.Rows.Count == 0)
        {
            _logger.LogWarning("Attempted to insert empty DataTable into {DestinationTable}", destinationTable);
            return 0;
        }

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null)
            {
                DestinationTableName = destinationTable,
                BatchSize = batchSize
            };

            // ✅ Trim column names
            foreach (DataColumn column in table.Columns)
            {
                column.ColumnName = column.ColumnName.Trim();
            }

            // ✅ Convert date columns to standard format (if applicable)
            ConvertDateColumns(table, "PurchaseDate");

            // ✅ Ensure 'RequestNumber' column exists
            if (!table.Columns.Contains("RequestNumber"))
            {
                table.Columns.Add("RequestNumber", typeof(Guid));
            }

            // ✅ Assign new GUID if 'RequestNumber' is null or empty
            var generatedRequestNumber = Guid.NewGuid();
            foreach (DataRow row in table.Rows)
            {
                if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
                {
                    row["RequestNumber"] = generatedRequestNumber;
                }
            }

            // ✅ Get SQL destination table columns
            List<string> destinationColumns = await GetSqlTableColumnsAsync(destinationTable);

            // ✅ Map columns that exist in both DataTable and destination
            foreach (DataColumn column in table.Columns)
            {
                string columnName = column.ColumnName;
                if (destinationColumns.Contains(columnName))
                {
                    bulkCopy.ColumnMappings.Add(columnName, columnName);
                }
                else
                {
                    _logger.LogWarning("Skipping column {ColumnName} as it does not exist in table {DestinationTable}", columnName, destinationTable);
                }
            }

            // ✅ Perform the bulk insert
            await bulkCopy.WriteToServerAsync(table);
            return table.Rows.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk insert failed for table {DestinationTable}", destinationTable);
            return 0;
        }
    }


    public async Task<(int RowsInserted, Guid RequestNumber)> InsertBulkAssetInventoriesAsync1(DataTable table, string destinationTable, int batchSize = 1000)
    {
        int rowsInserted = 0;
        Guid requestNumber = Guid.NewGuid(); ;

        if (table == null || table.Rows.Count == 0)
        {
            _logger.LogWarning("Attempted to insert empty DataTable into {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null)
            {
                DestinationTableName = destinationTable,
                BatchSize = batchSize
            };

            foreach (DataColumn column in table.Columns)
                column.ColumnName = column.ColumnName.Trim();

            ConvertDateColumns(table, "PurchaseDate");

            if (!table.Columns.Contains("RequestNumber"))
                table.Columns.Add("RequestNumber", typeof(Guid));

            var columnMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Brand"] = "Make",
                ["CFAName"] = "Vendor",
                ["Warranty(inMonth)"] = "Warranty",
                ["EndOfLifeDate"] = "EndOfLife"
            };

            foreach (var mapping in columnMappings)
            {
                if (table.Columns.Contains(mapping.Key))
                    table.Columns[mapping.Key].ColumnName = mapping.Value;
            }

            foreach (DataRow row in table.Rows)
            {
                if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
                    row["RequestNumber"] = requestNumber;
            }

            var sqlColumns = await GetSqlTableColumnsAsync(destinationTable);
            foreach (DataColumn column in table.Columns)
            {
                var colName = column.ColumnName;
                if (sqlColumns.Contains(colName))
                    bulkCopy.ColumnMappings.Add(colName, colName);
            }

            await bulkCopy.WriteToServerAsync(table);
            rowsInserted = table.Rows.Count;
            return (rowsInserted, requestNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk insert failed for table {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }
    }

    /// <summary>
    /// Performs bulk insert into Asset Inventories with enterprise-safe approach:
    /// 1. Deletes existing records for given OrganizationId and UserId
    /// 2. Inserts new records in batch using SqlBulkCopy
    /// 3. Ensures atomicity via transaction
    /// </summary>
    /// <param name="table">DataTable containing asset records</param>
    /// <param name="destinationTable">Target SQL table name</param>
    /// <param name="batchSize">Batch size for bulk insert (default = 1000)</param>
    /// <param name="organizationId">Organization identifier</param>
    /// <param name="userId">User identifier who initiated the request</param>
    /// <returns>Tuple of inserted rows count and generated RequestNumber (Guid)</returns>
    public async Task<(int RowsInserted, Guid RequestNumber)> InsertBulkAssetInventoriesAsync(DataTable table, string destinationTable, int batchSize = 1000)
    {
        int organizationId = 0;
        int userId = 0;
        int rowsInserted = 0;
        Guid requestNumber = Guid.NewGuid();

        // ============================================================
        // Step 0: Guard clause – stop early if DataTable is null or empty
        // ============================================================
        if (table == null || table.Rows.Count == 0)
        {
            _logger.LogWarning("Attempted to insert empty DataTable into {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }

        // ============================================================
        // Step 1: Extract OrganizationId and UserId from DataTable (if present)
        // ============================================================
        try
        {
            if (table.Columns.Contains("OrganizationId"))
                organizationId = table.Rows[0].Field<int>("OrganizationId");

            if (table.Columns.Contains("CreatedBy") || table.Columns.Contains("UserId"))
                userId = table.Columns.Contains("CreatedBy")
                    ? table.Rows[0].Field<int>("CreatedBy")
                    : table.Rows[0].Field<int>("UserId");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to extract OrganizationId/UserId from DataTable. Using defaults (0,0).");
        }

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            // ============================================================
            // Step 2: Delete existing records for same Organization + User
            // ============================================================
            string deleteSql = $"DELETE FROM {destinationTable} WHERE OrganizationId = @OrgId AND CreatedBy = @UserId";
            using (var deleteCmd = new SqlCommand(deleteSql, connection, transaction))
            {
                deleteCmd.Parameters.AddWithValue("@OrgId", organizationId);
                deleteCmd.Parameters.AddWithValue("@UserId", userId);

                int deleted = await deleteCmd.ExecuteNonQueryAsync();
                _logger.LogInformation("Deleted {Deleted} rows from {DestinationTable} for OrgId={OrgId}, UserId={UserId}",
                                       deleted, destinationTable, organizationId, userId);
            }

            // ============================================================
            // Step 3: Setup SqlBulkCopy for batch insert
            // ============================================================
            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, transaction)
            {
                DestinationTableName = destinationTable,
                BatchSize = batchSize
            };

            // Normalize column names
            foreach (DataColumn column in table.Columns)
                column.ColumnName = column.ColumnName.Trim();

            // Normalize dates
            ConvertDateColumns(table, "PurchaseDate");

            // Ensure RequestNumber column
            if (!table.Columns.Contains("RequestNumber"))
                table.Columns.Add("RequestNumber", typeof(Guid));

            foreach (DataRow row in table.Rows)
            {
                if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
                    row["RequestNumber"] = requestNumber;
            }

            // Map custom names → SQL names
            var columnMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Brand"] = "Make",
                ["CFAName"] = "Vendor",
                ["Warranty(inMonth)"] = "Warranty",
                ["EndOfLifeDate"] = "EndOfLife",
                ["IsSerialized"] = "IsSerialized"
            };

            foreach (var mapping in columnMappings)
            {
                if (table.Columns.Contains(mapping.Key))
                    table.Columns[mapping.Key].ColumnName = mapping.Value;
            }

            // Only map existing columns
            var sqlColumns = await GetSqlTableColumnsAsync(destinationTable);
            foreach (DataColumn column in table.Columns)
            {
                if (sqlColumns.Contains(column.ColumnName))
                    bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            }

            // ============================================================
            // Step 4: Execute bulk insert
            // ============================================================
            await bulkCopy.WriteToServerAsync(table);
            rowsInserted = table.Rows.Count;

            // ============================================================
            // Step 5: Commit transaction
            // ============================================================
            await transaction.CommitAsync();

            _logger.LogInformation("Inserted {RowsInserted} rows into {DestinationTable} with RequestNumber={RequestNumber} for OrgId={OrgId}, UserId={UserId}",
                                   rowsInserted, destinationTable, requestNumber, organizationId, userId);

            return (rowsInserted, requestNumber);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Bulk insert failed for table {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }
    }


    public async Task<(int RowsInserted, Guid RequestNumber)> Bulk_datacardInsertAsync(DataTable table, string destinationTable, int batchSize = 1000)
    {
        int rowsInserted = 0;
        Guid requestNumber = Guid.NewGuid(); ;

        if (table == null || table.Rows.Count == 0)
        {
            _logger.LogWarning("Attempted to insert empty DataTable into {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null)
            {
                DestinationTableName = destinationTable,
                BatchSize = batchSize
            };

            foreach (DataColumn column in table.Columns)
                column.ColumnName = column.ColumnName.Trim();


            if (table.Columns.Contains("AccountNo"))
                table.Columns["AccountNo"].ColumnName = "AccountNo";
            if (table.Columns.Contains("Service Provider"))
                table.Columns["Service Provider"].ColumnName = "ServiceProvider";
            if (table.Columns.Contains("Data Card No"))
                table.Columns["Data Card No"].ColumnName = "DatacardNumber";
            if (table.Columns.Contains("SIMNumber"))
                table.Columns["SIMNumber"].ColumnName = "SimNumber";
            if (table.Columns.Contains("Connection Type"))
                table.Columns["Connection Type"].ColumnName = "ConnectionType";
            if (table.Columns.Contains("DateofPurchase"))
                table.Columns["DateofPurchase"].ColumnName = "DateofIssue";
            if (table.Columns.Contains("MonthlyRental"))
                table.Columns["MonthlyRental"].ColumnName = "Rental";
            ConvertDateColumns(table, "DateofIssue");


            // Add RequestNumber column
            if (!table.Columns.Contains("RequestNumber"))
                table.Columns.Add("RequestNumber", typeof(Guid));

            foreach (DataRow row in table.Rows)
            {
                if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
                    row["RequestNumber"] = requestNumber;
            }

            //foreach (DataRow row in table.Rows)
            //{
            //    if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
            //        row["RequestNumber"] = requestNumber;
            //}

            var sqlColumns = await GetSqlTableColumnsAsync(destinationTable);
            foreach (DataColumn column in table.Columns)
            {
                var colName = column.ColumnName;
                if (sqlColumns.Contains(colName))
                    bulkCopy.ColumnMappings.Add(colName, colName);
            }

            await bulkCopy.WriteToServerAsync(table);
            rowsInserted = table.Rows.Count;
            return (rowsInserted, requestNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk insert failed for table {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }
    }



    /// <summary>
    /// Converts date columns to a valid DateTime format before inserting
    /// </summary>
    private void ConvertDateColumns(DataTable table, string columnName)
    {
        if (!table.Columns.Contains(columnName)) return;

        foreach (DataRow row in table.Rows)
        {
            if (row[columnName] != DBNull.Value && row[columnName] is string dateStr)
            {
                if (DateTime.TryParseExact(dateStr, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                    row[columnName] = parsedDate;  // ✅ Convert to DateTime object
                }
                else
                {
                    throw new FormatException($"Invalid date format in column {columnName}: {dateStr}");
                }
            }
        }
    }

    /// <summary>
    /// Fetches column names from SQL table dynamically
    /// </summary>
    private async Task<List<string>> GetSqlTableColumnsAsync(string tableName)
    {
        var columns = new List<string>();

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TableName";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TableName", tableName);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                columns.Add(reader.GetString(0));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve column names for table {TableName}", tableName);
        }

        return columns;
    }




    /// <summary>
    /// Adds missing columns to DataTable if they do not exist.
    /// </summary>
    public void AddMissingColumns(DataTable table, Dictionary<string, Type> columns)
    {
        foreach (var column in columns)
        {
            if (!table.Columns.Contains(column.Key))
                table.Columns.Add(column.Key, column.Value);
        }
    }

    public async Task<(int RowsInserted, Guid RequestNumber)> Bulk_UserInsertAsync(DataTable table, string destinationTable, int batchSize = 1000)
    {
        int rowsInserted = 0;
        Guid requestNumber = Guid.NewGuid(); ;

        if (table == null || table.Rows.Count == 0)
        {
            _logger.LogWarning("Attempted to insert empty DataTable into {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null)
            {
                DestinationTableName = destinationTable,
                BatchSize = batchSize
            };

            foreach (DataColumn column in table.Columns)
                column.ColumnName = column.ColumnName.Trim();


            if (table.Columns.Contains("Employee Type"))
                table.Columns["Employee Type"].ColumnName = "EmployeeType";
            if (table.Columns.Contains("Employee Code"))
                table.Columns["Employee Code"].ColumnName = "EmployeeCode";
            if (table.Columns.Contains("First Name"))
                table.Columns["First Name"].ColumnName = "FirstName";
            if (table.Columns.Contains("Last Name"))
                table.Columns["Last Name"].ColumnName = "LastName";
            if (table.Columns.Contains("Email Id"))
                table.Columns["Email Id"].ColumnName = "EmailId";
            if (table.Columns.Contains("Date of Joining"))
                table.Columns["Date of Joining"].ColumnName = "DateofJoining";
            if (table.Columns.Contains("Phone No"))
                table.Columns["Phone No"].ColumnName = "PhoneNo";
            if (table.Columns.Contains("Department"))
                table.Columns["Department"].ColumnName = "Department";
            if (table.Columns.Contains("HR_Position"))
                table.Columns["HR_Position"].ColumnName = "HR_Position";
            if (table.Columns.Contains("Gender"))
                table.Columns["Gender"].ColumnName = "Gender";
            if (table.Columns.Contains("Branch"))
                table.Columns["Branch"].ColumnName = "Branch";
            if (table.Columns.Contains("Location"))
                table.Columns["Location"].ColumnName = "Location";
            if (table.Columns.Contains("Region"))
                table.Columns["Region"].ColumnName = "Region";
            if (table.Columns.Contains("Reporting_To"))
                table.Columns["Reporting_To"].ColumnName = "Reporting_To";
            if (table.Columns.Contains("License_Type"))
                table.Columns["License_Type"].ColumnName = "License_Type";
            if (table.Columns.Contains("User_Group"))
                table.Columns["User_Group"].ColumnName = "User_Group";
            if (table.Columns.Contains("Employee_Role"))
                table.Columns["Employee_Role"].ColumnName = "Employee_Role";
            ConvertDateColumns(table, "Date_of_Joining");


            // Add RequestNumber column
            if (!table.Columns.Contains("RequestNumber"))
                table.Columns.Add("RequestNumber", typeof(Guid));

            foreach (DataRow row in table.Rows)
            {
                if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
                    row["RequestNumber"] = requestNumber;
            }

            //foreach (DataRow row in table.Rows)
            //{
            //    if (row.IsNull("RequestNumber") || string.IsNullOrWhiteSpace(row["RequestNumber"]?.ToString()))
            //        row["RequestNumber"] = requestNumber;
            //}

            var sqlColumns = await GetSqlTableColumnsAsync(destinationTable);
            foreach (DataColumn column in table.Columns)
            {
                var colName = column.ColumnName;
                if (sqlColumns.Contains(colName))
                    bulkCopy.ColumnMappings.Add(colName, colName);
            }

            await bulkCopy.WriteToServerAsync(table);
            rowsInserted = table.Rows.Count;
            return (rowsInserted, requestNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk insert failed for table {DestinationTable}", destinationTable);
            return (0, Guid.Empty);
        }
    }

}
