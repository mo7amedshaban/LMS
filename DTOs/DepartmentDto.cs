using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace my_api.DTOs;


[Index(nameof(Name), IsUnique = true)]
public class DepartmentDto
{
    [Key]
    public int DepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
        
    public string? Manager { get; set; }
    public string? Location { get; set; }
}