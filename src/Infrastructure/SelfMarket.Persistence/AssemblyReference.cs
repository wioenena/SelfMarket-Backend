using System.Reflection;

namespace SelfMarket.Persistence;

public static class AssemblyReference {
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}