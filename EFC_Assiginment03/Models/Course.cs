using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.Models
{
    internal class Course
    {
        #region By Convension
        public int Id { get; set; }
        public int Duration { get; set; }
        public int Name { get; set; }
        public string CName { get; set; }
        public string? Description { get; set; }

        public ICollection<Student> Students { get; set; } = new HashSet<Student>();

        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

        public ICollection<Topic> Topics { get; set; } = new HashSet<Topic>();

        public int? TopicId { get; set; }
        public Topic? Topic { get; set; }

        #endregion

        #region Data Annotation
        //[Key]
        //[Required]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("Course_Id")]
        //public int C_Id { get; set; }

        //[Column("Course_Duration")]
        //[Required]
        //public int Duration { get; set; }
        //[Column("Course_Name")]
        //[Required]
        //public int Name { get; set; }
        //[Column("Course's Description")]
        //public string? Description { get; set; }
        #endregion
    }
}
