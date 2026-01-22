using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BCNorthCarDealerAPI.Models;

namespace BCNorthCarDealerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly string _connectionString;

    public SalesController(string connectionString) => _connectionString = connectionString;

    // Third-party API: Get all sales with full details
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await GetSalesWithDetails(null, null, null, null);
        return Ok(new ApiResponse<List<SaleDetail>> { Success = true, Count = sales.Count, Data = sales });
    }

    // Third-party API: Get single sale with full details
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sales = await GetSalesWithDetails(id, null, null, null);
        if (sales.Count == 0)
            return NotFound(new ApiResponse<object> { Success = false, Error = new ApiError { Code = "NOT_FOUND", Message = $"Sale with ID {id} not found" } });
        return Ok(new ApiResponse<SaleDetail> { Success = true, Count = 1, Data = sales[0] });
    }

    // Third-party API: Filter sales by date range, dealer, or customer
    [HttpGet("filter")]
    public async Task<IActionResult> Filter([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, 
        [FromQuery] int? dealerId, [FromQuery] int? customerId)
    {
        var sales = await GetSalesWithDetails(null, startDate, endDate, dealerId, customerId);
        return Ok(new ApiResponse<List<SaleDetail>> { Success = true, Count = sales.Count, Data = sales });
    }

    // Internal: Create sale (for frontend)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Sale sale)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var transaction = conn.BeginTransaction();
        
        try
        {
            // Check if car is available
            using var checkCmd = new SqlCommand("SELECT Status FROM Cars WHERE CarId = @CarId AND IsActive = 1", conn, transaction);
            checkCmd.Parameters.AddWithValue("@CarId", sale.CarId);
            var status = await checkCmd.ExecuteScalarAsync() as string;
            
            if (status == null) { transaction.Rollback(); return NotFound(new { error = "Car not found" }); }
            if (status != "Available") { transaction.Rollback(); return BadRequest(new { error = "Car is not available for sale" }); }
            
            // Create sale
            using var cmd = new SqlCommand(@"
                INSERT INTO Sales (CustomerId, CarId, DealerId, SalePrice, SaleDate, PaymentMethod, Notes)
                OUTPUT INSERTED.SaleId
                VALUES (@CustomerId, @CarId, @DealerId, @SalePrice, @SaleDate, @PaymentMethod, @Notes)", conn, transaction);
            cmd.Parameters.AddWithValue("@CustomerId", sale.CustomerId);
            cmd.Parameters.AddWithValue("@CarId", sale.CarId);
            cmd.Parameters.AddWithValue("@DealerId", sale.DealerId);
            cmd.Parameters.AddWithValue("@SalePrice", sale.SalePrice);
            cmd.Parameters.AddWithValue("@SaleDate", sale.SaleDate == default ? DateTime.Now : sale.SaleDate);
            cmd.Parameters.AddWithValue("@PaymentMethod", (object?)sale.PaymentMethod ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", (object?)sale.Notes ?? DBNull.Value);
            
            var saleId = (int)await cmd.ExecuteScalarAsync();
            
            // Update car status to Sold
            using var updateCmd = new SqlCommand("UPDATE Cars SET Status = 'Sold' WHERE CarId = @CarId", conn, transaction);
            updateCmd.Parameters.AddWithValue("@CarId", sale.CarId);
            await updateCmd.ExecuteNonQueryAsync();
            
            transaction.Commit();
            return CreatedAtAction(nameof(GetById), new { id = saleId }, new { saleId, message = "Sale created successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            transaction.Rollback();
            return Conflict(new { error = "This car has already been sold" });
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // Internal: Update sale (for frontend)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Sale sale)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            UPDATE Sales SET SalePrice = @SalePrice, SaleDate = @SaleDate, PaymentMethod = @PaymentMethod, Notes = @Notes
            WHERE SaleId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@SalePrice", sale.SalePrice);
        cmd.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
        cmd.Parameters.AddWithValue("@PaymentMethod", (object?)sale.PaymentMethod ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Notes", (object?)sale.Notes ?? DBNull.Value);
        
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound(new { error = "Sale not found" }) : Ok(new { message = "Sale updated successfully" });
    }

    // Internal: Delete sale (for frontend)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var transaction = conn.BeginTransaction();
        
        try
        {
            // Get the car ID before deleting
            using var getCmd = new SqlCommand("SELECT CarId FROM Sales WHERE SaleId = @Id", conn, transaction);
            getCmd.Parameters.AddWithValue("@Id", id);
            var carId = await getCmd.ExecuteScalarAsync();
            
            if (carId == null) { transaction.Rollback(); return NotFound(new { error = "Sale not found" }); }
            
            // Delete sale
            using var delCmd = new SqlCommand("DELETE FROM Sales WHERE SaleId = @Id", conn, transaction);
            delCmd.Parameters.AddWithValue("@Id", id);
            await delCmd.ExecuteNonQueryAsync();
            
            // Set car back to Available
            using var updateCmd = new SqlCommand("UPDATE Cars SET Status = 'Available' WHERE CarId = @CarId", conn, transaction);
            updateCmd.Parameters.AddWithValue("@CarId", carId);
            await updateCmd.ExecuteNonQueryAsync();
            
            transaction.Commit();
            return Ok(new { message = "Sale deleted successfully" });
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // Helper: Get sales with full details (reused by multiple endpoints, >20 lines)
    private async Task<List<SaleDetail>> GetSalesWithDetails(int? saleId, DateTime? startDate, DateTime? endDate, 
        int? dealerId, int? customerId = null)
    {
        var sales = new List<SaleDetail>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        var sql = @"
            SELECT s.SaleId, s.SaleDate, s.SalePrice, s.PaymentMethod, s.Notes,
                   c.CustomerId, c.FirstName, c.LastName, c.Email,
                   car.CarId, car.Make, car.Model, car.Year, car.VIN, car.Color,
                   d.DealerId, d.DealerName, d.Email
            FROM Sales s
            INNER JOIN Customers c ON s.CustomerId = c.CustomerId
            INNER JOIN Cars car ON s.CarId = car.CarId
            INNER JOIN Dealers d ON s.DealerId = d.DealerId
            WHERE 1=1";
        
        if (saleId.HasValue) sql += " AND s.SaleId = @SaleId";
        if (startDate.HasValue) sql += " AND s.SaleDate >= @StartDate";
        if (endDate.HasValue) sql += " AND s.SaleDate <= @EndDate";
        if (dealerId.HasValue) sql += " AND s.DealerId = @DealerId";
        if (customerId.HasValue) sql += " AND s.CustomerId = @CustomerId";
        sql += " ORDER BY s.SaleDate DESC";
        
        using var cmd = new SqlCommand(sql, conn);
        if (saleId.HasValue) cmd.Parameters.AddWithValue("@SaleId", saleId.Value);
        if (startDate.HasValue) cmd.Parameters.AddWithValue("@StartDate", startDate.Value);
        if (endDate.HasValue) cmd.Parameters.AddWithValue("@EndDate", endDate.Value);
        if (dealerId.HasValue) cmd.Parameters.AddWithValue("@DealerId", dealerId.Value);
        if (customerId.HasValue) cmd.Parameters.AddWithValue("@CustomerId", customerId.Value);
        
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            sales.Add(new SaleDetail
            {
                SaleId = reader.GetInt32(0),
                SaleDate = reader.GetDateTime(1),
                SalePrice = reader.GetDecimal(2),
                PaymentMethod = reader.IsDBNull(3) ? null : reader.GetString(3),
                Notes = reader.IsDBNull(4) ? null : reader.GetString(4),
                Customer = new CustomerInfo
                {
                    CustomerId = reader.GetInt32(5),
                    FirstName = reader.GetString(6),
                    LastName = reader.GetString(7),
                    Email = reader.GetString(8)
                },
                Car = new CarInfo
                {
                    CarId = reader.GetInt32(9),
                    Make = reader.GetString(10),
                    Model = reader.GetString(11),
                    Year = reader.GetInt32(12),
                    VIN = reader.GetString(13),
                    Color = reader.IsDBNull(14) ? null : reader.GetString(14)
                },
                Dealer = new DealerInfo
                {
                    DealerId = reader.GetInt32(15),
                    DealerName = reader.GetString(16),
                    Email = reader.GetString(17)
                }
            });
        }
        return sales;
    }
}
