using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamnationManagementSystem
{
    internal class MultipleChoiceQuestion : Question
    {
        public string[] Options { get; set; } 
        public MultipleChoiceQuestion(string text, string level, int mark, string correctAnswer, string[] options) : base(text, level, mark, correctAnswer)
        {
            Options = options;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[Multiple Choice] {Text} (Level: {Level}, Mark: {Mark})");
        }
        public override bool CheckAnswer(string answer)
        {
            return answer.Trim() == CorrectAnswer.Trim();
        }
    }
}
