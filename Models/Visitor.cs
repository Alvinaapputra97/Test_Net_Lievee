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
    
    public partial class Visitor
    {
        public int VisitorID { get; set; }

        [Required(ErrorMessage = "Please enter FullName")]
        [Display(Name = "FullName")]
        public string FullName { get; set; }

        [DataType(DataType.Text)]
        [Required(ErrorMessage = "Please enter IDNumber")]       
        [StringLength(100, ErrorMessage = "IDNumber \"{0}\" must be 16 Digit", MinimumLength = 16)]
        public string IDNumber { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone Number")]
        [StringLength(100, ErrorMessage = "Phone Number \"{0}\" must be 11,12,13 Digit", MinimumLength = 11)]
        [Required(ErrorMessage = "Phone Number Required!")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "Please enter Company")]
        [Display(Name = "Company")]
        public string Company { get; set; }
        [Required(ErrorMessage = "Please enter ApprovalStatus")]
        [Display(Name = "ApprovalStatus")]
        public string ApprovalStatus { get; set; }
        [Required(ErrorMessage = "Please enter CreateBy")]
        [Display(Name = "CreateBy")]
        public string CreateBy { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public Nullable<System.DateTime> CreatedAt { get; set; }


        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public List<Visitor> ResultList { get; set; }
    }
}
