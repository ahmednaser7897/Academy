using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Courses;

public class CreateCourseDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }
    [Required(ErrorMessage = "English Name is required")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "English Name must be at least 5 characters long and at most 100 characters long")]
    public required string NameEn { get; set; }

    [Required(ErrorMessage = "Arabic Name is required")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Arabic Name must be at least 5 characters long and at most 100 characters long")]
    public required string NameAr { get; set; }

    [Range(1000, 10000)]
    public required decimal Price { get; set; }
    public Course ToEntit()
    {
        return new Course
        {
            Id = Id,
            NameEn = NameEn,
            NameAr = NameAr,
            Price = Price,
        };
    }
}