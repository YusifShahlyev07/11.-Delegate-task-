using System;
using System.Collections.Generic;
using System.Text;

namespace _11._Delegate
{
    public delegate void Func(string data);
    public class MyClass
    {
        public MyClass(string? str)
        {
            Str = str;
        }

        public string? Str { get; set; }
        public void Space(string str)
        {
            string new_str = "";
            for (int i = 0; i < str.Length; i++)
            {
                new_str +=  str[i];
                if (i != str.Length-1)
                {
                    new_str += "_";
                }
            }
            str = new_str;
            Console.WriteLine(str);
        }

        public void Reverse(string str)
        {
            string? new_str  = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                new_str += str[i];
            }
            str = new_str;
            Console.WriteLine(new_str);
        }
    }
}
