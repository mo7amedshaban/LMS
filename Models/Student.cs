using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using my_api.Validation;

#nullable enable

namespace my_api.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; }
        [AgeRange]
        public int Age { get; set; }
        
        public string? Address { get; set; }
        public string? Image { get; set; }
    }
}