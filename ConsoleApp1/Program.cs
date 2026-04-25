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

            Student stu = new Student();
            stu["math"] = 100;
            var mathscore = stu["math"];
            Console.WriteLine(mathscore);
    }
     }
    class Student
    {

        private Dictionary<string,int> scoreDictionary = new Dictionary<string,int>();
            
        public int? this[string subject]
        {
            get 
            {
                if (this.scoreDictionary.ContainsKey(subject))
                {
                    return this.scoreDictionary[subject];
                 }
                 else
                {
                    return null;
                 }
            }
            set 
            {
                 if(value.HasValue==false)
                 {
                    throw new Exception("Score cannot be null.");
                 }
                 if(this.scoreDictionary.ContainsKey(subject))
                 {
                    this.scoreDictionary[subject] = value.Value;
                 }
                else
                {
                    this.scoreDictionary.Add(subject, value.Value);
                 }
            }
        }
    }
}
