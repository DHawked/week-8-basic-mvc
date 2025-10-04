using System.ComponentModel.DataAnnotations;

namespace BasicMVC.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı alanı zorunludur")]
        [Display(Name = "Ürün Adı")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fiyat alanı zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
        [Display(Name = "Fiyat")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Miktar alanı zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır")]
        [Display(Name = "Miktar")]
        public int Quantity { get; set; }
    }
}
