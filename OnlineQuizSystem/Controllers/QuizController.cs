using Microsoft.AspNetCore.Mvc;
using OnlineQuizSystem.Models;

namespace OnlineQuizSystem.Controllers
{
    public class QuizController : Controller
    {
        private readonly OnlineQuizDbContext _context;

        public QuizController(OnlineQuizDbContext context)
        {
            _context = context;
        }

        // Static quiz state variables
        private static List<Question> quizQuestions = new();
        private static int score = 0;
        private static int questionIndex = 0;
        private static int currentExamId = 0;

        // GET: /Quiz/SelectExam
        public IActionResult SelectExam()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Auth");

            var exams = _context.Exams.ToList();
            return View(exams);
        }

        // POST: /Quiz/SelectExam
        [HttpPost]
        public IActionResult SelectExam(int examId)
        {
            currentExamId = examId;
            return RedirectToAction("Start");
        }

        // Start quiz
        public IActionResult Start()
        {
            quizQuestions = _context.Questions
                .Where(q => q.ExamId == currentExamId)
                .ToList();

            questionIndex = 0;
            score = 0;

            return RedirectToAction("Question");
        }

        // GET: /Quiz/Question
        public IActionResult Question()
        {
            if (questionIndex >= quizQuestions.Count)
            {
                int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

                _context.Results.Add(new Result
                {
                    UserId = userId,
                    ExamId = currentExamId,
                    Score = score
                });

                _context.SaveChanges();
                return RedirectToAction("Result");
            }

            var currentQuestion = quizQuestions[questionIndex];
            return View(currentQuestion);
        }

        // POST: /Quiz/Question
        [HttpPost]
        public IActionResult Question(string SelectedAnswer)
        {
            var currentQuestion = quizQuestions[questionIndex];

            var correctAnswer = currentQuestion.CorrectAnswer?.Trim().ToLower();
            var userAnswer = SelectedAnswer?.Trim().ToLower();

            // Debug log
            Console.WriteLine($"Correct: {correctAnswer} | User: {userAnswer}");

            if (correctAnswer == userAnswer)
                score++;

            questionIndex++;
            return RedirectToAction("Question");
        }

        // GET: /Quiz/Result
        public IActionResult Result()
        {
            int totalQuestions = quizQuestions.Count;
            int correctQuestions = score;
            int incorrectQuestions = totalQuestions - correctQuestions;
            int totalMarks = totalQuestions;
            int obtainedMarks = correctQuestions;

            double percentage = totalQuestions > 0
                ? ((double)obtainedMarks / totalMarks) * 100
                : 0;

            string remark = percentage >= 80 ? "Excellent"
                          : percentage >= 60 ? "Good"
                          : percentage >= 40 ? "Average"
                          : "Needs Improvement";

            // Set data for Result view
            ViewBag.TotalQuestions = totalQuestions;
            ViewBag.CorrectQuestions = correctQuestions;
            ViewBag.IncorrectQuestions = incorrectQuestions;
            ViewBag.TotalMarks = totalMarks;
            ViewBag.ObtainedMarks = obtainedMarks;
            ViewBag.Percentage = Math.Round(percentage, 2);
            ViewBag.Remark = remark;

            // Reset static quiz state
            quizQuestions = new();
            score = 0;
            questionIndex = 0;
            currentExamId = 0;

            return View();
        }
    }
}
