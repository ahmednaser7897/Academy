using Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static Application.Resources.LocalizableHelber;
namespace Application.DTOs.Courses;

using Domain.Entities;
using static Application.Resources.LocalizableHelber;

public class CourseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int SectionsCount { get; set; }

    public static CourseDto FromEntit(Course model)
    {
        return new CourseDto
        {
            Id = model.Id,
            Name = GetLocalized(model.NameEn, model.NameAr),
            Price = model.Price,
            SectionsCount = model.Sections.Count
        };
    }
}
