using OOPExam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OOP_EXAM
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(TimeSpan time, McqQuestion[] questions) : base(time, questions.Cast<Question>().ToArray())
        {
        }

        public override void ShowExam()
        {
            var result = AskQuestions("Practical Exam");
            ShowResults("Practical Exam Results:", result.Answers, result.Elapsed);
        }
    }
}