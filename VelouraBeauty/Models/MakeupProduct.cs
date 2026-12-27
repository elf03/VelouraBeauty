using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VelouraBeauty.Models;

public class MakeupProduct
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(50)]
    [RegularExpression(
        @"^[a-zA-Z0-9ğüşöçıİĞÜŞÖÇ\s-]+$",
        ErrorMessage = "Marka yalnızca harf, rakam, boşluk ve tire içerebilir.")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ürün türü zorunludur.")]
    [StringLength(50)]
    [RegularExpression(
        @"^[a-zA-Z0-9ğüşöçıİĞÜŞÖÇ\s-]+$",
        ErrorMessage = "Ürün türü yalnızca harf, rakam, boşluk ve tire içerebilir.")]
    public string ProductType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "Fiyat 0 ile 10000 arasında olmalıdır.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public String Renk { get; set; }

    [Required(ErrorMessage = "Renk zorunludur.")]
    [StringLength(50)]
    [RegularExpression(
        @"^[a-zA-Z0-9ğüşöçıİĞÜŞÖÇ\s-]+$",
        ErrorMessage = "Renk yalnızca harf, boşluk ve tire içerebilir.")]

    
    public string? ImagePath { get; set; }
}