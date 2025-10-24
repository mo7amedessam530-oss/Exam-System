using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_System
{
    internal class Program
    {

        public class clsAnswer
        {
            public int AnswerId { get; set; }
            public string AnswerText { get; set; }

            public clsAnswer(int AnswerId, string AnswerText)
            {
                this.AnswerId = AnswerId;
                this.AnswerText = AnswerText;
            }

            public override string ToString()
            {
                return $"{AnswerId}. {AnswerText}";
            }
        }

        public class clsQuestion
        {
            public string Header { get; set; }
            public string Body { get; set; }
            public double Mark { get; set; }
            public List<clsAnswer> Answers { get; set; } = new List<clsAnswer>();
            public int CorrectAnswerId { get; set; }

            public clsQuestion(string Header, string Body, double Mark)
            {
                this.Header = Header;
                this.Body = Body;
                this.Mark = Mark;
            }

            public void DisplayQuestion()
            {
                Console.WriteLine($"{Header}: {Body} (Mark: {Mark})");
                foreach (var answer in Answers)
                {
                    Console.WriteLine(answer);
                }
            }
        }

        public abstract class clsExam
        {
            public TimeSpan TimeOfExam { get; set; }
            public List<clsQuestion> Questions { get; set; } = new List<clsQuestion>();

            public clsExam(TimeSpan examTime)
            {
                TimeOfExam = examTime;
            }

            protected abstract bool ShowImmediateResult { get; }

            public void ShowExam()
            {
                double totalMarks = 0;
                double gainedMarks = 0;

                Console.WriteLine($"--- {GetType().Name} ---");
                Console.WriteLine($"Exam Time: {TimeOfExam.TotalMinutes} Minutes\n");

                foreach (var question in Questions)
                {
                    bool correct = AskQuestion(question, ShowImmediateResult);
                    if (correct) gainedMarks += question.Mark;
                    totalMarks += question.Mark;
                    Console.WriteLine();
                }
                Console.WriteLine("-------------------------------");
                Console.WriteLine($"Your Grade is : {gainedMarks} / {totalMarks}");
                Console.WriteLine("-------------------------------");

            }

            private bool AskQuestion(clsQuestion question, bool showImmediateResult)
            {
                question.DisplayQuestion();
                Console.Write("\nEnter your Answer Number : ");

                bool isValid = int.TryParse(Console.ReadLine(), out int userAnswer);
                if (!isValid) return false;

                bool isCorrect = userAnswer == question.CorrectAnswerId;

                if (showImmediateResult)
                {
                    if (isCorrect)
                        Console.WriteLine("\nCorrect :-)");
                    else
                        Console.WriteLine($"\nWrong!! The Right Answer is: {question.CorrectAnswerId} :-(\n");
                }

                return isCorrect;
            }
        

        }

        public class clsFinalExam : clsExam
        {
            public clsFinalExam(TimeSpan examTime) : base(examTime) { }

            protected override bool ShowImmediateResult => true;
        }

        public class clsPracticalExam : clsExam
        {
            public clsPracticalExam(TimeSpan examTime) : base(examTime) { }

            protected override bool ShowImmediateResult => true;
        }

        public class Subject
        {
            public int SubjectId { get; set; }
            public string SubjectName { get; set; }
            public clsExam ExamOfSubject { get; private set; }

            public Subject(int ID, string Name)
            {
                this.SubjectId = ID;
                this.SubjectName = Name;
            }

            public void CreateExam(clsExam exam)
            {
                ExamOfSubject = exam;
            }

            public void ShowExam()
            {
                if (ExamOfSubject == null)
                {
                    Console.WriteLine("No Exam Created for this Subject :-(");
                    return;
                }

                Console.WriteLine($"\nSubject: {SubjectName}\n");
                ExamOfSubject.ShowExam();
            }

            public override string ToString()
            {
                return $"Subject ID : {SubjectId}, Name : {SubjectName}";
            }
        }

        static void Main(string[] args)
        {
            //Subject
            Subject ylyQuestions = new Subject(1, "YLY Important Questions");
            Subject ylyPersonalQuestions = new Subject(2, "YLY Personal Questions");

            //Exams Final & Practical 
            clsFinalExam finalExam = new clsFinalExam(TimeSpan.FromMinutes(45)); //Look How to Use TimeSpan
            clsPracticalExam practicalExam = new clsPracticalExam(TimeSpan.FromMinutes(30));

            //Questions for Final Exam 
            clsQuestion q1 = new clsQuestion("Q1", "Who is the Current OR Head of YLY Fayoum ?", 5);
            q1.Answers.Add(new clsAnswer(1, "Abdelrahman Owais"));
            q1.Answers.Add(new clsAnswer(2, "Mohamed Essam"));
            q1.Answers.Add(new clsAnswer(3, "Shahd Adel"));
            q1.CorrectAnswerId = 3;

            clsQuestion q2 = new clsQuestion("Q2", "Who is Leader Logistics ???", 3);
            q2.Answers.Add(new clsAnswer(1, "Abdoo Owais"));
            q2.Answers.Add(new clsAnswer(2, "Menna Ahmed "));
            q2.Answers.Add(new clsAnswer(3, "Soussana"));
            q2.CorrectAnswerId = 1;

            clsQuestion q3 = new clsQuestion("Q3", "How Many Main Departments in YLY Fayoum u have ?", 3);
            q3.Answers.Add(new clsAnswer(1, "3"));
            q3.Answers.Add(new clsAnswer(2, "5"));
            q3.Answers.Add(new clsAnswer(3, "4"));
            q3.CorrectAnswerId = 3;

            
            finalExam.Questions.Add(q1);
            finalExam.Questions.Add(q2);
            finalExam.Questions.Add(q3);

            //Questions for Practical Exam 
            clsQuestion p1 = new clsQuestion("Q1", "Who is Said You Are Badaam ya Esaam ?", 2);
            p1.Answers.Add(new clsAnswer(1, "Kotp"));
            p1.Answers.Add(new clsAnswer(2, "Me"));
            p1.Answers.Add(new clsAnswer(3, "Mahmoud"));
            p1.CorrectAnswerId = 1;

            practicalExam.Questions.Add(p1);

            //Assign Exams to Subjects
            ylyQuestions.CreateExam(finalExam);
            ylyPersonalQuestions.CreateExam(practicalExam);

            //Display System
            Console.WriteLine("Welcome to YLY Internal Exam System");
            Console.WriteLine("------------------------------------");

            Console.WriteLine("Choose the Subject u Want to Take :");
            Console.WriteLine("1. YLY Questions ");
            Console.WriteLine("2. YLY Personal Questions");

            Console.Write("Enter Your Choice : ");
            int Choice;
            int.TryParse(Console.ReadLine(), out Choice);

            if (Choice == 1)
                ylyQuestions.ShowExam();
            else if (Choice == 2)
                ylyPersonalQuestions.ShowExam();
            else
                Console.WriteLine("Invalid choice!");

        }
    }
}
