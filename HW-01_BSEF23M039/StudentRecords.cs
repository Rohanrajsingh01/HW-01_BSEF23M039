using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_01_BSEF23M039
{
    internal class StudentRecords
    {
        public void SaveStudent(Student student)
        {
            FileStream fileStream = null;
            fileStream = new FileStream("Students.txt", FileMode.Append);
            StreamWriter writer = null;
            writer = new StreamWriter(fileStream);
            writer.WriteLine(student.ToString());
            writer.Close();
            fileStream.Close();

        }
        public List<Student> GetStudents()
        {
            FileStream fout = null;
            fout = new FileStream("Students.txt", FileMode.OpenOrCreate);
            StreamReader streamReader = null;
            streamReader = new StreamReader(fout);
            string line = String.Empty;
            List<Student> students = new List<Student>();

            while ((line = streamReader.ReadLine()) != null)
            {
                string[] data = line.Split(',');
                Student student = new Student
                {
                    Id = int.Parse(data[0]),
                    Name = data[1],
                    Age = int.Parse(data[2]),
                    Department = data[3],
                };
                students.Add(student);
            }

            streamReader.Close();
            fout.Close();

            return students;
        }

    }
}
