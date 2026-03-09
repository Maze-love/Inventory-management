using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Ims.Models
{
    public class User
    {
        public int UserId{get;set;}
        [Required]
        public string FirstName{get;set;} // added
        [Required]
        public string LastName{get;set;}// added
        [Required]
        public string Email{get;set;}// added
        public string phone{get;set;}// added
        [Required]
        public string Role{get;set;}// added
        [Required]
        [StringLength(50, MinimumLength =5,ErrorMessage ="User name must be between 5 and 50 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*\d).+$",ErrorMessage = "User name must contain at least one lowercase letter and a number!")]
        public string UserName{get;set;}
        [Required]
        [StringLength(100,MinimumLength =8,ErrorMessage = "Password must be between 8 and 100 characters")]
        [RegularExpression(@"^(?=.*[a-z]).+$",ErrorMessage = "Password must contain at least one lowercase letter")]
        [DataType(DataType.Password)]
        public string Password{get;set;} // added
        public virtual ICollection<Order>? Orders{get;set;}
    }
    
}