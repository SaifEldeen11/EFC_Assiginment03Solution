using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.Models
{
    internal class Student
    {
        #region By Convension [Old way ]
        public int Id { get; set; }
        public string FName { get; set; }
        public string? LName { get; set; }
        public string? Address { get; set; }
        public int St_Age { get; set; }

        // Relationship mapping
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();

        

        public override string ToString()
        {
            return $"Id {Id} , FName {FName} ,Address{Address},St_Age {St_Age} ";
        }
        #endregion

        #region Data Annotation
        //[Key]
        //[Required]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //public int Stud_Id { get; set; }

        //[Column("Student_First_Name",TypeName = "varchar")]
        //[Required]
        //public string FName { get; set; }

        //[Column("Student_Last_Name",TypeName = "varchar")]
        //public string? LName { get; set; }
        //[Column ("StudentAdress",TypeName ="varchar")]
        //public string? Address { get; set; }
        //[Column("Student's_Age")]
        //[Required]
        //public int St_Age { get; set; } 
        #endregion
    }
}
