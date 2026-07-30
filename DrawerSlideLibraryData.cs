using System.Collections.Generic;

namespace AutocaseMenuDemoWpf;

public class DrawerSlideRow
{
    public string? ImagePath { get; set; }
    public string Sku { get; set; } = "";
    public string Description { get; set; } = "";
    public string Type { get; set; } = "";
    public string Length { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string Library { get; set; } = "";
}

// Single shared source of drawer-slide-library rows, opened from AddDrawer's "Runner" Select button
// (see DrawerSlides.xaml). Sourced directly from the reference app's own SQLite database
// (StandardLibraryDrawerSlides table, "C:\Users\Public\Documents\Autocase\3D Case Design 2021\Database\
// AutoCase Database.db") - all four rows share the same real product photo (Assets/DrawerSlides/*.jpg,
// copied from that database's own Image_Path column), matching the reference exactly.
public static class DrawerSlideLibraryData
{
    public static List<DrawerSlideRow> GetAllRows()
    {
        return new List<DrawerSlideRow>
        {
            new() { ImagePath = "Assets/DrawerSlides/R2410Z.jpg", Sku = "R2410Z", Description = "Drawer Slide", Type = "Drawer Slide", Length = "310 mm", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { ImagePath = "Assets/DrawerSlides/R2412Z.jpg", Sku = "R2412Z", Description = "Drawer Slide", Type = "Drawer Slide", Length = "310 mm", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { ImagePath = "Assets/DrawerSlides/R2414Z.jpg", Sku = "R2414Z", Description = "Drawer Slide", Type = "Drawer Slide", Length = "371.411 mm", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { ImagePath = "Assets/DrawerSlides/R2416Z.jpg", Sku = "R2416Z", Description = "Drawer Slide", Type = "Drawer Slide", Length = "421.411 mm", Supplier = "Penn Elcom", Library = "Standard Library" },
        };
    }
}
