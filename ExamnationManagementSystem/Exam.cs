using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamnationManagementSystem
{
    internal class Exam
    {
        public List<Question> Questions { get; set; } = new List<Question>();
        public DateTime ExamDate { get; set; } = DateTime.Now;
        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }
        public void StartExam()
        {
            Console.WriteLine($"\nExam Date: {ExamDate}");
            Console.WriteLine($"Total Questions: {Questions.Count}\n");
            int totalScore = 0;
            int studentScore = 0;
            foreach (var item in Questions)
            {
                item.DisplayQuestion();
                Console.Write("Your Answer: ");
                string answer = Console.ReadLine();
                if (item.CheckAnswer(answer))
                    studentScore += item.Mark;

                totalScore += item.Mark;
            }
            Console.WriteLine($"Your Score: {studentScore}/{totalScore}");
        }
    }
}
