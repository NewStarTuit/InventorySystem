using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem.Models
{
    /// <summary>
    /// Jihoz turi enumeration
    /// Asosiy vosita - har biriga unikal inventar raqami
    /// Qo'shimcha vosita - bir xil turdagilarga bitta inventar raqami
    /// </summary>
    public enum EquipmentType
    {
        /// <summary>Asosiy vosita - kompyuter, printer va h.k.</summary>
        MainAsset = 0,

        /// <summary>Qo'shimcha vosita - stul, stol va h.k.</summary>
        AdditionalAsset = 1
    }
}