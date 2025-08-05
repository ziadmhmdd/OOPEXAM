using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPEXAM.Exam
{
    public class Subject
    {
        public int SubjectId;
        public string SubjectName;
        public Exam Exam;

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        public void ShowSubjectExam()
        {
            Console.WriteLine($" Subject: {SubjectName} (ID: {SubjectId})");
            if (Exam != null)
            {
                Exam.ShowExam();
            }
            else
            {
                Console.WriteLine(" No exam created for this subject yet :(");
            }
        }

    }
}
