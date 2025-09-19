using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HW_01_BSEF23M039
{
    internal class Student
    {
        public int Id;
        public string Name;
        public int Age;
        public string Department;

        public Student()
        {
            Id = 0;
            Name = null;
            Age = 0;
            Department = null;
        }
        public Student(int id, string name, int age, string department)
        {
            Id = id;
            Name = name;
            Age = age;
            Department = department;
        }
        public override string ToString()
        {
            return $"{Id},{Name},{Age}, {Department}";
        }
        
    }
}
