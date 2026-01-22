using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BCNorthCarDealerAPI.Models;

namespace BCNorthCarDealerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly string _connectionString;

    public CarsController(string connectionString) => _connectionString = connectionString;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cars = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT c.CarId, c.Make, c.Model, c.Year, c.Price, c.VIN, c.Color, c.Status, c.CreatedDate, di.DealerId
            FROM Cars c
            LEFT JOIN DealerInventory di ON c.CarId = di.CarId
            WHERE c.IsActive = 1
            ORDER BY c.Make, c.Model", conn);
        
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
                status = reader.GetString(7),
                createdDate = reader.GetDateTime(8),
                dealerId = reader.IsDBNull(9) ? (int?)null : reader.GetInt32(9)
            });
        }
        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT c.CarId, c.Make, c.Model, c.Year, c.Price, c.VIN, c.Color, c.Status, c.CreatedDate, di.DealerId
            FROM Cars c
            LEFT JOIN DealerInventory di ON c.CarId = di.CarId
            WHERE c.CarId = @Id AND c.IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return NotFound(new { error = "Car not found" });
        
        return Ok(new {
            carId = reader.GetInt32(0),
            make = reader.GetString(1),
            model = reader.GetString(2),
            year = reader.GetInt32(3),
            price = reader.GetDecimal(4),
            vin = reader.GetString(5),
            color = reader.IsDBNull(6) ? null : reader.GetString(6),
            status = reader.GetString(7),
            createdDate = reader.GetDateTime(8),
            dealerId = reader.IsDBNull(9) ? (int?)null : reader.GetInt32(9)
        });
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable()
    {
        var cars = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT c.CarId, c.Make, c.Model, c.Year, c.Price, c.VIN, c.Color, di.DealerId
            FROM Cars c
            INNER JOIN DealerInventory di ON c.CarId = di.CarId
            WHERE c.IsActive = 1 AND c.Status = 'Available'
            ORDER BY c.Make, c.Model", conn);
        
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
                dealerId = reader.GetInt32(7)
            });
        }
        return Ok(cars);
    }

    [HttpGet("dealer/{dealerId}")]
    public async Task<IActionResult> GetByDealer(int dealerId, [FromQuery] string? status = null)
    {
        var cars = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        var sql = @"
            SELECT c.CarId, c.Make, c.Model, c.Year, c.Price, c.VIN, c.Color, c.Status
            FROM Cars c
            INNER JOIN DealerInventory di ON c.CarId = di.CarId
            WHERE di.DealerId = @DealerId AND c.IsActive = 1";
        if (!string.IsNullOrEmpty(status)) sql += " AND c.Status = @Status";
        sql += " ORDER BY c.Make, c.Model";
        
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@DealerId", dealerId);
        if (!string.IsNullOrEmpty(status)) cmd.Parameters.AddWithValue("@Status", status);
        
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
    public async Task<IActionResult> Create([FromBody] Car car)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var transaction = conn.BeginTransaction();
        
        try
        {
            // Insert car
            using var cmd = new SqlCommand(@"
                INSERT INTO Cars (Make, Model, Year, Price, VIN, Color, Status)
                OUTPUT INSERTED.CarId
                VALUES (@Make, @Model, @Year, @Price, @VIN, @Color, @Status)", conn, transaction);
            cmd.Parameters.AddWithValue("@Make", car.Make);
            cmd.Parameters.AddWithValue("@Model", car.Model);
            cmd.Parameters.AddWithValue("@Year", car.Year);
            cmd.Parameters.AddWithValue("@Price", car.Price);
            cmd.Parameters.AddWithValue("@VIN", car.VIN);
            cmd.Parameters.AddWithValue("@Color", (object?)car.Color ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", car.Status);
            
            var carId = (int)await cmd.ExecuteScalarAsync();
            
            // Add to dealer inventory if dealerId provided
            if (car.DealerId.HasValue)
            {
                using var invCmd = new SqlCommand(@"
                    INSERT INTO DealerInventory (DealerId, CarId) VALUES (@DealerId, @CarId)", conn, transaction);
                invCmd.Parameters.AddWithValue("@DealerId", car.DealerId.Value);
                invCmd.Parameters.AddWithValue("@CarId", carId);
                await invCmd.ExecuteNonQueryAsync();
            }
            
            transaction.Commit();
            return CreatedAtAction(nameof(GetById), new { id = carId }, new { carId, message = "Car created successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            transaction.Rollback();
            return Conflict(new { error = "A car with this VIN already exists" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Car car)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var transaction = conn.BeginTransaction();
        
        try
        {
            using var cmd = new SqlCommand(@"
                UPDATE Cars SET Make = @Make, Model = @Model, Year = @Year, Price = @Price, 
                VIN = @VIN, Color = @Color, Status = @Status
                WHERE CarId = @Id AND IsActive = 1", conn, transaction);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Make", car.Make);
            cmd.Parameters.AddWithValue("@Model", car.Model);
            cmd.Parameters.AddWithValue("@Year", car.Year);
            cmd.Parameters.AddWithValue("@Price", car.Price);
            cmd.Parameters.AddWithValue("@VIN", car.VIN);
            cmd.Parameters.AddWithValue("@Color", (object?)car.Color ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", car.Status);
            
            var rows = await cmd.ExecuteNonQueryAsync();
            if (rows == 0) { transaction.Rollback(); return NotFound(new { error = "Car not found" }); }
            
            // Update dealer inventory if dealerId provided
            if (car.DealerId.HasValue)
            {
                using var delCmd = new SqlCommand("DELETE FROM DealerInventory WHERE CarId = @CarId", conn, transaction);
                delCmd.Parameters.AddWithValue("@CarId", id);
                await delCmd.ExecuteNonQueryAsync();
                
                using var invCmd = new SqlCommand("INSERT INTO DealerInventory (DealerId, CarId) VALUES (@DealerId, @CarId)", conn, transaction);
                invCmd.Parameters.AddWithValue("@DealerId", car.DealerId.Value);
                invCmd.Parameters.AddWithValue("@CarId", id);
                await invCmd.ExecuteNonQueryAsync();
            }
            
            transaction.Commit();
            return Ok(new { message = "Car updated successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            transaction.Rollback();
            return Conflict(new { error = "A car with this VIN already exists" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand("UPDATE Cars SET IsActive = 0 WHERE CarId = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound(new { error = "Car not found" }) : Ok(new { message = "Car deleted successfully" });
    }
}
