using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SystemForManagingHotel.Models
{
    [Table("rooms")]
    public class Room
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на стаята е задължително!")]
        [Column("name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Капацитетът е задължителен!")]
        [Column("capacity")]
        public double? Capacity { get; set; }

        [Required(ErrorMessage = "Цената е задължителна!")]
        [Column("price")]
        public double? Price { get; set; }

        [Column("free")]
        public bool? Free { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
