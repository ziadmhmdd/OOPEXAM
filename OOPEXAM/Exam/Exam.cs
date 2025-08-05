using OOPEXAM.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Exam
{
    public abstract class Exam
    {
        public int Time;
        public int NumberOfQuestions;
        public Question[] Questions;

        public Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[NumberOfQuestions];
        }

        public abstract void ShowExam();
    }
    

}
