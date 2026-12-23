using System.Xml.Linq;
using Xunit;

namespace Reflag.Tests;

public sealed class CorePackageDependencyTests
{
    [Theory]
    [InlineData("AWSSDK.S3")]
    [InlineData("Azure.Storage.Blobs")]
    [InlineData("Google.Cloud.Storage.V1")]
    [InlineData("StackExchange.Redis")]
    public void Core_package_does_not_depend_on_storage_sdks(string packageId)
    {
        // The package's dependencies come from the project file, not from what the assembly happens to use.
        var project = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Reflag.csproj"));
        var packageReferences = project.Descendants("PackageReference")
            .Select(reference => (string?)reference.Attribute("Include"))
            .ToArray();

        Assert.NotEmpty(packageReferences);
        Assert.DoesNotContain(packageId, packageReferences);
    }
}
