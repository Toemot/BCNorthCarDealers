namespace BCNorthCarDealerAPI.Models;

public class Car
{
    public int CarId { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public decimal Price { get; set; }
    public string VIN { get; set; } = "";
    public string? Color { get; set; }
    public string Status { get; set; } = "Available";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
    public int? DealerId { get; set; } // For inventory assignment
}

public class Customer
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
}

public class Dealer
{
    public int DealerId { get; set; }
    public string DealerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
}

public class Sale
{
    public int SaleId { get; set; }
    public int CustomerId { get; set; }
    public int CarId { get; set; }
    public int DealerId { get; set; }
    public decimal SalePrice { get; set; }
    public DateTime SaleDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
}

// Response wrapper for third-party API
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int Count { get; set; }
    public T? Data { get; set; }
    public ApiError? Error { get; set; }
}

public class ApiError
{
    public string Code { get; set; } = "";
    public string Message { get; set; } = "";
}

// Full sale details for third-party API
public class SaleDetail
{
    public int SaleId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal SalePrice { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public CustomerInfo? Customer { get; set; }
    public CarInfo? Car { get; set; }
    public DealerInfo? Dealer { get; set; }
}

public class CustomerInfo
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
}

public class CarInfo
{
    public int CarId { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public string VIN { get; set; } = "";
    public string? Color { get; set; }
}

public class DealerInfo
{
    public int DealerId { get; set; }
    public string DealerName { get; set; } = "";
    public string Email { get; set; } = "";
}
