using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinanzasPersonales.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(60)]
        [Display(Name = "Nombre de categoría")]
        public string Name { get; set; }

        [Display(Name = "¿Es de ingreso?")]
        public bool IsIncome { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; }
    }
}
