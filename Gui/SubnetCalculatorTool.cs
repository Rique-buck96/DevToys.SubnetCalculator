using System.ComponentModel.Composition;
using DevToys.Api;
using static DevToys.Api.GUI;

namespace DevToys.SubnetCalculator.Gui;

[Export(typeof(IGuiTool))]
[Name("SubnetCalculatorTool")]                                                         // A unique, internal name of the tool.
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",                                       // This font is available by default in DevToys
    IconGlyph = '\uE670',                                                     // An icon that represents a pizza
    GroupName = PredefinedCommonToolGroupNames.Converters,                    // The group in which the tool will appear in the side bar.
    ResourceManagerAssemblyIdentifier = nameof(ResourceAssemblyIdentifier), // The Resource Assembly Identifier to use
    ResourceManagerBaseName = "DevToys.SubnetCalculatorTool.SubnetCalculatorResource",                      // The full name (including namespace) of the resource file containing our localized texts
    ShortDisplayTitleResourceName = nameof(SubnetCalculatorResource.ShortDisplayTitle),    // The name of the resource to use for the short display title
    LongDisplayTitleResourceName = nameof(SubnetCalculatorResource.LongDisplayTitle),
    DescriptionResourceName = nameof(SubnetCalculatorResource.Description),
    AccessibleNameResourceName = nameof(SubnetCalculatorResource.AccessibleName))]
internal sealed class SubnetCalculatorTool : IGuiTool
{
    public UIToolView View => new(Label().Style(UILabelStyle.BodyStrong).Text(SubnetCalculatorResource.SubnetCalculatorLabel));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        throw new NotImplementedException();
    }
}