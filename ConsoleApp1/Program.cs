using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace consoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Form myForm = new Form();
            myForm.Text = "hello";
            myForm.ShowDialog();

            List<int> intlist = new List<int>() { 1, 2, 3 };
            int x = intlist[2];
            Console.WriteLine(x);
    }
     }
}
