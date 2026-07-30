using System.Collections.Generic;

namespace AutocaseMenuDemoWpf;

public class FoamRow
{
    // Relative path (under the app's working directory) to the real product photo for this foam,
    // pulled from the reference app's own database (StandardLibraryFoams.Image_Path). Every row has one
    // (unlike Panel/Extrusion/Hardware, a handful of foam SKUs share the same photo across product
    // lines - e.g. Plastazote/Ester/Polyester PU all reuse the same generic foam-stack image in the
    // reference's own database, not a mistake on this clone's part).
    public string? ImagePath { get; set; }
    public string Sku { get; set; } = "";
    public string Description { get; set; } = "";
    public string Thickness { get; set; } = "";
    public string Unit { get; set; } = "mm";
    public string Supplier { get; set; } = "";
    public string Library { get; set; } = "";
    // Only used by CreateFoamGroup.xaml's per-row Select checkbox column.
    public bool IsChecked { get; set; }
}

// Single shared source of foam-library rows, opened from ProjectWorkspace's Internals ribbon "Foam"
// button (see SelectFoam.xaml). Sourced directly from the reference app's own SQLite database
// (StandardLibraryFoams table, "C:\Users\Public\Documents\Autocase\3D Case Design 2021\Database\
// AutoCase Database.db") - 74 rows total, matching that table's row count exactly:
//   - "LD29-{thickness}" / Autocase / Plastazote LD29 - 19 thicknesses.
//   - "M60{thickness}" / Penn Elcom / generic "Plastazote Foam" - 5 thicknesses.
//   - "M629{code}[/48]" / Penn Elcom / "Etha Plank Foam" - the numeric code doesn't cleanly derive from
//     the thickness (e.g. 6mm is code "07"), so SKU and thickness are given directly per row; "/48"
//     marks a second width variant at the same thickness.
//   - "M630{thickness}" / Penn Elcom / Ester Foam - 5 thicknesses.
//   - "M638{thickness}" / EVA Foam - listed twice per thickness under the same SKU (Penn Elcom's own
//     "EVA Foam" plus Autocase's house-branded "{thickness} EVA"), except 60mm which is Autocase-only.
//   - "PU{thickness}" / Autocase / "{thickness} Polyester PU" - 19 thicknesses.
//   - "No Foam" - a single explicit "none selected" catalog entry, Thickness/Supplier/Name all blank
//     in the source database.
public static class FoamLibraryData
{
    private const string PlastazoteImage = "Assets/Foams/PlastazoteFoam.jpg";
    private const string EthaPlankImage = "Assets/Foams/EthaPlankFoam.jpg";
    private const string EvaImage = "Assets/Foams/EVAFoam.jpg";
    private const string NoFoamImage = "Assets/Foams/NoFoam.jpg";

    public static List<FoamRow> GetAllRows()
    {
        var rows = new List<FoamRow>();

        int[] ld29Thicknesses = { 3, 6, 10, 12, 13, 15, 17, 19, 20, 25, 30, 38, 40, 50, 51, 60, 80, 100, 140 };
        foreach (var thickness in ld29Thicknesses)
        {
            rows.Add(new FoamRow
            {
                ImagePath = PlastazoteImage,
                Sku = $"LD29-{thickness}",
                Description = $"{thickness} Plastazote LD29",
                Thickness = thickness.ToString(),
                Unit = "mm",
                Supplier = "Autocase",
                Library = "Standard Library",
            });
        }

        int[] m60Thicknesses = { 10, 12, 20, 30, 50 };
        foreach (var thickness in m60Thicknesses)
        {
            rows.Add(new FoamRow
            {
                ImagePath = PlastazoteImage,
                Sku = $"M60{thickness}",
                Description = "Plastazote Foam",
                Thickness = thickness.ToString(),
                Unit = "mm",
                Supplier = "Penn Elcom",
                Library = "Standard Library",
            });
        }

        (string sku, int thickness)[] ethaPlank =
        {
            ("M62907", 6), ("M62907/48", 6),
            ("M62913", 13), ("M62913/48", 13),
            ("M62919", 19), ("M62919/48", 19),
            ("M62925", 25), ("M62925/48", 25),
            ("M62938", 38), ("M62938/48", 38),
            ("M62951", 50), ("M62951/48", 50),
            ("M62975", 75), ("M62975/48", 75),
        };
        foreach (var (sku, thickness) in ethaPlank)
        {
            rows.Add(new FoamRow
            {
                ImagePath = EthaPlankImage,
                Sku = sku,
                Description = "Etha Plank Foam",
                Thickness = thickness.ToString(),
                Unit = "mm",
                Supplier = "Penn Elcom",
                Library = "Standard Library",
            });
        }

        int[] esterThicknesses = { 13, 19, 25, 38, 51 };
        foreach (var thickness in esterThicknesses)
        {
            rows.Add(new FoamRow
            {
                ImagePath = PlastazoteImage,
                Sku = $"M630{thickness}",
                Description = "Ester Foam",
                Thickness = thickness.ToString(),
                Unit = "mm",
                Supplier = "Penn Elcom",
                Library = "Standard Library",
            });
        }

        int[] evaThicknesses = { 10, 20, 25, 30, 50 };
        foreach (var thickness in evaThicknesses)
        {
            var sku = $"M638{thickness}";
            rows.Add(new FoamRow { ImagePath = EvaImage, Sku = sku, Description = "EVA Foam", Thickness = thickness.ToString(), Unit = "mm", Supplier = "Penn Elcom", Library = "Standard Library" });
            rows.Add(new FoamRow { ImagePath = EvaImage, Sku = sku, Description = $"{thickness} EVA", Thickness = thickness.ToString(), Unit = "mm", Supplier = "Autocase", Library = "Standard Library" });
        }
        rows.Add(new FoamRow { ImagePath = EvaImage, Sku = "M63860", Description = "60 EVA", Thickness = "60", Unit = "mm", Supplier = "Autocase", Library = "Standard Library" });

        int[] puThicknesses = { 3, 6, 10, 12, 13, 15, 17, 19, 20, 25, 30, 38, 40, 50, 51, 60, 80, 100, 140 };
        foreach (var thickness in puThicknesses)
        {
            rows.Add(new FoamRow
            {
                ImagePath = PlastazoteImage,
                Sku = $"PU{thickness}",
                Description = $"{thickness} Polyester PU",
                Thickness = thickness.ToString(),
                Unit = "mm",
                Supplier = "Autocase",
                Library = "Standard Library",
            });
        }

        rows.Add(new FoamRow { ImagePath = NoFoamImage, Sku = "No Foam", Description = "", Thickness = "0", Unit = "mm", Supplier = "", Library = "Standard Library" });

        return rows;
    }
}
