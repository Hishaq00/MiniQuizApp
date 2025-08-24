using System;
using System.Collections.Generic;

namespace OnlineQuizSystem.Models;

public partial class Result
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ExamId { get; set; }

    public int Score { get; set; }

    public DateTime? DateTaken { get; set; }

    public virtual Exam Exam { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
