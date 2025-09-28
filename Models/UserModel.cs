using System.ComponentModel.DataAnnotations;

namespace Google2FADemo.Models
{
    public class UserModel
    {
        [Key]
        public int UserID { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool isSetupCode { get; set; }


    }
}
