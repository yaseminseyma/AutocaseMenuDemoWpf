using System.Collections.Generic;

namespace AutocaseMenuDemoWpf;

public class ExtrusionRow
{
    public string SwatchStyle { get; set; } = "Angle";
    // Relative path (under the app's working directory) to the real product photo for this extrusion, pulled
    // from the reference app's own database (StandardLibraryDoubleAngleExtrusions.Image_Path,
    // StandardLibrarySingleAngleExtrusions.Image_Path, StandardLibraryHybridExtrusions.Image_Path). Null for
    // rows with no image on file - those fall back to the drawn SwatchStyle swatch instead.
    public string? ImagePath { get; set; }
    public string Sku { get; set; } = "";
    public string Description { get; set; } = "";
    public string Type { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string Library { get; set; } = "";
    public bool IsChecked { get; set; }
}

public static class ExtrusionLibraryData
{
    public static List<ExtrusionRow> GetAllRows()
    {
        return new List<ExtrusionRow>
        {
            new() { SwatchStyle = "Angle", Sku = "3050", ImagePath = "Assets/Extrusions/3050.jpg", Description = "Double Angle Extrusion", Type = "Double Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "Angle", Sku = "3053", ImagePath = "Assets/Extrusions/3053.jpg", Description = "Double Angle Extrusion", Type = "Double Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6106", ImagePath = "Assets/Extrusions/6106.jpg", Description = "Aluminium Casemaker for 7 mm", Type = "Double Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6129", ImagePath = "Assets/Extrusions/6129.jpg", Description = "Aluminium Casemaker for 7 mm", Type = "Double Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Angle", Sku = "E2390", ImagePath = "Assets/Extrusions/E2390.jpg", Description = "Double Angle Extrusion", Type = "Double Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "Angle", Sku = "E6448", ImagePath = "Assets/Extrusions/E6448.jpg", Description = "Double Angle Extrusion", Type = "Double Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6105", ImagePath = "Assets/Extrusions/6105.jpg", Description = "Aluminium Case Angle 30 x 30 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6108", ImagePath = "Assets/Extrusions/6108.jpg", Description = "Aluminium Case Angle 30 x 20.5 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6109", ImagePath = "Assets/Extrusions/6109.jpg", Description = "Aluminium Case Angle 22 x 22 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6110", ImagePath = "Assets/Extrusions/6110.jpg", Description = "Aluminium Case Angle 33 x 33 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6111", ImagePath = "Assets/Extrusions/6111.jpg", Description = "Aluminium Case Angle 35 x 35 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6115", ImagePath = "Assets/Extrusions/6115.jpg", Description = "Aluminium Case Angle 25 x 25 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6209", ImagePath = "Assets/Extrusions/6209.jpg", Description = "Aluminium Case Angle 20 x 20 mm", Type = "Single Angle Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E0800", ImagePath = "Assets/Extrusions/E0800.jpg", Description = "Tapered 34.5mm HD Single Angle", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E0801", ImagePath = "Assets/Extrusions/E0801.jpg", Description = "Single Angle Extrusion", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E0810", ImagePath = "Assets/Extrusions/E0810.jpg", Description = "Unequal Leg Single Angle", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E0815", ImagePath = "Assets/Extrusions/E0815.jpg", Description = "22mm Single Angle", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2275", ImagePath = "Assets/Extrusions/E2275.jpg", Description = "22mm Single Angle", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2280", ImagePath = "Assets/Extrusions/E2280.jpg", Description = "30mm Single Angle", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2285", ImagePath = "Assets/Extrusions/E2285.jpg", Description = "Unequal Leg Single Angle", Type = "Single Angle Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6103", ImagePath = "Assets/Extrusions/6103.jpg", Description = "Aluminium Hybrid Lid Location for 9.5 mm Material", Type = "Hybrid Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6201", ImagePath = "Assets/Extrusions/6201.jpg", Description = "Aluminium Hybrid Lid Location for 11 mm Material", Type = "Hybrid Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6203", ImagePath = "Assets/Extrusions/6203.jpg", Description = "Aluminium Hybrid Lid Location for 10 mm Material", Type = "Hybrid Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6304", ImagePath = "Assets/Extrusions/6304.jpg", Description = "Aluminium Hybrid Lid Location for 9.5 mm Material", Type = "Hybrid Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E0825", ImagePath = "Assets/Extrusions/E0825.jpg", Description = "Unequal Leg 10.3mm Hybrid", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E082571", ImagePath = "Assets/Extrusions/E082571.jpg", Description = "Equal Leg 9.6mm Hybrid", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2300", ImagePath = "Assets/Extrusions/E2300.jpg", Description = "9.5mm Hybrid with Gasket Groove", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2310", ImagePath = "Assets/Extrusions/E2310.jpg", Description = "11mm Hybrid with Gasket Groove", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2315", ImagePath = "Assets/Extrusions/E2315.jpg", Description = "10mm Hybrid with Gasket Groove", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2317", ImagePath = "Assets/Extrusions/E2317.jpg", Description = "10.5mm Hybrid with Gasket Groove", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "E2375", ImagePath = "Assets/Extrusions/E2375.jpg", Description = "Edge Extrusion", Type = "Hybrid Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "E6304", ImagePath = "Assets/Extrusions/E6304.jpg", Description = "Aluminium Hybrid Lid Location for 9.5 mm Material", Type = "Hybrid Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6123F", ImagePath = "Assets/Extrusions/6123F.jpg", Description = "Aluminium Lid Location female for 9.5 mm Material", Type = "Tongue & Groove Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6123M", ImagePath = "Assets/Extrusions/6123M.jpg", Description = "Aluminium Lid Location male for 9.5 mm Material", Type = "Tongue & Groove Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6144F", ImagePath = "Assets/Extrusions/6144F.jpg", Description = "Aluminium Lid Location female for 9.6 mm Material", Type = "Tongue & Groove Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6144M", ImagePath = "Assets/Extrusions/6144M.jpg", Description = "Aluminium Lid Location male for 9.6 mm Material", Type = "Tongue & Groove Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6206F", ImagePath = "Assets/Extrusions/6206F.jpg", Description = "Aluminium Lid Location female for 10 mm Material", Type = "Tongue & Groove Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "Casemaker", Sku = "6206M", ImagePath = "Assets/Extrusions/6206M.jpg", Description = "Aluminium Lid Location male for 10 mm Material", Type = "Tongue & Groove Extrusion", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "EG-0500/1", ImagePath = "Assets/Extrusions/EG-0500-1.jpg", Description = "Groove Extrusion with Equal Legs", Type = "Tongue & Groove Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { SwatchStyle = "SingleAngle", Sku = "EG-0500/2", ImagePath = "Assets/Extrusions/EG-0500-2.jpg", Description = "Groove Extrusion with Equal Legs", Type = "Tongue & Groove Extrusion", Supplier = "Penn Elcom", Library = "Standard Library" },
        };
    }
}
