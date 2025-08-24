using System;
using System.Collections.Generic;

namespace OnlineQuizSystem.Models;

public partial class Exam
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
