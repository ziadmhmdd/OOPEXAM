using OOPEXAM.Exam;
using OOPEXAM.Questions;

namespace OOPEXAM
{
    internal class Program
    {
        static void Main()
        {
            int choice;

            // Loop To Choose Exam
            do
            {
                Console.WriteLine("Choose Ypure Exam : ");
                Console.WriteLine("1 - Final Exam");
                Console.WriteLine("2 - Practical Exam");
                Console.Write("Youre Choice is : ");

                string input = Console.ReadLine();

                bool valid = int.TryParse(input, out choice);

                if (!valid || (choice != 1 && choice != 2))
                {
                    Console.WriteLine("Incorrect Choice, Try again :( ");
                }

            } while (choice != 1 && choice != 2);

            // Choose  Final
            if (choice == 1)
            {
                Console.WriteLine(" Final Exam");

                // Answers
                Answer[] answers1 = new Answer[]
                {
                new Answer(1, "C#"),
                new Answer(2, "Java"),
                new Answer(3, "Python"),
                new Answer(4, "PHP")
                };

                // Create Questions
                MCQQuestion q1 = new MCQQuestion("Language", "Which language is used in .NET?", 5, answers1, 0);
                TrueOrFalse q2 = new TrueOrFalse("OOP", "Does C# support OOP?", 2, true);

                // Create Exam
                FinalExam finalExam = new FinalExam(60, 2);
                finalExam.Questions[0] = q1;
                finalExam.Questions[1] = q2;

                // Connect With Subjects
                Subject subject = new Subject(130, "Analysis of Algorithms");
                subject.CreateExam(finalExam);
                subject.ShowSubjectExam();
            }

            // Choose Practical
            else if (choice == 2)
            {
                Console.WriteLine(" Practical Exam");

                // Answers
                Answer[] answers2 = new Answer[]
                {
                new Answer(1, "SSD"),
                new Answer(2, "HDD"),
                new Answer(3, "RAM"),
                new Answer(4, "CPU")
                };

                // Create Questions
                MCQQuestion q1 = new MCQQuestion("Hardware", "Which is volatile memory?", 5, answers2, 2);
                MCQQuestion q2 = new MCQQuestion("Storage", "Which has faster speed?", 5, answers2, 0);

                // Create Exam
                PracticalExam practicalExam = new PracticalExam(30, 2);
                practicalExam.Questions[0] = q1;
                practicalExam.Questions[1] = q2;

                // Connect With Subject 
                Subject subject = new Subject(102, "Computer Hardware");
                subject.CreateExam(practicalExam);
                subject.ShowSubjectExam();
            }

            Console.ReadLine();  
        }


    }
}

