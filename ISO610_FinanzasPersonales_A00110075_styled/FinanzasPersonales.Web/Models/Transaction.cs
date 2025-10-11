using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasPersonales.Web.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Date { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "9999999999")]
        [Column(TypeName = "money")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Categoría")]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        [StringLength(200)]
        [Display(Name = "Notas")]
        public string Notes { get; set; }
    }
}
