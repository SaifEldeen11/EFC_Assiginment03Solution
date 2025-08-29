using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_Assiginment03.Models
{
    internal class Topic
    {
        #region By converstion
        public int Id { get; set; }
        public string Name { get; set; }

        #endregion


        #region Data Annotaion
        //[Key]
        //[Column("TopicId")]
        //[Required]
        //public int Top_Id { get; set; }
        //[Required]
        //[Column("TopicName")]
        //[MaxLength(50)]
        //public string Name { get; set; } 
        #endregion
    }
}
