using System;
using System.Collections.Generic;
using System.Text;

namespace _11._Delegate
{
    public class Run
    {
        public void runFunc(Func funcDell, string str)
        {
            funcDell.Invoke(str);
        }
    }
}
