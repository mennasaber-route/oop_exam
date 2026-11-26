using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace OOP_EXAM
{
    internal abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answers[] Answers { get; set; }
        public Answers RightAnswer { get; set; }

        public Question(string header,string body,int mark,Answers[] answers,Answers rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = answers;
            RightAnswer = rightAnswer;
        }
        public bool IsCorrect(int answerId)
        {
            return RightAnswer.AnswerId == answerId;
        }
        public int CompareTo(Question other)
        {
            return Mark.CompareTo(other.Mark);
        }
        public object Clone()
        {
            Answers[] clonedAnswers = new Answers[Answers.Length];

            for (int i = 0; i < Answers.Length; i++)
            {
                clonedAnswers[i] = (Answers)Answers[i].Clone();
            }

            Answers clonedRightAnswer = clonedAnswers.First(a => a.AnswerId == RightAnswer.AnswerId);

            Question clonedQuestion = (Question)this.MemberwiseClone();

            clonedQuestion.Answers = clonedAnswers;
            clonedQuestion.RightAnswer = clonedRightAnswer;

            return clonedQuestion;
        }
        public override string ToString()
        {
            return $"{Header}: {Body} (Mark: {Mark})";
        }
        public abstract void DisplayQuestion();
    }

}
