
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Windows.Media;
using WpfAppBokf.Controls;

namespace WpfAppBokf.Tests.Controls;

[TestClass]
public class FormViewBaseTests
{
    [TestMethod]
    public void Normalize_RemovesAccents()
    {
        var result = FormViewBase.Normalize("Inställningar");

        Assert.AreEqual("installningar", result);
    }

    [TestMethod]
    public void Normalize_IgnoresSpacesAndSpecialCharacters()
    {
        
        var result = FormViewBase.Normalize("Kund-nummer #123");

        Assert.AreEqual("kundnummer123", result);
    }

    [TestMethod]
    public void Normalize_ConvertsToLowerCase()
    {
        var result = FormViewBase.Normalize("FAKTURA");

        Assert.AreEqual("faktura", result);
    }

    [TestMethod]
    public void Normalize_HandlesEmptyString()
    {
        Assert.AreEqual("", FormViewBase.Normalize(""));
    }

    [TestMethod]
    public void BrushFromAccess_ReturnsTransparentForNull()
    {
        var result = FormViewBase.BrushFromAccess(null);

        Assert.AreEqual(Brushes.Transparent, result);
    }

    [TestMethod]
    public void BrushFromAccess_ReturnsTransparentForInvalidValue()
    {
        var result = FormViewBase.BrushFromAccess("invalid");

        Assert.AreEqual(Brushes.Transparent, result);
    }

    [TestMethod]
    public void BrushFromAccess_ConvertsOleColorCorrectly()
    {
        // Access OLE color format: 0x00BBGGRR
        int expectedOleColor = unchecked(255); // Red in OLE color format
        var result = FormViewBase.BrushFromAccess(expectedOleColor.ToString());

        var brush = result as SolidColorBrush;

        Assert.IsNotNull(brush);

        Assert.AreEqual(expectedOleColor, brush.Color.B,$"Expected OLE color {expectedOleColor}  but got {brush.Color.B}");
    }

    [TestMethod]
    public void BrushFromAccess_ReturnsBlackForAccessBlack()
    {
        var result = FormViewBase.BrushFromAccess("-2147483630");

        Assert.AreEqual(Brushes.Black, result);
    }

    [TestMethod]
    public void BrushFromAccess_ReturnsWhiteForAccessWhite()
    {
        var result = FormViewBase.BrushFromAccess("-2147483643");

        Assert.AreEqual(Brushes.White, result);
    }
}
