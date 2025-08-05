using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Exam
{
    public class FinalExam : Exam
    {
        public FinalExam(int time,int numberOfQuestion) : base (time , numberOfQuestion) 
        { 
            
        }

        public override void ShowExam()
        {
            Console.WriteLine($"\n Final Exam - Time: {Time} mins");
            Console.WriteLine("==================================\n");

            int totalMarks = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] != null)
                {
                    Console.WriteLine($"Q{i + 1}:");
                    Questions[i].ShowQuestion();
                    totalMarks += Questions[i].Mark;
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"Q{i + 1}: [No question assigned]");
                }
            }

            Console.WriteLine($"Total Marks: {totalMarks}");
        }

    }
}
