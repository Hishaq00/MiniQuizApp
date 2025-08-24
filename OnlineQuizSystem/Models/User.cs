using System;
using System.Collections.Generic;

namespace OnlineQuizSystem.Models;

public partial class User
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
