using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySystem.Models
{
    /// <summary>
    /// Joriy biriktirish modeli
    /// Jihoz va hodim o'rtasidagi bog'lanish
    /// </summary>
    [Table("Assignments")]
    public class Assignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.Now;

        /// <summary>Biriktirilgan miqdor</summary>
        public int AssignedQuantity { get; set; } = 1;

        [MaxLength(500)]
        public string Note { get; set; }

        [ForeignKey("EquipmentId")]
        public virtual Equipment Equipment { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
    }
}