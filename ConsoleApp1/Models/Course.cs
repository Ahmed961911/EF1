using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("courses")] -->Anotation
    internal class Course
    {
        #region By Convention
        //public int Id { get; set; }

        //public int Duration { get; set; }

        //public string Name { get; set; }

        //public string? Description { get; set; }

        //public int Top_ID { get; set; }
        #endregion

        #region Data Annotation
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [Required]
        [Range(60,120)]
        public int Duration { get; set; }

        [Required(ErrorMessage = "Name Is Requied ::")]
        [StringLength(50, MinimumLength = 10)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        [ForeignKey(nameof(Topic.Id))]
        public int Top_ID { get; set; }


        #endregion

    }
}
