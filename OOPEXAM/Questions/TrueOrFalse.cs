using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Questions
{
    public class TrueOrFalse : Question
    {
        public bool CorrectAnwser;

        public TrueOrFalse(string header, string body, int mark, bool correctAnswer) : base(header, body, mark, QuestionType.TrueOrFalse)
        {
           bool  CorrectAnswer = correctAnswer;
        }
         

        public override void ShowQuestion()
        {
            Console.WriteLine($" {Header} :: {Body} :: ({Mark} Marks)");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }


    }


}
