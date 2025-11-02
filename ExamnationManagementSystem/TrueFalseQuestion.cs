using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamnationManagementSystem
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string text, string level, int mark, string correctAnswer) : base(text, level, mark, correctAnswer)
        {
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[True/False] {Text} (Level: {Level}, Mark: {Mark})");
        }
        public override bool CheckAnswer(string answer)
        {
            return answer.Trim().ToLower() == CorrectAnswer.Trim().ToLower();
        }
    }
}
