using OOPExam;

namespace OOP_EXAM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(101, "OOP");

            subject.CreateExam();

            Console.Clear();

            if (InputHelper.ReadYesNo("Do You Want To Start Exam (Y | N)"))
            {
                subject.Exam.ShowExam();
            }
        }
    }
}
