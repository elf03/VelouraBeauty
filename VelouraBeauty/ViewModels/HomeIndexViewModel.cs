using VelouraBeauty.Models;

namespace VelouraBeauty.ViewModels;

public class HomeIndexViewModel
{
    public List<MakeupProduct> Products { get; set; } = new();
    public List<MakeupTutorial> Tutorials { get; set; } = new();
}