using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamnationManagementSystem
{
    internal class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string text, string level, int mark, string correctAnswer) : base(text, level, mark, correctAnswer)
        {
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[Choose One] {Text} (Level: {Level}, Mark: {Mark})");
        }
        public override bool CheckAnswer(string answer)
        {
            return answer == CorrectAnswer;
        }
    }
}
