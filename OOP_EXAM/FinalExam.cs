using OOPExam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OOP_EXAM
{
    internal class FinalExam : Exam
    {
        public FinalExam(TimeSpan time, Question[] questions) : base(time, questions)
        {
            if (questions.Any(q => !(q is McqQuestion || q is TrueFalseQuestion)))
            {
                throw new ArgumentException(
                    "Final Exam accepts MCQ and True/False questions only.");
            }
        }
        public override void ShowExam()
        {
            var result = AskQuestions("Final Exam");
            ShowResults("Final Exam Results:", result.Answers, result.Elapsed);
        }
    }
}