using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("Instructors")-->anotation
    internal class Instructor
    {
        #region By Convention
        //public int Id { get; set; }

        //public string Name { get; set; }

        //public int? Bonus { get; set; }

        //public int Salary { get; set; }

        //public string? Address { get; set; }

        //public int HourRate { get; set; }

        //public int Dept_Id { get; set; }
        #endregion

        #region data Anotation
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name Is Requied ::")]
        [StringLength(50, MinimumLength = 10)]
        public string Name { get; set; }

        [Range(1000,3000)]
        public int? Bonus { get; set; }

        [Column("decimal(10,2)")]
        [DataType(DataType.Currency)]
        public int Salary { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [NotMapped]
        public int HourRate { get; set; }

        [ForeignKey(nameof(Department.Id))]
        public int Dept_Id { get; set; }
        #endregion
    }
}
