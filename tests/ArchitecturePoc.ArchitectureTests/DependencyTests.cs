using System.Reflection;
using System.Xml.Linq;
using NetArchTest.Rules;

namespace ArchitecturePoc.ArchitectureTests;

public sealed class DependencyTests
{
    private const string Prefix = "ArchitecturePoc.";

    [Theory]
    [InlineData("Domain", "")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application Domain")]
    [InlineData("Api", "Application Infrastructure")]
    public void ProjectReferencesStayWithinBoundaries(string layer, string allowed)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "ArchitecturePoc.slnx")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        var name = Prefix + layer;
        var project = XDocument.Load(Path.Combine(root.FullName, "src", name, name + ".csproj"));
        var permitted = allowed.Split(' ').Select(value => Prefix + value);
        foreach (var reference in project.Descendants("ProjectReference"))
        {
            Assert.Contains(Path.GetFileNameWithoutExtension(reference.Attribute("Include")?.Value), permitted);
        }

        if (layer == "Domain")
        {
            Assert.Empty(project.Descendants("PackageReference"));
        }

        var assembly = Assembly.Load(name);
        foreach (var dependency in assembly.GetReferencedAssemblies())
        {
            if (dependency.Name?.StartsWith(Prefix, StringComparison.Ordinal) == true)
            {
                Assert.Contains(dependency.Name, permitted);
            }
        }
    }

    [Fact]
    public void EndpointsDoNotDependOnInfrastructure()
    {
        var result = Types.InAssembly(typeof(Program).Assembly)
            .That().ResideInNamespaceStartingWith(Prefix + "Api.Endpoints")
            .ShouldNot().HaveDependencyOn(Prefix + "Infrastructure").GetResult();

        Assert.True(result.IsSuccessful);
    }
}
