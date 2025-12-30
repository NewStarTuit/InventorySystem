using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace InventorySystem.Models
{
    /// <summary>
    /// Jihoz (inventar) modeli
    /// Asosiy yoki qo'shimcha vosita bo'lishi mumkin
    /// </summary>
    [Table("Equipments")]
    public class Equipment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string InventoryNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public EquipmentType Type { get; set; }

        /// <summary>Umumiy miqdor (Qo'shimcha vositalar uchun)</summary>
        public int Quantity { get; set; } = 1;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // One-to-One emas, One-to-Many bo'lishi kerak qo'shimcha vositalar uchun
        public int? CurrentAssignmentId { get; set; }

        [ForeignKey("CurrentAssignmentId")]
        public virtual Assignment CurrentAssignment { get; set; }

        /// <summary>Barcha biriktirmalar (qo'shimcha vositalar uchun bir nechta)</summary>
        public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

        public virtual ICollection<AssignmentHistory> History { get; set; } = new List<AssignmentHistory>();

        /// <summary>Biriktirilgan umumiy miqdor</summary>
        [NotMapped]
        public int AssignedQuantity => Assignments?.Sum(a => a.AssignedQuantity) ?? 0;

        /// <summary>Qolgan (bo'sh) miqdor</summary>
        [NotMapped]
        public int AvailableQuantity => Quantity - AssignedQuantity;

        /// <summary>Hali biriktirish mumkinmi</summary>
        [NotMapped]
        public bool HasAvailableQuantity => Type == EquipmentType.MainAsset
            ? CurrentAssignmentId == null
            : AvailableQuantity > 0;

        [NotMapped]
        public string DisplayInfo => Type == EquipmentType.AdditionalAsset
            ? $"[{InventoryNumber}] {Name} (Mavjud: {AvailableQuantity}/{Quantity})"
            : $"[{InventoryNumber}] {Name}";

        [NotMapped]
        public string TypeName => Type == EquipmentType.MainAsset ? "Asosiy vosita" : "Qo'shimcha vosita";
    }
}