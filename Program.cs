namespace Arv
{
    internal class Program
    {


        //Skapa en basklass Person med Name och Age.
        //Skapa en subklass Student med ett extra fält StudentId och en metod PrintStudentInfo().
// Skapa ett Student-objekt och visa att det ärver både Name och Age.
        static void Main(string[] args)
        {
            Student student = new Student();
            student.Name = "Irina";
            student.Age = 23;
            student.StudentId = 12345;
            student.PrintStudentInfo();
        }
    }
}
