using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace WebApplication1.ViewModels.Account
{   
    public class LoginVM
    {
        [Required]
        public string EmailOrUserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public String Password { get; set; }

    }
}
