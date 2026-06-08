using System.ComponentModel.DataAnnotations;

namespace Bilet14.Areas.Admin.ViewModels.Chef
{
    public class CreateChefVM
    {
        [Required(ErrorMessage = "Fullname is required!")]
        [StringLength(35, MinimumLength = 3, ErrorMessage = "It must be between 3 and 35!")]
        public string Fullname { get; set; }


        [Required(ErrorMessage = "Designation is required!")]
        [StringLength(35, MinimumLength = 3, ErrorMessage = "It must be between 3 and 35!")]
        public string Designation { get; set; }


        [Required(ErrorMessage = "Description is required!")]
        [StringLength(35, MinimumLength = 3, ErrorMessage = "It must be between 3 and 35!")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Image is required!")]
        public IFormFile Photo { get; set; }
    }
}
