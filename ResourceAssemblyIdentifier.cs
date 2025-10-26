using System.ComponentModel.Composition;
using DevToys.Api;

namespace DevToys.SubnetCalculator;

[Export(typeof(IResourceAssemblyIdentifier))]
[Name(nameof(ResourceAssemblyIdentifier))]
public class ResourceAssemblyIdentifier: IResourceAssemblyIdentifier
{
    public ValueTask<FontDefinition[]> GetFontDefinitionsAsync()
    {
        throw new NotImplementedException();
    }
}