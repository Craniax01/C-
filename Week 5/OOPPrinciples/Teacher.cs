namespace OOPPrinciples
{
    public class Teacher
    {
        public string Name = "";

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Not virtual: child classes cannot override this.
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("NepaliTeacher teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
        // Teaching() is not overridden — inherits the base behaviour.
    }
}
