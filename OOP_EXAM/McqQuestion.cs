using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using OOP_EXAM;

namespace OOPExam
{
    internal class McqQuestion : Question
    {
        public McqQuestion(string header, string body, int mark, Answers[] answers, int correctAnswerId) :
            base(header, body, mark, answers, answers.First(a => a.AnswerId == correctAnswerId))
        {
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}:   Mark {Mark}");

            foreach (Answers answer in Answers)
            {
                Console.WriteLine(answer);   
            }
        }
    }
}