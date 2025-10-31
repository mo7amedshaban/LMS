using System.ComponentModel.DataAnnotations;
using my_api.Validation;

namespace my_api.DTOs;

public class StudentDto
{
    [Key]
    public int StudentId { get; set; }
    public string Name { get; set; }
    [AgeRange]

    public int Age { get; set; }
        
    public string? Address { get; set; }
    public string? Image { get; set; }
}