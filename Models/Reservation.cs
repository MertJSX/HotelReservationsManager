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

        [Required(ErrorMessage = "Моля въведете ЕГН на клиента!")]
        [MaxLength(10, ErrorMessage = "ЕГН трябва да бъде до 10 символа!")]
        [Column("customerEgn")]
        public string CustomerEgn { get; set; }

        [Required(ErrorMessage = "Моля въведете стая!")]
        [Column("room")]
        public string Room { get; set; }

        [Required(ErrorMessage = "Моля въведете дата на настаняване!")]
        [Column("checkinDate")]
        public string CheckinDate { get; set; }

        [Required(ErrorMessage = "Моля въведете дата на напускане!")]
        [Column("releaseDate")]
        public string ReleaseDate { get; set; }

        [Required(ErrorMessage = "Моля въведете цена!")]
        [Column("price")]
        public string Price { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
