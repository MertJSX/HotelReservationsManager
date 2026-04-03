using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SystemForManagingHotel.Models
{
    [Table("customers")]
    public class Customer
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Моля въведете собствено име!")]
        [Column("realname")]
        public string Realname { get; set; }

        [Required(ErrorMessage = "Моля въведете имейл!")]
        [Column("email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Моля въведете ЕГН!")]
        [Column("egn")]
        public string Egn { get; set; }

        [Column("isAdult")]
        public bool? IsAdult { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
