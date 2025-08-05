using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Questions
{
    #region QuestionType
    public enum QuestionType
    {
        TrueOrFalse = 1,
        MCQ = 2
    }

    #endregion

    public abstract class Question
    {
        public string Header;
        public string Body;
        public int Mark;
        public QuestionType Type;

        public Question(string header, string body, int mark, QuestionType type)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Type = type;
        }

        public abstract void ShowQuestion();
    }
}

    


