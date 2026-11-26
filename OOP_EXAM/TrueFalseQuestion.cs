using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace OOP_EXAM
{
    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark, bool correctAnswer) : base(header, body, mark, new Answers[]
            {
                new Answers(1, "True"),
                new Answers(2, "False")
            },
            correctAnswer ? new Answers(1, "True") : new Answers(2, "False"))
        { }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}:   Mark {Mark}");
            Console.WriteLine($"True/False Question: {Body}");

            foreach (Answers answer in Answers)
            {
                Console.WriteLine(answer);   
            }
        }
    }
}