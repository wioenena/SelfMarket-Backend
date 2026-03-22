using System.Reflection;

namespace SelfMarket.Presentation;

public static class AssemblyReference {
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}