using System;
using System.Collections.Generic;

namespace WebApiServer.Database;

public partial class Teacher
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
