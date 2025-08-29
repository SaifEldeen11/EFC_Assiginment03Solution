using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.Models
{
    internal class Department
    {
        #region By Convension
        public int Id { get; set; }
        public string Name { get; set; }
        public string HiringDate { get; set; }
        // Navigational Property 1 
        //[ForeignKey(nameof(instructor))]
        public int instructorId { get; set; }
        public Instructor instructor { get; set; }

        #endregion

        #region Data Annotaion
        //[Key]
        //public int Id { get; set; }

        //[Required]
        //[MaxLength(100)]
        //public string Name { get; set; }

        //[Required]
        //[MaxLength(20)]
        //public string HiringDate { get; set; } 
        #endregion
    }
}
