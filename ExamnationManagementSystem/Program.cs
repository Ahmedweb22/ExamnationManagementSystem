using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

namespace ExamnationManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = new List<Question>();
          Exam exam = new Exam();
            Console.WriteLine("Welcome to the Examination Management System");
            Console.WriteLine("Please select a mode:");
            Console.WriteLine("1. Doctor");
            Console.WriteLine("2. Student");
            int mode = int.Parse(Console.ReadLine());
            if(mode == 1)
            {
                string text , level , correctAnswer;
                int mark;
                string[] option = new string[4];
                Console.WriteLine("How many questions do you want to add?");
                int count = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine(" Select question type:");
                    Console.WriteLine("1. True/False question");
                    Console.WriteLine("2. Choose one question");
                    Console.WriteLine("3.Multiple choice question");
                    int type = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter question level:");
                     level = Console.ReadLine();
                    Console.WriteLine("Enter question text:");
                    text = Console.ReadLine();
                    if (type == 1)
                    {
                        Console.WriteLine("Enter Correct Answer(T/F):");
                        correctAnswer = Console.ReadLine();
                        Console.WriteLine("Enter mark:");
                        mark = Convert.ToInt32(Console.ReadLine());
                        TrueFalseQuestion question = new(text, level, mark, correctAnswer);
                        exam.AddQuestion(question);
                    }
                    else if(type == 2)
                    {
                        Console.WriteLine("Enter Correct Answer:");
                        correctAnswer = Console.ReadLine();
                        Console.WriteLine("Enter mark:");
                        mark = Convert.ToInt32(Console.ReadLine());
                        ChooseOneQuestion question = new(text, level, mark, correctAnswer);
                        exam.AddQuestion(question);
                    }
                    else if( type == 3)
                    {
                        for(int j=0; j < 4; j++)
                        {
                            Console.WriteLine($"Enter option {j + 1}:");
                            option[j] = Console.ReadLine();
                            Console.WriteLine("Enter Correct Answer:");
                            correctAnswer = Console.ReadLine();
                            Console.WriteLine("Enter mark:");
                            mark = Convert.ToInt32(Console.ReadLine());
                            MultipleChoiceQuestion question = new(text, level, mark, correctAnswer , option);
                            exam.AddQuestion(question);
                        }
                    }
                    else
                    {
                        Console.WriteLine("The Type Is Not Found");
                    }

                }
            }
            else if( mode == 2)
                {
                exam.StartExam();
            }
            else
            {
                Console.WriteLine("The Mode Is Not Found");
            }

        }
    }
}