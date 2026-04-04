using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SystemForManagingHotel.Models
{
    [Table("employees")]
    public class Employee
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Моля въведете потребителско име!")]
        [Column("username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Моля въведете собствено име!")]
        [Column("realname")]
        public string Realname { get; set; }

        [Required(ErrorMessage = "Моля въведете имейл!")]
        [Column("email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Моля въведете парола!")]
        [Column("password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Моля въведете ЕГН!")]
        [MaxLength(10, ErrorMessage = "ЕГН трябва да бъде до 10 символа!")]
        [Column("egn")]
        public string Egn { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
