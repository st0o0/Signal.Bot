using System.Reflection;
using System.Text.Json.Serialization;
using Signal.Bot.Internal;
using Signal.Bot.Requests;
using Signal.Bot.Serialization;

namespace Signal.Bot.UnitTests.Requests;

/// <summary>
/// Guards that every property of every request is exactly one of: a JSON body property, a route value or a query parameter.
/// </summary>
public class RequestShapeTests
{
    private static List<Type> RequestTypes() => typeof(RequestBase).Assembly.GetTypes()
        .Where(t => t is { IsAbstract: false, IsClass: true } && typeof(IRequest).IsAssignableFrom(t))
        .ToList();

    private static IEnumerable<PropertyInfo> DeclaredProperties(Type type) => type
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.DeclaringType == type && p.Name != "EqualityContract");

    private static HashSet<string> RouteValueNames(Type type) => type.GetConstructors()
        .SelectMany(c => c.GetParameters())
        .Select(p => p.Name!)
        .ToHashSet();

    /// <summary>
    /// Requests that always send a fixed query parameter and therefore have no property for it.
    /// </summary>
    private static readonly Dictionary<Type, string> FixedQueryStrings = new()
    {
        [typeof(GetGroupsExpandedRequest)] = "?expand=true",
        [typeof(GetGroupExpandedRequest)] = "?expand=true"
    };

    private static object CreateRequest(Type type)
    {
        var constructor = type.GetConstructors()
            .Where(c => c.GetParameters().All(p => p.ParameterType == typeof(string) || p.ParameterType == typeof(int)))
            .OrderByDescending(c => c.GetParameters().Length)
            .First();
        var arguments = constructor.GetParameters()
            .Select(p => p.ParameterType == typeof(int) ? (object)7 : $"route-{p.Name}")
            .ToArray();
        return constructor.Invoke(arguments);
    }

    private static object SampleValue(Type propertyType)
    {
        var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (type == typeof(string))
        {
            return "v";
        }

        if (type == typeof(string[]))
        {
            return new[] { "a", "b" };
        }

        if (type == typeof(bool))
        {
            return true;
        }

        return type == typeof(int) ? 3 : throw new NotSupportedException(type.Name);
    }

    [Fact]
    public void EveryRequestProperty_IsExactlyOneOfBodyRouteValueOrQueryParameter()
    {
        var requestTypes = RequestTypes();
        Assert.NotEmpty(requestTypes);

        var problems = new List<string>();
        foreach (var type in requestTypes)
        {
            var routeValues = RouteValueNames(type);
            foreach (var property in DeclaredProperties(type))
            {
                var isBody = property.GetCustomAttribute<JsonPropertyNameAttribute>() is not null;
                var isQuery = property.GetCustomAttribute<QueryParameterAttribute>() is not null;
                var isIgnored = property.GetCustomAttribute<JsonIgnoreAttribute>() is not null;
                var isRoute = !isBody && !isQuery && isIgnored && routeValues.Contains(property.Name);

                var classes = new[] { isBody, isQuery, isRoute }.Count(x => x);
                if (classes != 1)
                {
                    problems.Add($"{type.Name}.{property.Name}: unclassified or ambiguous " +
                                 $"(body={isBody}, query={isQuery}, route={isRoute})");
                }

                if (isQuery && !isIgnored)
                {
                    problems.Add($"{type.Name}.{property.Name}: query parameter is not JsonIgnore, it would leak into the body");
                }

                if (isBody && isIgnored)
                {
                    problems.Add($"{type.Name}.{property.Name}: body property is JsonIgnore");
                }
            }
        }

        Assert.Empty(problems);
    }

    [Fact]
    public void EveryRouteValue_IsPartOfTheEndpointPath()
    {
        var problems = new List<string>();
        foreach (var type in RequestTypes())
        {
            var request = (IRequest)CreateRequest(type);
            var routeValues = RouteValueNames(type);
            foreach (var property in DeclaredProperties(type).Where(p => routeValues.Contains(p.Name)))
            {
                var value = property.GetValue(request)!.ToString();
                if (!request.MethodName.Contains(value!, StringComparison.Ordinal))
                {
                    problems.Add($"{type.Name}.{property.Name}: value is not part of {request.MethodName}");
                }
            }
        }

        Assert.Empty(problems);
    }

    [Fact]
    public void EveryQueryParameter_IsWrittenToTheQueryStringUnderItsApiName()
    {
        var problems = new List<string>();
        var queryRequestCount = 0;
        foreach (var type in RequestTypes())
        {
            var properties = DeclaredProperties(type)
                .Where(p => p.GetCustomAttribute<QueryParameterAttribute>() is not null)
                .ToList();
            if (properties.Count == 0)
            {
                var emptyRegistry = new QueryParameterRegistry();
                ((IRequest)CreateRequest(type)).AddQueryParameters(emptyRegistry);
                var expected = FixedQueryStrings.GetValueOrDefault(type, string.Empty);
                if (emptyRegistry.Build() != expected)
                {
                    problems.Add($"{type.Name}: writes query parameters without a [QueryParameter] property");
                }

                continue;
            }

            queryRequestCount++;
            var request = CreateRequest(type);
            foreach (var property in properties)
            {
                property.SetValue(request, SampleValue(property.PropertyType));
            }

            var registry = new QueryParameterRegistry();
            ((IRequest)request).AddQueryParameters(registry);
            var query = registry.Build();
            foreach (var name in properties.Select(p => p.GetCustomAttribute<QueryParameterAttribute>()!.Name))
            {
                if (!query.Contains($"{name}=", StringComparison.Ordinal))
                {
                    problems.Add($"{type.Name}: query parameter '{name}' is not written, query was '{query}'");
                }
            }
        }

        Assert.Empty(problems);
        Assert.Equal(6, queryRequestCount);
    }

    [Fact]
    public void NoRequest_HasARouteThatStartsWithASlash()
    {
        var requestTypes = RequestTypes();
        Assert.NotEmpty(requestTypes);

        var offenders = requestTypes
            .Select(t => (Type: t.Name, Route: ((IRequest)CreateRequest(t)).MethodName))
            .Where(x => x.Route.StartsWith('/'))
            .Select(x => $"{x.Type}: {x.Route}")
            .ToList();

        Assert.Empty(offenders);
    }

    [Fact]
    public void QueryParametersAreNeverSerializedIntoTheBody()
    {
        var leaks = new List<string>();
        foreach (var type in RequestTypes())
        {
            var queryNames = DeclaredProperties(type)
                .Select(p => p.GetCustomAttribute<QueryParameterAttribute>()?.Name)
                .OfType<string>()
                .ToHashSet();
            leaks.AddRange(JsonBotAPI.Get(type).Properties
                .Where(p => p.Get is not null && queryNames.Contains(p.Name))
                .Select(p => $"{type.Name}.{p.Name}"));
        }

        Assert.Empty(leaks);
    }

    [Fact]
    public void GetRequests_NeverDefineBodyProperties()
    {
        var problems = RequestTypes()
            .Where(t => ((IRequest)CreateRequest(t)).HttpMethod == HttpMethod.Get)
            .Where(t => JsonBotAPI.Get(t).Properties.Any(p => p.Get is not null))
            .Select(t => t.Name)
            .ToList();

        Assert.Empty(problems);
    }

    [Fact]
    public void RequestsWithoutResponseBody_DoNotUseAPlaceholderResponseType()
    {
        var placeholders = RequestTypes()
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
                .Select(i => (Request: t.Name, Response: i.GetGenericArguments()[0])))
            .Where(x => x.Response == typeof(object) || x.Response == typeof(string))
            .Select(x => $"{x.Request}: {x.Response.Name}")
            .ToList();

        Assert.Empty(placeholders);
    }
}
