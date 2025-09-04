using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("students")->by data anotation
    public class Student
    {
        #region By Convention
        //public int Id { get; set; }

        //public string FName { get; set; }

        //public string LName { get; set; }

        //public string? Address { get; set; }

        //public int Age { get; set; }

        //public int Dep_Id { get; set; }
        #endregion

        #region By Annotation
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name Is Requied ::")]
        [StringLength(50, MinimumLength = 10)]
        public string FName { get; set; }

        [Required(ErrorMessage = "Name Is Requied ::")]
        [StringLength(50, MinimumLength = 10)]
        public string LName { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [Required]
        [Range(5,18)]
        public int Age { get; set; }

        [ForeignKey(nameof(Department.Id))]
        public int Dep_Id { get; set; }

        #endregion
    }
}
