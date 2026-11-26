using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_EXAM
{
    internal class Answers : ICloneable
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answers(int answerid, string answertext)
        {
            AnswerId = answerid;
            AnswerText = answertext;
        }

        public object Clone()
        {
            return new Answers(AnswerId, AnswerText);
        }
        public override string ToString()
        {
            return $"{AnswerId}- {AnswerText}";
        }
    }
}