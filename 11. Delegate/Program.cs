using System.Text;

namespace _11._Delegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter string");
            var str = Console.ReadLine();
            MyClass cls = new MyClass(str);
            Func funcDell = new Func(cls.Reverse);

            funcDell += cls.Space;
            Run run = new Run();
            run.runFunc(funcDell, str);
        }
    }
}
