using System.Reflection;
using NetArchTest.Rules;
using SelfMarket.Domain;

namespace SelfMarket.Architecture.Tests;

using DomainAssembly = AssemblyReference;
using ApplicationAssembly = Application.AssemblyReference;
using PersistenceAssembly = Persistence.AssemblyReference;
using PresentationAssembly = Presentation.AssemblyReference;

public class LayerDependencyTests {
    public static IEnumerable<object[]> GetLayerDependencies() {
        string application = ApplicationAssembly.Assembly.GetName().Name!;
        string persistence = PersistenceAssembly.Assembly.GetName().Name!;
        string presentation = PresentationAssembly.Assembly.GetName().Name!;

        yield return new object[] {
            DomainAssembly.Assembly,
            new[] { application, persistence, presentation }
        };

        yield return new object[] {
            ApplicationAssembly.Assembly,
            new[] { persistence, presentation }
        };

        yield return new object[] {
            PersistenceAssembly.Assembly,
            new[] { presentation }
        };
    }

    [Theory]
    [MemberData(nameof(GetLayerDependencies))]
    public void Layers_Should_Not_Have_Forbidden_Dependencies(Assembly assembly, string[] forbiddenDependencies) {
        TestResult? result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbiddenDependencies)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Architecture violation in '{assembly.GetName().Name}'. " +
            $"It should NOT depend on: {string.Join(", ", forbiddenDependencies)}. " +
            $"Failing types: {string.Join(", ", result.FailingTypeNames ?? new List<string>())}");
    }
}