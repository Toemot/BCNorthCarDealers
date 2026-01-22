using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BCNorthCarDealerAPI.Models;

namespace BCNorthCarDealerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly string _connectionString;

    public CustomersController(string connectionString) => _connectionString = connectionString;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT CustomerId, FirstName, LastName, Email, Phone, Address, CreatedDate
            FROM Customers WHERE IsActive = 1 ORDER BY LastName, FirstName", conn);
        
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            customers.Add(new {
                customerId = reader.GetInt32(0),
                firstName = reader.GetString(1),
                lastName = reader.GetString(2),
                email = reader.GetString(3),
                phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                address = reader.IsDBNull(5) ? null : reader.GetString(5),
                createdDate = reader.GetDateTime(6)
            });
        }
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand(@"
            SELECT CustomerId, FirstName, LastName, Email, Phone, Address, CreatedDate
            FROM Customers WHERE CustomerId = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return NotFound(new { error = "Customer not found" });
        
        return Ok(new {
            customerId = reader.GetInt32(0),
            firstName = reader.GetString(1),
            lastName = reader.GetString(2),
            email = reader.GetString(3),
            phone = reader.IsDBNull(4) ? null : reader.GetString(4),
            address = reader.IsDBNull(5) ? null : reader.GetString(5),
            createdDate = reader.GetDateTime(6)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer customer)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        try
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO Customers (FirstName, LastName, Email, Phone, Address)
                OUTPUT INSERTED.CustomerId
                VALUES (@FirstName, @LastName, @Email, @Phone, @Address)", conn);
            cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
            cmd.Parameters.AddWithValue("@LastName", customer.LastName);
            cmd.Parameters.AddWithValue("@Email", customer.Email);
            cmd.Parameters.AddWithValue("@Phone", (object?)customer.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)customer.Address ?? DBNull.Value);
            
            var id = (int)await cmd.ExecuteScalarAsync();
            return CreatedAtAction(nameof(GetById), new { id }, new { customerId = id, message = "Customer created successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            return Conflict(new { error = "A customer with this email already exists" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Customer customer)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        try
        {
            using var cmd = new SqlCommand(@"
                UPDATE Customers SET FirstName = @FirstName, LastName = @LastName, Email = @Email,
                Phone = @Phone, Address = @Address
                WHERE CustomerId = @Id AND IsActive = 1", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
            cmd.Parameters.AddWithValue("@LastName", customer.LastName);
            cmd.Parameters.AddWithValue("@Email", customer.Email);
            cmd.Parameters.AddWithValue("@Phone", (object?)customer.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)customer.Address ?? DBNull.Value);
            
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows == 0 ? NotFound(new { error = "Customer not found" }) : Ok(new { message = "Customer updated successfully" });
        }
        catch (SqlException ex) when (ex.Number == 2627)
        {
            return Conflict(new { error = "A customer with this email already exists" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand("UPDATE Customers SET IsActive = 0 WHERE CustomerId = @Id AND IsActive = 1", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        
        var rows = await cmd.ExecuteNonQueryAsync();
        return rows == 0 ? NotFound(new { error = "Customer not found" }) : Ok(new { message = "Customer deleted successfully" });
    }
}
