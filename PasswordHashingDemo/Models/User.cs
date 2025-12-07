using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace PasswordHashingDemo.Models
{
    [Index(nameof(Email),Name ="Index_Email",IsUnique =true)]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="First Name is required.")]
        [StringLength(50,ErrorMessage ="First Name cannot exceed 50 characters.")]
        public string FirstName { set; get; }

        [Required(ErrorMessage ="Last Name is required.")]
        [StringLength(50,ErrorMessage ="Last name cannot exceed 50 characters.")]
        public string LastName { set; get; }

        [Required(ErrorMessage ="Email is required.")]
        [EmailAddress(ErrorMessage ="Email Address is Invalid")]
        [StringLength(100,ErrorMessage ="Email address cannot exceed 100 characters.")]
        public string Email { set; get; }

        [Required]
        public byte[] PasswordHash { set; get; }

        [Required]
        public byte[] PasswordSalt { get; set; }

    }
}
