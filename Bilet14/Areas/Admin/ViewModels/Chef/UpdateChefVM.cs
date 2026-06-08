using System.ComponentModel.DataAnnotations;

namespace Bilet14.Areas.Admin.ViewModels.Chef
{
    public class UpdateChefVM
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



        public IFormFile? Photo { get; set; }


        public string? Image {  get; set; }
    }
}
