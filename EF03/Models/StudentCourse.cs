using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03Demo.Models
{
    public class StudentCourse
    {
        public int courseID {  get; set; }
        public virtual Course Course { get; set; }
        public int StudentID { get; set; }
        public virtual Student Student { get; set; }
        public int Grade { get; set; }
    }
}
