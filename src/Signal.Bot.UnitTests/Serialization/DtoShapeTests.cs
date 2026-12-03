using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Signal.Bot.Types;

namespace Signal.Bot.UnitTests.Serialization;

public class DtoShapeTests
{
    private static IEnumerable<Type> DtoTypes() => typeof(ErrorResponse).Assembly.GetTypes()
        .Where(t => t is { IsClass: true, IsPublic: true, Namespace: "Signal.Bot.Types" }
                    && t.GetCustomAttribute<CompilerGeneratedAttribute>() is null);

    [Fact]
    public void EveryDtoProperty_HasExplicitJsonNameAndPublicSetter()
    {
        var dtoTypes = DtoTypes().ToList();
        Assert.NotEmpty(dtoTypes);
        var problems = new List<string>();
        foreach (var type in dtoTypes)
        {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                         .Where(p => p.DeclaringType == type && p.Name != "EqualityContract"))
            {
                if (property.GetCustomAttribute<JsonIgnoreAttribute>() is not null)
                {
                    continue;
                }

                if (property.GetCustomAttribute<JsonPropertyNameAttribute>() is null)
                {
                    problems.Add($"{type.Name}.{property.Name}: no JsonPropertyName");
                }

                if (property.SetMethod is not { IsPublic: true })
                {
                    problems.Add($"{type.Name}.{property.Name}: no public setter");
                }
            }
        }

        Assert.Empty(problems);
    }
}
