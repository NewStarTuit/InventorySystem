using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySystem.Models
{
    /// <summary>
    /// Biriktirish tarixi modeli - ENG MUHIM!
    /// Barcha o'zgarishlar shu yerda saqlanadi va HECH QACHON o'chirilmaydi
    /// </summary>
    [Table("AssignmentHistory")]
    public class AssignmentHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        public int? ToEmployeeId { get; set; }

        public int? FromEmployeeId { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.Now;

        public int Quantity { get; set; } = 1;

        [MaxLength(500)]
        public string Note { get; set; }

        [MaxLength(50)]
        public string ActionType { get; set; }

        [ForeignKey("EquipmentId")]
        public virtual Equipment Equipment { get; set; }

        [ForeignKey("ToEmployeeId")]
        public virtual Employee ToEmployee { get; set; }

        [ForeignKey("FromEmployeeId")]
        public virtual Employee FromEmployee { get; set; }

        [NotMapped]
        public string DisplayInfo
        {
            get
            {
                var from = FromEmployee?.FullName ?? "Ombor";
                var to = ToEmployee?.FullName ?? "Ombor";
                return $"{ActionDate:dd.MM.yyyy HH:mm} | {ActionType}: {from} → {to}";
            }
        }
    }
}