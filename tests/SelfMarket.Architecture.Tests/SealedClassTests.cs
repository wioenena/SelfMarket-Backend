using System.Reflection;
using NetArchTest.Rules;
using SelfMarket.Presentation;

namespace SelfMarket.Architecture.Tests;

using PresentationAssembly = AssemblyReference;

public class SealedClassTests {
    [Fact]
    public void Application_Classes_Should_Be_Sealed() {
        Assembly assembly = PresentationAssembly.Assembly;

        string[] excludedClasses = ["Program", "ApiResponse"];

        PredicateList? rules = Types.InAssembly(assembly)
            .That()
            .AreClasses()
            .And().AreNotAbstract()
            .And().AreNotStatic()
            .And().DoNotHaveNameEndingWith("Exception");

        foreach (string excludedClass in excludedClasses) rules = rules.And().DoNotHaveName(excludedClass);

        TestResult? result = rules.Should().BeSealed().GetResult();

        Assert.True(result.IsSuccessful,
            $"Unsealed classes found. Please mark the following classes as 'sealed': {string.Join(", ", result.FailingTypeNames ?? new List<string>())}");
    }
}