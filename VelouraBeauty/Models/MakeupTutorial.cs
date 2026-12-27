using System.ComponentModel.DataAnnotations;

namespace VelouraBeauty.Models;

public class MakeupTutorial
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Rehber başlığı zorunludur.")]
    [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir.")]
    [RegularExpression(
        @"^[a-zA-Z0-9ğüşöçıİĞÜŞÖÇ\s\-.,!?]+$",
        ErrorMessage = "Başlık yalnızca harf, rakam, boşluk ve temel noktalama işaretleri içerebilir.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uygulama adımları zorunludur.")]
    public string Steps { get; set; } = string.Empty;

    // Resmin wwwroot/images içindeki web yolunu tutar
    public string? ImagePath { get; set; }
}