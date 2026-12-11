using System;
using System.Collections.Generic;

namespace WebApiServer.Database;

public partial class Course
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int MainCourseId { get; set; }

    public int TeacherId { get; set; }

    public virtual MainCourse MainCourse { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
