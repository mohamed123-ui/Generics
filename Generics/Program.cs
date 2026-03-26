using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserRepo repo = new UserRepo();
            repo.AddO("item");

            //IEnumerable<Dog> dogs = new List<Dog>();
            //IEnumerable<Animal> animals = dogs;
            //var logger = new Logger<int>();
            //      logger.Icreement();
            //      logger.Icreement();
            //      logger.Icreement();
            //      Console.WriteLine(Logger<int>.counter);
        }
        //class Logger<T>
        //{
        //    public static int counter =0;
        //    public void Icreement()
        //    {
        //        counter++;
        //    }
        //}

        ////class Animal { };
        //class Dog  : Animal{ }


        interface IRepo <T>{
            void AddO(T Item);
        }
        public class UserRepo : IRepo<string>
        {       
            public void AddO(string Item)
            {
                Console.WriteLine(Item);
            }
        }
    }
}
