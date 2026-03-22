using System.Reflection;

namespace SelfMarket.Domain;

public static class AssemblyReference {
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}