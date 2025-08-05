using OOPEXAM.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Exam
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"\n Practical Exam - Time: {Time} mins");
            Console.WriteLine("====================================\n");

            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] != null)
                {
                    Console.WriteLine($"Q{i + 1}:");
                    Questions[i].ShowQuestion();
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"Q{i + 1}: [No question assigned]");
                }
            }

            Console.WriteLine(" Correct Answers:");
            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] is MCQQuestion mcq)
                {
                    Console.WriteLine($"Q{i + 1}: {mcq.Answers[mcq.CorrectAnswerIndex].AnswerText}");
                }
            }
        }

    }



}
