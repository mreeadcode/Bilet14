using System.ComponentModel.DataAnnotations;
using Bilet14.Models.Base;

namespace Bilet14.Models
{
    public class Chef : BaseEntity
    {
        [Required(ErrorMessage ="Fullname is required!")]
        [StringLength(35, MinimumLength = 3, ErrorMessage = "It must be between 3 and 35!")]
        public string Fullname { get; set; }


        [Required(ErrorMessage = "Designation is required!")]
        [StringLength(35, MinimumLength = 3, ErrorMessage = "It must be between 3 and 35!")]
        public string Designation { get; set; }


        [Required(ErrorMessage = "Description is required!")]
        [StringLength(35, MinimumLength = 3, ErrorMessage = "It must be between 3 and 35!")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Image is required!")]
        public string Image { get; set; }
    }
}
