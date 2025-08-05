using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Questions
{
    public class MCQQuestion : Question
    {
        public Answer[] Answers;
        public int CorrectAnswerIndex;

        public MCQQuestion(string header, string body, int mark, Answer[] answers, int correctAnswerIndex) : base(header, body, mark, QuestionType.MCQ)
        {
            Answers = answers;
            CorrectAnswerIndex = correctAnswerIndex;
        }
        

        public override void ShowQuestion()
        {
            if (Answers != null)
            
            Console.WriteLine($" {Header} :: {Body} :: ({Mark} Marks)");
            for (int i = 0; i < Answers.Length; i++)
            {
                Answers[i].ShowAnswer();
            }
        }
    }
}
    


