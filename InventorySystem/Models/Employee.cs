using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySystem.Models
{
    /// <summary>
    /// Hodim (xodim) ma'lumotlari modeli
    /// Har bir hodimga jihozlar biriktiriladi
    /// </summary>
    [Table("Employees")]
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Position { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Hodimga biriktirilgan jihozlar
        public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

        [NotMapped]
        public string DisplayName => $"{FullName} - {Position}";
    }
}