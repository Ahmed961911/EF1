using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    //[Table("Topics")->Anotation
    internal class Topic
    {
        #region By Convention
        //public int Id { get; set; }

        //public string Name { get; set; }
        #endregion

        #region Data Anotation
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name Is Requied ::")]
        [StringLength(50, MinimumLength = 10)]
        public string Name { get; set; }
        #endregion
    }
}
