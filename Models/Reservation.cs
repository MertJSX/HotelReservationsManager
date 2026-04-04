using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SystemForManagingHotel.Models
{
    [Table("reservations")]
    public class Reservation
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "ЕГН на клиента е задължително!")]
        [Column("customerEgn")]
        public string CustomerEgn { get; set; }

        [Required(ErrorMessage = "Стаята е задължителна!")]
        [Column("room")]
        public string Room { get; set; }

        [Required(ErrorMessage = "Датата на настаняване е задължителна!")]
        [Column("checkinDate")]
        public string CheckinDate { get; set; }

        [Required(ErrorMessage = "Датата на напускане е задължителна!")]
        [Column("releaseDate")]
        public string ReleaseDate { get; set; }

        [Required(ErrorMessage = "Цената е задължителна!")]
        [Column("price")]
        public string Price { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
