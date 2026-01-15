using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_AbstractClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Animal> animals = new List<Animal>
                {
                    new Cat(),
                    new Dog()
                };
            foreach (var item in animals)
            {
                item.Speak();
            }
        }
    }
}
