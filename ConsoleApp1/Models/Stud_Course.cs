using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("studentCourses)->Anotation
    internal class Stud_Course
    {
        #region By Convention
        //public int Stud_ID { get; set; }

        //public int Course_Id { get; set; }

        //public int? Grade { get; set; }
        #endregion

        #region Data Anotation
        [ForeignKey(nameof(Student.Id))]
        public int Stud_ID { get; set; }

        [ForeignKey(nameof(Course.Id))]
        public int Course_Id { get; set; }

        [Range(0,100)]
        public int? Grade { get; set; }

        #endregion
    }
}
