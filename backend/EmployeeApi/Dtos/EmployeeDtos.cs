using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Dtos;

public record EmployeeDto(
    int Id, string FirstName, string LastName, string Email, string? Phone,
    string Position, decimal Salary, DateOnly HireDate, bool IsActive,
    int DepartmentId, string DepartmentName);

public record DepartmentDto(int Id, string Name);

public class EmployeeUpsertDto
{
    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\+?[0-9\- ]{8,15}$", ErrorMessage = "Invalid phone number.")]
    public string? Phone { get; set; }

    [Required, StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Range(0, 10_000_000)]
    public decimal Salary { get; set; }

    [Required]
    public DateOnly HireDate { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Department is required.")]
    public int DepartmentId { get; set; }
}
