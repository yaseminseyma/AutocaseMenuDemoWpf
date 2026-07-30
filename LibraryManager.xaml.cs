using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AutocaseMenuDemoWpf;

public partial class LibraryManager : Window
{
    private static readonly Geometry CollapsedGlyph = Geometry.Parse("M1,4 L7,4 M4,1 L4,7");
    private static readonly Geometry ExpandedGlyph = Geometry.Parse("M1,4 L7,4");

    public LibraryManager()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
    }

    private static void ToggleTreeNode(FrameworkElement childrenPanel, Path expandIcon)
    {
        bool willExpand = childrenPanel.Visibility != Visibility.Visible;
        childrenPanel.Visibility = willExpand ? Visibility.Visible : Visibility.Collapsed;
        expandIcon.Data = willExpand ? ExpandedGlyph : CollapsedGlyph;
    }

    private void LibraryExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LibraryChildren, LibraryExpandIcon);
    }

    private void StandardLibraryExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(StandardLibraryChildren, StandardLibraryExpandIcon);
    }

    private void AdamHallExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(AdamHallChildren, AdamHallExpandIcon);
    }

    private void BracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(BracesChildren, BracesExpandIcon);
    }

    private void FourHoleBracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(FourHoleBracesChildren, FourHoleBracesExpandIcon);
    }

    private void SixHoleBracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(SixHoleBracesChildren, SixHoleBracesExpandIcon);
    }

    private void CastorsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CastorsChildren, CastorsExpandIcon);
    }

    private void Castor100mmExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Castor100mmChildren, Castor100mmExpandIcon);
    }

    private void Castor75mmExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Castor75mmChildren, Castor75mmExpandIcon);
    }

    private void CornerCastorExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CornerCastorChildren, CornerCastorExpandIcon);
    }

    private void EdgeCastorExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(EdgeCastorChildren, EdgeCastorExpandIcon);
    }

    private void CornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CornersChildren, CornersExpandIcon);
    }

    private void BraceBallCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(BraceBallCornersChildren, BraceBallCornersExpandIcon);
    }

    private void LargeBallCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LargeBallCornersChildren, LargeBallCornersExpandIcon);
    }

    private void MediumBallCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(MediumBallCornersChildren, MediumBallCornersExpandIcon);
    }

    private void MediumFlatCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(MediumFlatCornersChildren, MediumFlatCornersExpandIcon);
    }

    private void DishesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(DishesChildren, DishesExpandIcon);
    }

    private void CableDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CableDishChildren, CableDishExpandIcon);
    }

    private void CastorDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CastorDishChildren, CastorDishExpandIcon);
    }

    private void LabelDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LabelDishChildren, LabelDishExpandIcon);
    }

    private void LargeDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LargeDishChildren, LargeDishExpandIcon);
    }

    private void MediumDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(MediumDishChildren, MediumDishExpandIcon);
    }

    private void RecessedDishesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(RecessedDishesChildren, RecessedDishesExpandIcon);
    }

    private void SmallDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(SmallDishChildren, SmallDishExpandIcon);
    }

    private void ExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(ExtrusionsChildren, ExtrusionsExpandIcon);
    }

    private void AngleExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(AngleExtrusionsChildren, AngleExtrusionsExpandIcon);
    }

    private void DoubleAngleExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(DoubleAngleExtrusionsChildren, DoubleAngleExtrusionsExpandIcon);
    }

    private void SingleAngleExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(SingleAngleExtrusionsChildren, SingleAngleExtrusionsExpandIcon);
    }

    private void EdgeExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(EdgeExtrusionsChildren, EdgeExtrusionsExpandIcon);
    }

    private void HybridExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(HybridExtrusionsChildren, HybridExtrusionsExpandIcon);
    }

    private void TongueGrooveExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(TongueGrooveExtrusionsChildren, TongueGrooveExtrusionsExpandIcon);
    }

    private void HandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(HandlesChildren, HandlesExpandIcon);
    }

    private void BriefcaseHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(BriefcaseHandlesChildren, BriefcaseHandlesExpandIcon);
    }

    private void CornerHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CornerHandlesChildren, CornerHandlesExpandIcon);
    }

    private void LargeRecessedHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LargeRecessedHandlesChildren, LargeRecessedHandlesExpandIcon);
    }

    private void MediumRecessedHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(MediumRecessedHandlesChildren, MediumRecessedHandlesExpandIcon);
    }

    private void SlimRecessedHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(SlimRecessedHandlesChildren, SlimRecessedHandlesExpandIcon);
    }

    private void SurfaceHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(SurfaceHandlesChildren, SurfaceHandlesExpandIcon);
    }

    private void HingesLidStaysExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(HingesLidStaysChildren, HingesLidStaysExpandIcon);
    }

    private void HingesWithStaysExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(HingesWithStaysChildren, HingesWithStaysExpandIcon);
    }

    private void LidStaysExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LidStaysChildren, LidStaysExpandIcon);
    }

    private void LatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LatchesChildren, LatchesExpandIcon);
    }

    private void LatchesCableDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LatchesCableDishChildren, LatchesCableDishExpandIcon);
    }

    private void LargeLatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LargeLatchesChildren, LargeLatchesExpandIcon);
    }

    private void MediumLatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(MediumLatchesChildren, MediumLatchesExpandIcon);
    }

    private void PanelsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PanelsChildren, PanelsExpandIcon);
    }

    private void PvcLaminatedPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PvcLaminatedPanelChildren, PvcLaminatedPanelExpandIcon);
    }

    private void SolidLiteExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(SolidLiteChildren, SolidLiteExpandIcon);
    }

    private void RackStripsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(RackStripsChildren, RackStripsExpandIcon);
    }

    private void RackStripExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(RackStripChildren, RackStripExpandIcon);
    }

    private void AutocaseExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(AutocaseChildren, AutocaseExpandIcon);
    }

    private void AutocaseCastorsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(AutocaseCastorsChildren, AutocaseCastorsExpandIcon);
    }

    private void AutocaseCastor100mmExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(AutocaseCastor100mmChildren, AutocaseCastor100mmExpandIcon);
    }

    private void CastorPlatesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CastorPlatesChildren, CastorPlatesExpandIcon);
    }

    private void CastorBoardExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(CastorBoardChildren, CastorBoardExpandIcon);
    }

    private void FixingsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(FixingsChildren, FixingsExpandIcon);
    }

    private void FoamsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(FoamsChildren, FoamsExpandIcon);
    }

    private void PolyesterPU3Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU3Children, PolyesterPU3ExpandIcon);
    }

    private void PolyesterPU6Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU6Children, PolyesterPU6ExpandIcon);
    }

    private void PolyesterPU10Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU10Children, PolyesterPU10ExpandIcon);
    }

    private void PolyesterPU12Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU12Children, PolyesterPU12ExpandIcon);
    }

    private void PolyesterPU13Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU13Children, PolyesterPU13ExpandIcon);
    }

    private void PolyesterPU15Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU15Children, PolyesterPU15ExpandIcon);
    }

    private void PolyesterPU17Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU17Children, PolyesterPU17ExpandIcon);
    }

    private void PolyesterPU19Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU19Children, PolyesterPU19ExpandIcon);
    }

    private void PolyesterPU20Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU20Children, PolyesterPU20ExpandIcon);
    }

    private void PolyesterPU25Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU25Children, PolyesterPU25ExpandIcon);
    }

    private void PolyesterPU30Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU30Children, PolyesterPU30ExpandIcon);
    }

    private void PolyesterPU38Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU38Children, PolyesterPU38ExpandIcon);
    }

    private void PolyesterPU40Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU40Children, PolyesterPU40ExpandIcon);
    }

    private void PolyesterPU50Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU50Children, PolyesterPU50ExpandIcon);
    }

    private void PolyesterPU51Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU51Children, PolyesterPU51ExpandIcon);
    }

    private void PolyesterPU60Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU60Children, PolyesterPU60ExpandIcon);
    }

    private void PolyesterPU80Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU80Children, PolyesterPU80ExpandIcon);
    }

    private void PolyesterPU100Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU100Children, PolyesterPU100ExpandIcon);
    }

    private void PolyesterPU140Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PolyesterPU140Children, PolyesterPU140ExpandIcon);
    }

    private void PlastazoteLD29_3Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_3Children, PlastazoteLD29_3ExpandIcon);
    }

    private void PlastazoteLD29_6Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_6Children, PlastazoteLD29_6ExpandIcon);
    }

    private void PlastazoteLD29_10Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_10Children, PlastazoteLD29_10ExpandIcon);
    }

    private void PlastazoteLD29_12Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_12Children, PlastazoteLD29_12ExpandIcon);
    }

    private void PlastazoteLD29_13Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_13Children, PlastazoteLD29_13ExpandIcon);
    }

    private void PlastazoteLD29_15Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_15Children, PlastazoteLD29_15ExpandIcon);
    }

    private void PlastazoteLD29_17Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_17Children, PlastazoteLD29_17ExpandIcon);
    }

    private void PlastazoteLD29_19Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_19Children, PlastazoteLD29_19ExpandIcon);
    }

    private void PlastazoteLD29_20Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_20Children, PlastazoteLD29_20ExpandIcon);
    }

    private void PlastazoteLD29_25Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_25Children, PlastazoteLD29_25ExpandIcon);
    }

    private void PlastazoteLD29_30Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_30Children, PlastazoteLD29_30ExpandIcon);
    }

    private void PlastazoteLD29_38Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_38Children, PlastazoteLD29_38ExpandIcon);
    }

    private void PlastazoteLD29_40Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_40Children, PlastazoteLD29_40ExpandIcon);
    }

    private void PlastazoteLD29_50Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_50Children, PlastazoteLD29_50ExpandIcon);
    }

    private void PlastazoteLD29_51Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_51Children, PlastazoteLD29_51ExpandIcon);
    }

    private void PlastazoteLD29_60Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_60Children, PlastazoteLD29_60ExpandIcon);
    }

    private void PlastazoteLD29_80Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_80Children, PlastazoteLD29_80ExpandIcon);
    }

    private void PlastazoteLD29_100Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_100Children, PlastazoteLD29_100ExpandIcon);
    }

    private void PlastazoteLD29_140Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PlastazoteLD29_140Children, PlastazoteLD29_140ExpandIcon);
    }

    private void Eva10Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Eva10Children, Eva10ExpandIcon);
    }

    private void Eva20Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Eva20Children, Eva20ExpandIcon);
    }

    private void Eva25Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Eva25Children, Eva25ExpandIcon);
    }

    private void Eva30Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Eva30Children, Eva30ExpandIcon);
    }

    private void Eva50Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Eva50Children, Eva50ExpandIcon);
    }

    private void Eva60Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(Eva60Children, Eva60ExpandIcon);
    }

    private void AutocasePanelsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(AutocasePanelsChildren, AutocasePanelsExpandIcon);
    }

    private void WoodPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(WoodPanelChildren, WoodPanelExpandIcon);
    }

    private void PennElcomExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PennElcomChildren, PennElcomExpandIcon);
    }

    private void PEBadgesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEBadgesChildren, PEBadgesExpandIcon);
    }

    private void PEBracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEBracesChildren, PEBracesExpandIcon);
    }

    private void PE2HoleBracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PE2HoleBracesChildren, PE2HoleBracesExpandIcon);
    }

    private void PE4HoleBracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PE4HoleBracesChildren, PE4HoleBracesExpandIcon);
    }

    private void PE6HoleBracesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PE6HoleBracesChildren, PE6HoleBracesExpandIcon);
    }

    private void PECastorsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PECastorsChildren, PECastorsExpandIcon);
    }

    private void PE100mmCastorExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PE100mmCastorChildren, PE100mmCastorExpandIcon);
    }

    private void PE75mmCastorExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PE75mmCastorChildren, PE75mmCastorExpandIcon);
    }

    private void PECastorPlatesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PECastorPlatesChildren, PECastorPlatesExpandIcon);
    }

    private void PECornerCastorsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PECornerCastorsChildren, PECornerCastorsExpandIcon);
    }

    private void PEEdgeCastorsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEEdgeCastorsChildren, PEEdgeCastorsExpandIcon);
    }

    private void PECornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PECornersChildren, PECornersExpandIcon);
    }

    private void PEBraceBallCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEBraceBallCornersChildren, PEBraceBallCornersExpandIcon);
    }

    private void PELargeBallCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELargeBallCornersChildren, PELargeBallCornersExpandIcon);
    }

    private void PELargeFlatCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELargeFlatCornersChildren, PELargeFlatCornersExpandIcon);
    }

    private void PEMediumBallCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumBallCornersChildren, PEMediumBallCornersExpandIcon);
    }

    private void PEMediumFlatCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumFlatCornersChildren, PEMediumFlatCornersExpandIcon);
    }

    private void PESpeakerCornersExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESpeakerCornersChildren, PESpeakerCornersExpandIcon);
    }

    private void PEDishesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEDishesChildren, PEDishesExpandIcon);
    }

    private void PECastorDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PECastorDishChildren, PECastorDishExpandIcon);
    }

    private void PELabelDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELabelDishChildren, PELabelDishExpandIcon);
    }

    private void PELargeDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELargeDishChildren, PELargeDishExpandIcon);
    }

    private void PEMediumDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumDishChildren, PEMediumDishExpandIcon);
    }

    private void PESmallDishExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESmallDishChildren, PESmallDishExpandIcon);
    }

    private void PEDrawerSlidesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEDrawerSlidesChildren, PEDrawerSlidesExpandIcon);
    }

    private void PEDrawerSlidesInnerExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEDrawerSlidesInnerChildren, PEDrawerSlidesInnerExpandIcon);
    }

    private void PEExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEExtrusionsChildren, PEExtrusionsExpandIcon);
    }

    private void PEAngleExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEAngleExtrusionsChildren, PEAngleExtrusionsExpandIcon);
    }

    private void PEDoubleAngleExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEDoubleAngleExtrusionsChildren, PEDoubleAngleExtrusionsExpandIcon);
    }

    private void PESingleAngleExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESingleAngleExtrusionsChildren, PESingleAngleExtrusionsExpandIcon);
    }

    private void PEEdgeExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEEdgeExtrusionsChildren, PEEdgeExtrusionsExpandIcon);
    }

    private void PEHybridExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEHybridExtrusionsChildren, PEHybridExtrusionsExpandIcon);
    }

    private void PETongueGrooveExtrusionsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PETongueGrooveExtrusionsChildren, PETongueGrooveExtrusionsExpandIcon);
    }

    private void PEFeetExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEFeetChildren, PEFeetExpandIcon);
    }

    private void PELargeRubberFeetExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELargeRubberFeetChildren, PELargeRubberFeetExpandIcon);
    }

    private void PEMediumRubberFeetExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumRubberFeetChildren, PEMediumRubberFeetExpandIcon);
    }

    private void PESmallRubberFeetExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESmallRubberFeetChildren, PESmallRubberFeetExpandIcon);
    }

    private void PESpeakerRubberFeetExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESpeakerRubberFeetChildren, PESpeakerRubberFeetExpandIcon);
    }

    private void PEFoamsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEFoamsChildren, PEFoamsExpandIcon);
    }

    private void PEEsterFoamExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEEsterFoamChildren, PEEsterFoamExpandIcon);
    }

    private void PEEthaPlankFoamExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEEthaPlankFoamChildren, PEEthaPlankFoamExpandIcon);
    }

    private void PEEvaFoamExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEEvaFoamChildren, PEEvaFoamExpandIcon);
    }

    private void PEPlastazoteFoamExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEPlastazoteFoamChildren, PEPlastazoteFoamExpandIcon);
    }

    private void PEHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEHandlesChildren, PEHandlesExpandIcon);
    }

    private void PEBriefcaseHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEBriefcaseHandlesChildren, PEBriefcaseHandlesExpandIcon);
    }

    private void PECornerHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PECornerHandlesChildren, PECornerHandlesExpandIcon);
    }

    private void PELargeRecessedHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELargeRecessedHandlesChildren, PELargeRecessedHandlesExpandIcon);
    }

    private void PEMediumRecessedHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumRecessedHandlesChildren, PEMediumRecessedHandlesExpandIcon);
    }

    private void PEPullOutHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEPullOutHandlesChildren, PEPullOutHandlesExpandIcon);
    }

    private void PESlimRecessedHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESlimRecessedHandlesChildren, PESlimRecessedHandlesExpandIcon);
    }

    private void PEStrapHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEStrapHandlesChildren, PEStrapHandlesExpandIcon);
    }

    private void PESurfaceHandlesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESurfaceHandlesChildren, PESurfaceHandlesExpandIcon);
    }

    private void PEHingesLidStaysExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEHingesLidStaysChildren, PEHingesLidStaysExpandIcon);
    }

    private void PEHingesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEHingesChildren, PEHingesExpandIcon);
    }

    private void PEHingesWithStaysExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEHingesWithStaysChildren, PEHingesWithStaysExpandIcon);
    }

    private void PELidStaysExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELidStaysChildren, PELidStaysExpandIcon);
    }

    private void PELiftOffHingesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELiftOffHingesChildren, PELiftOffHingesExpandIcon);
    }

    private void PEPianoHingesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEPianoHingesChildren, PEPianoHingesExpandIcon);
    }

    private void PELatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELatchesChildren, PELatchesExpandIcon);
    }

    private void PELargeLatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PELargeLatchesChildren, PELargeLatchesExpandIcon);
    }

    private void PEMediumLatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumLatchesChildren, PEMediumLatchesExpandIcon);
    }

    private void PEMediumRecessedHandles2Expand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEMediumRecessedHandles2Children, PEMediumRecessedHandles2ExpandIcon);
    }

    private void PEOverlatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEOverlatchesChildren, PEOverlatchesExpandIcon);
    }

    private void PESmallLatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESmallLatchesChildren, PESmallLatchesExpandIcon);
    }

    private void PESurfaceLatchesExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PESurfaceLatchesChildren, PESurfaceLatchesExpandIcon);
    }

    private void PEPanelsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEPanelsChildren, PEPanelsExpandIcon);
    }

    private void PEWoodPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEWoodPanelChildren, PEWoodPanelExpandIcon);
    }

    private void PEAbsLaminatedPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEAbsLaminatedPanelChildren, PEAbsLaminatedPanelExpandIcon);
    }

    private void PEPvcLaminatedPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEPvcLaminatedPanelChildren, PEPvcLaminatedPanelExpandIcon);
    }

    private void PERigidPvcLaminatedPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PERigidPvcLaminatedPanelChildren, PERigidPvcLaminatedPanelExpandIcon);
    }

    private void PEFilmFacedPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEFilmFacedPanelChildren, PEFilmFacedPanelExpandIcon);
    }

    private void PEPennLightweightPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEPennLightweightPanelChildren, PEPennLightweightPanelExpandIcon);
    }

    private void PEHeavyDutyFlightPanelExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEHeavyDutyFlightPanelChildren, PEHeavyDutyFlightPanelExpandIcon);
    }

    private void PEUltraFliteExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEUltraFliteChildren, PEUltraFliteExpandIcon);
    }

    private void PEStuccoAluminiumBirchPlywoodExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PEStuccoAluminiumBirchPlywoodChildren, PEStuccoAluminiumBirchPlywoodExpandIcon);
    }

    private void PERackStripsExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(PERackStripsChildren, PERackStripsExpandIcon);
    }

    private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        try
        {
            DragMove();
        }
        catch (InvalidOperationException)
        {
            // DragMove() requires the left mouse button to still be pressed when it is called.
            // In edge cases (e.g. rapid/double clicks) the button may already be released by
            // the time this handler runs, which throws. Ignore and let the click be a no-op.
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void CreateLibrary_Click(object sender, RoutedEventArgs e)
    {
        new CreateLibraryDialog { Owner = this }.ShowDialog();
    }

    private void DeleteLibrary_Click(object sender, RoutedEventArgs e)
    {
        new DeleteLibraryDialog { Owner = this }.ShowDialog();
    }

    private void EditHardware_Click(object sender, RoutedEventArgs e)
    {
        new EditHardware { Owner = this }.ShowDialog();
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Copy clicked");
    }
}
