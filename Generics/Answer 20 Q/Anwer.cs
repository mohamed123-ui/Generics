using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Generics.Answer_20_Q
{
    internal class Anwer
    {
        //q1
        /// generic class => uses parameter type (T) inested of specifec type
        /// why => reuse code , type safity , good preformance => no boxing =boxing
        /// 
        //q2 
        //    public class Container<T>
        //    {
        //        private T item;
        //        public void Add( T Value)=> item = Value;
        //        public T Get()
        //        {
        //            return item;
        //        }
        //    }
        //}


        //q3 
        //public class Pair<Tkey, Tvalue>
        //{
        //    public Tkey Key { get; set; }
        //    public Tvalue Value { get; set; }
        //}

        //q4 
        // generic method =>A generic method declares its own type parameter(s). It can exist in both generic and non-generic classes
        //void Swap<T>(ref T a, ref T b)
        //{
        //    T temp = a;
        //    a = b;
        //    b = temp;

        //q 5
        //T FindMax<T>(T a,T b) where T : IComparable<T>
        //{
        //    return a.CompareTo(b)>0 ?a:b;


        /// q6 
        ///  generic inhertanc => define contracts with type parameters. Classes implementing them specify the actual types
        ///  cpublic interface IRepository<T> where T : class
        //T? GetById(int id);
        //    IEnumerable<T> GetAll();
        //    void Add(T entity);
        //    void Update(T entity);
        //    void Delete(int id);

        //q 7
        // must be value type => int , double 
        //class StructName <T> where T : struct
        //{
        //    public T Value { get; set; }
        //}

        //Q 8
        // MUST be referance type => string , obj 
        //class ClassName <T> where T : class
        //{
        //    public T   Value { get; set; }      
        //}
        // Q9 
        //Requires parameterless constructor
        // class Logger <T> where T : new()
        //{
        //    public T Add(T item)
        //    {
        //        return new T();
        //    }
        //}

        // q10 

        // requires T to implement a specific interface. This enables calling interface methods on type parameter
        //class Processor<T> where T : IDisposable
        //{
        //    public void Process(T item)
        //    {
        //        item.Dispose();
        //    }
        //}

        //q 11 
        // class inherit from parent class 
        //class Animal { }

        //class Zoo<T> where T : Animal
        //{
        //}

        //   q12
        //    class Test<T>
        //where T : class, IDisposable, new()
        //    {
        //    }


        //q13
        //returns the default value for type T: null for reference types, 0/false for value types


        // q14
        //class SafeList<T>
        //{
        //    private List<T> list =new List<T>();
        //    public void Add(T item)
        //    {

        //        list.Add(item); 
        //    }
        //   public T GetValue( int i )
        //    {

        //        if (i < 0 || i >= list.Count)
        //            return default;

        //        return list[i];
        //    }

        //q 15 
        // Allows using a derived type where a base type is expected (output only)
        //IEnumerable<Dog> dogs = new List<Dog>();
        //IEnumerable<Animal> animals = dogs; // valid    }


        //q16
        ////Allows using a base type where a derived type is expected(input only).

        ////Action<Animal> act = a => Console.WriteLine(a);
        //Action<Dog> dogAct = act;


        //q17
        //  | Feature | Covariance     | Contravariance |
        //| --------- | -------------- | -------------- |
        //| Keyword   | out            | in             |
        //| Direction | Derived → Base | Base → Derived |
        //| Usage     | Output         | Input          |


        //q18
        //Each closed generic type has its own static members 

        //example 
        //class Test<T>
        //{
        //    public static int Counter;
        //    }
        //    Test<int>.Counter = 5;
        //Test<string>.Counter = 10;

        //}


        //q19
        //classes can inherit from other generic or non-generic classes. Several patterns are possibl
        //class Base<T> { }

        //class Child : Base<int> { }

        class CacheItem<T>
        {
            public T Value { get; set; }
            public DateTime Expiration { get; set; }
        }

        class Cache<TKey, TValue>
        {
            private Dictionary<TKey, CacheItem<TValue>> data =
                new Dictionary<TKey, CacheItem<TValue>>();

            public void Add(TKey key, TValue value, int seconds)
            {
                data[key] = new CacheItem<TValue>
                {
                    Value = value,
                    Expiration = DateTime.Now.AddSeconds(seconds)
                };
            }

            public TValue Get(TKey key)
            {
                if (!data.ContainsKey(key))
                    return default;

                var item = data[key];

                if (DateTime.Now > item.Expiration)
                {
                    data.Remove(key);
                    return default;
                }

                return item.Value;
            }

            public bool Contains(TKey key)
            {
                return data.ContainsKey(key);
            }

            public void Remove(TKey key)
            {
                data.Remove(key);
            }
        }
    }
}