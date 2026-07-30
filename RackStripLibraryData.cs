using System.Collections.Generic;

namespace AutocaseMenuDemoWpf;

public class RackStripRow
{
    public string? ImagePath { get; set; }
    public string Sku { get; set; } = "";
    public string Description { get; set; } = "";
    public string RackUnit { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string Library { get; set; } = "";
}

// Single shared source of rack-strip-library rows, opened from ProjectWorkspace's Internals ribbon
// "Rack Strips" button (see SelectRackStrip.xaml). Sourced directly from the reference app's own
// SQLite database (StandardLibraryRackStrips table, "C:\Users\Public\Documents\Autocase\3D Case
// Design 2021\Database\AutoCase Database.db") - 10 rows total, matching that table's row count
// exactly. The database's own Name column is just the generic "Rack Strip" for every row; the
// per-SKU descriptions below come from the reference app's UI itself.
public static class RackStripLibraryData
{
    public static List<RackStripRow> GetAllRows()
    {
        return new List<RackStripRow>
        {
            new() { ImagePath = "Assets/RackStrips/6150.jpg", Sku = "6150", Description = "Single Rack Strip - Aluminum", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/61532BLK.jpg", Sku = "61532BLK", Description = "Heavy Duty 2mm Single Rack Strip in Black", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/61535BLK.jpg", Sku = "61535BLK", Description = "Single Rack Strip in Black", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/61552BLK.jpg", Sku = "61552BLK", Description = "Double Rack Strip in Black", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/61555BLK.jpg", Sku = "61555BLK", Description = "Heavy Duty 2mm Double Rack Strip in Black", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/6161.jpg", Sku = "6161", Description = "Sliding Rack Strip System - Aluminum", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/6162.jpg", Sku = "6162", Description = "Sliding Rack Strip System with Rubber Insert - Aluminum", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/6168.jpg", Sku = "6168", Description = "Double Sliding Rack Strip System with Rubber Insert - Aluminum", RackUnit = "45", Supplier = "Adam Hall", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/R0863.jpg", Sku = "R0863", Description = "Single Rack Strip with Square Holes 1.5mm Thick", RackUnit = "45", Supplier = "Penn Elcom", Library = "Standard Library" },
            new() { ImagePath = "Assets/RackStrips/R0883.jpg", Sku = "R0883", Description = "Double Rack Strip with Square Holes 1.5mm Thick", RackUnit = "45", Supplier = "Penn Elcom", Library = "Standard Library" },
        };
    }
}
