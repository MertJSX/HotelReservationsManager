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

        [Column("customerEgn")]
        public string CustomerEgn { get; set; }

        [Column("room")]
        public string Room { get; set; }

        [Column("checkinDate")]
        public string CheckinDate { get; set; }

        [Column("releaseDate")]
        public string ReleaseDate { get; set; }

        [Column("price")]
        public string Price { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
