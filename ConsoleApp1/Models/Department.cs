using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("Departments")->Anotation
    internal class Department
    {
        #region By Convention
        //public int Id { get; set; }

        //public string Name { get; set; }

        //public int Ins_ID { get; set; }

        //public DateOnly HiringDate { get; set; }
        #endregion


        #region data Anotation
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name Is Requied ::")]
        [StringLength(50, MinimumLength = 10)]
        public string Name { get; set; }

        [ForeignKey(nameof(Instructor.Id))]
        public int Ins_ID { get; set; }

        [DataType(DataType.Date)]
        public DateOnly HiringDate { get; set; }
        #endregion
    }
}
