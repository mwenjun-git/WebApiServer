using System;
using System.Collections.Generic;

namespace WebApiServer.Database;

public partial class VwCourse
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int MainCourseId { get; set; }
}
