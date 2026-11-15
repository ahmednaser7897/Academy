using Domain.Abstraction;

namespace Domain.Entities;

public class Course : IEntity<int>
{
    public required string NameEn { get; set; }
    public required string NameAr { get; set; }
    public required decimal Price { get; set; }

    // one course may has many sections (Optional)
    // but one section must has one course (Required)
    // so we will add CourseId to Section table
    public ICollection<Section> Sections { get; set; } = [];
    public override string ToString()
    {
        return $"Course Name: {NameEn} | Id: {Id} | Price {Price}";
    }
}

