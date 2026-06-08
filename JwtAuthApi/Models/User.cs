using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JwtAuthApi.Models
{
    [Table("UserDetails")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? Password { get; set; }
    }

    public class UserLogin
    {
        public string? UserEmail { get; set; }
        public string? Password { get; set; }
    }

    [Table("GeneralUserDetails")]
    public class GeneralUserDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GeneralUserId { get; set; }
        public string? GeneralUserName { get; set; }
        public string? GeneralUserEmail { get; set; }
        public int GeneralUserGender { get; set; }
        public string? GeneralUserPhoneNo { get; set; }
        public string? GeneralUserAddress { get; set; }
        public int GeneralUserCountry { get; set; }
        public string? GeneralUserSkill { get; set; }
    }
}