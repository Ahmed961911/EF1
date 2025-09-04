using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("InstructorCourses")->Anotation
    internal class Course_Inst
    {
        #region By Convention

        //public int Inst_Id { get; set; }

        //public int Course_Id { get; set; }

        //public string? Evaluation { get; set; }
        #endregion

        #region Data Anotation
        [ForeignKey(nameof(Instructor.Id))]
        public int Inst_Id { get; set; }

        [ForeignKey(nameof(Course.Id))]     
        public int Course_Id { get; set; }

        [MaxLength(100)]    
        public string? Evaluation { get; set; }

        #endregion
    }
}
