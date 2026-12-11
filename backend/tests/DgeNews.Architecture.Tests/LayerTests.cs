using System.Reflection;
using NetArchTest.Rules;

namespace DgeNews.Architecture.Tests;

/// <summary>ADR-0012: Api → Business → DataAccess, with Contracts shared.</summary>
public class LayerTests
{
    private static readonly Assembly Api = typeof(Program).Assembly;
    private static readonly Assembly Business = typeof(Business.BusinessServiceCollectionExtensions).Assembly;
    private static readonly Assembly DataAccess = typeof(DataAccess.DataAccessServiceCollectionExtensions).Assembly;
    private static readonly Assembly Contracts = typeof(DgeNews.Contracts.NewsItemDto).Assembly;

    private static void AssertNoDependency(Assembly assembly, params string[] forbidden)
    {
        var result = Types.InAssembly(assembly).ShouldNot().HaveDependencyOnAny(forbidden).GetResult();

        Assert.True(result.IsSuccessful,
            $"{assembly.GetName().Name} must not depend on {string.Join(", ", forbidden)}. " +
            $"Offenders: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Api_does_not_skip_the_business_layer() =>
        AssertNoDependency(Api, "DgeNews.DataAccess", "Dapper", "Microsoft.Data.Sqlite");

    [Fact]
    public void Business_does_not_know_about_the_api_or_sql() =>
        AssertNoDependency(Business, "DgeNews.Api", "Dapper", "Microsoft.Data.Sqlite");

    [Fact]
    public void DataAccess_does_not_depend_upwards() =>
        AssertNoDependency(DataAccess, "DgeNews.Business", "DgeNews.Api");

    [Fact]
    public void Contracts_depend_on_nothing() =>
        AssertNoDependency(Contracts, "DgeNews.Api", "DgeNews.Business", "DgeNews.DataAccess");
}
