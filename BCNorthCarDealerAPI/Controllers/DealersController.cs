using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BCNorthCarDealerAPI.Models;

namespace BCNorthCarDealerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DealersController : ControllerBase
{
    private readonly string _connectionString;

    public DealersController(string connectionString) => _connectionString = connectionString;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var dealers = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT DealerId, DealerName, Email, Phone, Address, CreatedDate
            FROM Dealers WHERE IsActive = 1 ORDER BY DealerName", conn);
        
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            dealers.Add(new {
                dealerId = reader.GetInt32(0),
                dealerName = reader.GetString(1),
                email = reader.GetString(2),
                phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                address = reader.IsDBNull(4) ? null : reader.GetString(4),
                createdDate = reader.GetDateTime(5)
            });
        }
        return Ok(dealers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT DealerId, DealerName, Email, Phone, Address, CreatedDate
            FROM Dealers WHERE DealerId = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return NotFound(new { error = "Dealer not found" });
        
        return Ok(new {
            dealerId = reader.GetInt32(0),
            dealerName = reader.GetString(1),
            email = reader.GetString(2),
            phone = reader.IsDBNull(3) ? null : reader.GetString(3),
            address = reader.IsDBNull(4) ? null : reader.GetString(4),
            createdDate = reader.GetDateTime(5)
        });
    }

    [HttpGet("{id}/inventory")]
    public async Task<IActionResult> GetInventory(int id)
    {
        var cars = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT c.CarId, c.Make, c.Model, c.Year, c.Price, c.VIN, c.Color, c.Status
            FROM Cars c
            INNER JOIN DealerInventory di ON c.CarId = di.CarId
            WHERE di.DealerId = @DealerId AND c.IsActive = 1
            ORDER BY c.Make, c.Model", conn);
        cmd.Parameters.AddWithValue("@DealerId", id);
        
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            cars.Add(new {
                carId = reader.GetInt32(0),
                make = reader.GetString(1),
                model = reader.GetString(2),
                year = reader.GetInt32(3),
                price = reader.GetDecimal(4),
                vin = reader.GetString(5),
                color = reader.IsDBNull(6) ? null : reader.GetString(6),
                status = reader.GetString(7)
            });
        }
        return Ok(cars);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Dealer dealer)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        try
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO Dealers (DealerName, Email, Phone, Address)
                OUTPUT INSERTED.DealerId
                VALUES (@DealerName, @Email, @Phone, @Address)", conn);
            cmd.Parameters.AddWithValue("@DealerName", dealer.DealerName);
            cmd.Parameters.AddWithValue("@Email", dealer.Email);
            cmd.Parameters.AddWithValue("@Phone", (object?)dealer.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)dealer.Address ?? DBNull.Value);
            
            var id = (int)await cmd.ExecuteScalarAsync();
            return CreatedAtAction(nameof(GetById), new { id }, new { dealerId = id, message = "Dealer created successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            return Conflict(new { error = "A dealer with this email already exists" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Dealer dealer)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        try
        {
            using var cmd = new SqlCommand(@"
                UPDATE Dealers SET DealerName = @DealerName, Email = @Email, Phone = @Phone, Address = @Address
                WHERE DealerId = @Id AND IsActive = 1", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@DealerName", dealer.DealerName);
            cmd.Parameters.AddWithValue("@Email", dealer.Email);
            cmd.Parameters.AddWithValue("@Phone", (object?)dealer.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)dealer.Address ?? DBNull.Value);
            
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows == 0 ? NotFound(new { error = "Dealer not found" }) : Ok(new { message = "Dealer updated successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            return Conflict(new { error = "A dealer with this email already exists" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand("UPDATE Dealers SET IsActive = 0 WHERE DealerId = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound(new { error = "Dealer not found" }) : Ok(new { message = "Dealer deleted successfully" });
    }
}
