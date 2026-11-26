using OOPExam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OOP_EXAM
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; private set; }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }
        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }
        public void CreateExam()
        {
            int examType = InputHelper.ReadInt("Enter the type of exam (1 for Practical, 2 for Final):", 1, 2);
            int minutes = InputHelper.ReadInt("Please enter the time for the exam (30 to 180 minutes):", 30, 180);
            int count = InputHelper.ReadInt("Please enter the number of questions:", 1);

            TimeSpan time = TimeSpan.FromMinutes(minutes);

            if (examType == 1)
            {
                McqQuestion[] questions = new McqQuestion[count];

                for (int i = 0; i < count; i++)
                {
                    Console.Clear();
                    questions[i] = ReadMcqQuestion();
                }

                CreateExam(new PracticalExam(time, questions));
            }
            else
            {
                Question[] questions = new Question[count];

                for (int i = 0; i < count; i++)
                {
                    Console.Clear();
                    Console.WriteLine($"Enter details for question {i + 1}:");
                    int type = InputHelper.ReadInt("Choose question type: 1 for MCQ, 2 for True/False:", 1, 2);

                    Console.Clear();
                    if (type == 1)
                        questions[i] = ReadMcqQuestion();
                    else
                        questions[i] = ReadTrueFalseQuestion();
                }

                CreateExam(new FinalExam(time, questions));
            }
        }

        public static McqQuestion ReadMcqQuestion()
        {
            string body = InputHelper.ReadNonEmpty("Please enter the question body:");
            int mark = InputHelper.ReadInt("Please enter the question mark:", 1);

            Console.WriteLine("Choices of Question:");
            Answers[] answers = new Answers[4];

            for (int i = 0; i < answers.Length; i++)
            {
                string text = InputHelper.ReadNonEmpty($"Please enter choice number {i + 1}:");
                while (answers.Take(i).Any(a => a.AnswerText.Equals(text, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("This choice already exists. Please enter a different one:");
                    text = InputHelper.ReadNonEmpty("");
                }

                answers[i] = new Answers(i + 1, text);
            }

            int correctId = InputHelper.ReadInt("Please enter the ID of the correct answer (1 to 4):", 1, 4);

            return new McqQuestion("MCQ Question", body, mark, answers, correctId);
        }

        public static TrueFalseQuestion ReadTrueFalseQuestion()
        {
            string body = InputHelper.ReadNonEmpty("Please enter the question body:");
            int mark = InputHelper.ReadInt("Please enter the question mark:", 1);
            int correctId = InputHelper.ReadInt("Please enter the ID of the correct answer (1 for True, 2 for False):", 1, 2);

            return new TrueFalseQuestion("True | False Question", body, mark, correctId == 1);
        }

        public override string ToString()
        {
            return $"Subject: {SubjectName} (Id: {SubjectId})";
        }
    }
}