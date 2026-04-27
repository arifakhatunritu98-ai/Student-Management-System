using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
    public abstract class Base
    {
        public int Id {  get; set; }
        
    }

    public class Student:Base
    {
        public string Name { get; set; }
        public int Age {  get; set; }

        public string Details()
        {
            return $"Name:{Name},Age:{Age}";
        }
    }

    public class Teacher : Base
    {
        public string Name {  get; set; }
    }

    public class Subject : Base
    {
        public string SubjectName { get; set; }

    }
    public class Enrollment : Base
    {
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
    }


    public interface IRepository<T>where T:Base
    {
        T GetById(int Id);
        IEnumerable<T> GetAll();
        void Range(IEnumerable<T> values);
        void Add(T value);
        void Update(T value);
        void Delete(int Id);

    }
    public class GenericRepo<T>: IRepository<T> where T : Base
    {
        private List<T> data = new List<T>();
        public void Add(T value)
        {
            data.Add(value);

        }

        public void Range (IEnumerable<T> values)
        {
            foreach (var item in values)
            {
                data.Add(item);  
            }
        }

        public void Delete(int id)
        {
            var item = data.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                data.Remove(item);
            }
        }


        public IEnumerable<T> GetAll()
        {
            return data;
        }
        public T GetById(int Id)
        {
            return data .FirstOrDefault(x => x.Id == Id);

        }

        public void Update(T value)
        {
            var old=data.FirstOrDefault(x=>x.Id== value.Id);
            if (old != null)
            {
                old.Id = value.Id;
            }

        }


    }

    public interface IInfoFactory
    {
        IRepository<T> createRepo<T>() where T : Base;
    }
    public class StudentFactory: IInfoFactory
    {
        public IRepository<T> createRepo<T>() where T : Base
        {
            return new GenericRepo<T>();
        }

    }

    public class FactoryPattern
    {
        IInfoFactory iteam;
        public FactoryPattern(IInfoFactory iteam)
        {
            this.iteam = iteam;
        }

        public void Run()
        {
            IRepository<Student> student = iteam.createRepo<Student>();
            student.Range(new Student[]
                {
                    new Student() { Id=101,Name="Arifa",Age=28 },
                    new Student() { Id=102,Name="Khadiza",Age=29 },
                    new Student() { Id=103,Name="Fatema",Age=25 },
                    new Student() { Id=104,Name="Jannat",Age=26 },
                    new Student() { Id=105,Name="Ikrama",Age=27}
                });
        }
    }


}
