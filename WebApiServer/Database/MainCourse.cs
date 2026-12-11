using System;
using System.Collections.Generic;

namespace WebApiServer.Database;

public partial class MainCourse
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
