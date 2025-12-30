using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class TeacherForStudent : BaseEntity 
    {
        private Teacher tch;
        private Student std;

        public Teacher Tch { get => tch; set => tch = value; }
        public Student Std { get => std; set => std = value; }
    }
}
