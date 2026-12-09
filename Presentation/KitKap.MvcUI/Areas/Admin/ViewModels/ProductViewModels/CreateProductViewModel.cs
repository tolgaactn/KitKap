using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class CreateProductViewModel
{
    [Required(ErrorMessage = "Ürün adı gereklidir")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Açıklama gereklidir")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Fiyat gereklidir")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Stok miktarı gereklidir")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok 0 veya daha büyük olmalıdır")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Kategori seçimi gereklidir")]
    public int CategoryId { get; set; }

    // Görsel yükleme için
    public List<IFormFile>? ProductImageFiles { get; set; }
    public int MainImageIndex { get; set; } = 0;

    // Dropdown için
    public List<SelectListItem>? Categories { get; set; }

}