using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Test_Net_Lievee.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class AccountAccess
    {
        public int AccId { get; set; }
        [Required(ErrorMessage = "Please enter FullName")]
        [Display(Name = "FullName")]
        public string FullName { get; set; }

        [Required]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail id is not valid")]
        public string Email { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please fill Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please enter Level")]
        [Display(Name = "Level")]
        public string Level { get; set; }

        [Required(ErrorMessage = "Please enter CreateBy")]
        [Display(Name = "CreateBy")]
        public string CreateBy { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public Nullable<System.DateTime> CreatedAt { get; set; }
    }
}
