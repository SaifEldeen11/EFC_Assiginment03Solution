using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.Models
{
    internal class Instructor
    {
        #region By conversion
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Adress { get; set; }
        public int? Bonus { get; set; }
        public int Salary { get; set; }
        public int HourRate { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        #endregion


        #region Data Annotation
        //[Key]
        //public int Id { get; set; }

        //[Required]
        //[MaxLength(100)]
        //public string Name { get; set; }

        //[MaxLength(200)]
        //public string? Adress { get; set; }

        //public int? Bonus { get; set; }

        //[Required]
        //public int Salary { get; set; }

        //[Required]
        //public int HourRate { get; set; } 
        #endregion
    }
}
