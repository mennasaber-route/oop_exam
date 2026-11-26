using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace OOP_EXAM
{
    internal abstract class Exam
    {
        public TimeSpan Time { get; set; }

        protected Question[] Questions { get; set; }

        public int NumberOfQuestions
        {
            get { return Questions.Length; }
        }

        public Exam(TimeSpan time, Question[] questions)
        {
            Time = time;
            Questions = questions;
        }

        public abstract void ShowExam();
        public int ReadAnswer(Question question)
        {
            int answerId;

            while (true)
            {
                Console.WriteLine("Enter your answer ID:");

                if (int.TryParse(Console.ReadLine(), out answerId) && question.Answers.Any(a => a.AnswerId == answerId))
                {
                    return answerId;
                }

                Console.WriteLine("Invalid answer. Try again.");
            }
        }
        public (List<int> Answers, TimeSpan Elapsed) AskQuestions(string title)
        {
            Console.Clear();
            Console.WriteLine(title);

            List<int> studentAnswers = new List<int>();
            Stopwatch stopwatch = Stopwatch.StartNew();

            int number = 1;
            foreach (Question question in Questions)
            {
                Console.WriteLine($"Question {number}: {question.Body}");
                question.DisplayQuestion();
                studentAnswers.Add(ReadAnswer(question));
                number++;
            }

            stopwatch.Stop();
            return (studentAnswers, stopwatch.Elapsed);
        }

        public void ShowResults(string title, List<int> studentAnswers, TimeSpan elapsed)
        {
            Console.Clear();
            Console.WriteLine(title);

            int grade = 0;
            int totalMarks = 0;
            int number = 1;

            foreach (Question question in Questions)
            {
                int studentAnswerId = studentAnswers[number - 1];
                string studentAnswerText = question.Answers.First(a => a.AnswerId == studentAnswerId).AnswerText;

                Console.WriteLine($"Question {number}: {question.Body}");
                Console.WriteLine($"Your Answer => {studentAnswerText}");
                Console.WriteLine($"Correct Answer => {question.RightAnswer.AnswerText}");
                Console.WriteLine();

                totalMarks += question.Mark;
                if (question.IsCorrect(studentAnswerId))
                {
                    grade += question.Mark;
                }

                number++;
            }

            Console.WriteLine($"Your Grade is {grade} from {totalMarks}");
            Console.WriteLine($"Time = {elapsed}");
            Console.WriteLine("Thank you");
        }
    }
}