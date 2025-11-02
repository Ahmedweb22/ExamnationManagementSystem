using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamnationManagementSystem
{
    public abstract class Question
    {
        public Question(string text, string level, int mark, string correctAnswer)
        {
            Text = text;
            Level = level;
            Mark = mark;
            CorrectAnswer = correctAnswer;
        }

        public string Text { get; set; }
        public string Level { get; set; }
        public int Mark { get; set; }
        public string CorrectAnswer { get; set; }
        public abstract void DisplayQuestion();
        public abstract bool CheckAnswer(string answer);
    }
}
