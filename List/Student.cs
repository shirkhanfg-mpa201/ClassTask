using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace List
{
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public Student(int id , string name) { 
        ID=id;
            Name=name;

            IsActive=false;
                

        
        }
    }
}
