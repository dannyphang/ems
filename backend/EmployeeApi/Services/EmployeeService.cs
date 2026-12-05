using Microsoft.EntityFrameworkCore;
using EmployeeApi.Data;
using EmployeeApi.Dtos;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync(string? search);
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(EmployeeUpsertDto dto);
    Task<EmployeeDto?> UpdateAsync(int id, EmployeeUpsertDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<DepartmentDto>> GetDepartmentsAsync();
}

/// <summary>Thrown for business-rule violations; mapped to HTTP 400/409 by the middleware.</summary>
public class BusinessException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class EmployeeService(AppDbContext db) : IEmployeeService
{
    public async Task<List<EmployeeDto>> GetAllAsync(string? search)
    {
        var q = db.Employees.AsNoTracking().Include(e => e.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(e => e.FirstName.Contains(s) || e.LastName.Contains(s)
                          || e.Email.Contains(s) || e.Position.Contains(s));
        }

        return await q.OrderBy(e => e.FirstName).ThenBy(e => e.LastName)
                      .Select(e => ToDto(e)).ToListAsync();
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var e = await db.Employees.AsNoTracking().Include(x => x.Department)
                                  .FirstOrDefaultAsync(x => x.Id == id);
        return e is null ? null : ToDto(e);
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeUpsertDto dto)
    {
        await ValidateAsync(dto, null);

        var e = new Employee();
        Map(dto, e);
        db.Employees.Add(e);
        await db.SaveChangesAsync();

        return (await GetByIdAsync(e.Id))!;
    }

    public async Task<EmployeeDto?> UpdateAsync(int id, EmployeeUpsertDto dto)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return null;

        await ValidateAsync(dto, id);
        Map(dto, e);
        e.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return false;

        db.Employees.Remove(e);
        await db.SaveChangesAsync();
        return true;
    }

    public Task<List<DepartmentDto>> GetDepartmentsAsync() =>
        db.Departments.AsNoTracking().OrderBy(d => d.Name)
          .Select(d => new DepartmentDto(d.Id, d.Name)).ToListAsync();

    private async Task ValidateAsync(EmployeeUpsertDto dto, int? currentId)
    {
        var email = dto.Email.Trim().ToLower();
        if (await db.Employees.AnyAsync(x => x.Email.ToLower() == email && x.Id != currentId))
            throw new BusinessException("An employee with this email already exists.", 409);

        if (!await db.Departments.AnyAsync(d => d.Id == dto.DepartmentId))
            throw new BusinessException("Selected department does not exist.");

        if (dto.HireDate > DateOnly.FromDateTime(DateTime.Today))
            throw new BusinessException("Hire date cannot be in the future.");
    }

    private static void Map(EmployeeUpsertDto dto, Employee e)
    {
        e.FirstName = dto.FirstName.Trim();
        e.LastName = dto.LastName.Trim();
        e.Email = dto.Email.Trim();
        e.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
        e.Position = dto.Position.Trim();
        e.Salary = dto.Salary;
        e.HireDate = dto.HireDate;
        e.IsActive = dto.IsActive;
        e.DepartmentId = dto.DepartmentId;
    }

    private static EmployeeDto ToDto(Employee e) => new(
        e.Id, e.FirstName, e.LastName, e.Email, e.Phone, e.Position, e.Salary,
        e.HireDate, e.IsActive, e.DepartmentId, e.Department?.Name ?? "");
}
