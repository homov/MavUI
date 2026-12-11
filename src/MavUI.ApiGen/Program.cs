using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls.Metadata;
using MavUI.Theming;

namespace MavUI.ApiGen;

/// <summary>
/// Writes <c>api.json</c>: the machine-readable surface of MavUI, with the XML documentation
/// inline. Agents read it instead of guessing from decompiled assemblies.
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        var output = args.Length > 0
            ? Path.GetFullPath(args[0])
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "api.json"));

        var assembly = typeof(MavTheme).Assembly;
        var xml = LoadDocumentation(assembly);

        var types = assembly.GetExportedTypes()
            .Where(type => type.Namespace is "MavUI.Controls" or "MavUI.Theming")
            .Where(type => !type.IsNested)
            .OrderBy(type => type.Namespace, StringComparer.Ordinal)
            .ThenBy(type => type.Name, StringComparer.Ordinal)
            .Select(type => Describe(type, xml))
            .ToArray();

        var version = assembly.GetName().Version;
        var file = new ApiFile(
            version is null ? "0.1.0" : $"{version.Major}.{version.Minor}.{version.Build}",
            TargetFramework(assembly),
            types);

        var json = JsonSerializer.Serialize(file, JsonOptions);
        Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        File.WriteAllText(output, json + "\n");

        Console.WriteLine($"api.json: {output} ({types.Length} types)");
        return 0;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private static ApiType Describe(Type type, XDocument? xml)
    {
        var kind = type.IsEnum ? "enum"
            : type.IsInterface ? "interface"
            : type.IsValueType ? "struct"
            : type.IsAbstract && type.IsSealed ? "static class"
            : "class";

        var pseudoClasses = type.GetCustomAttributes<PseudoClassesAttribute>(inherit: false)
            .SelectMany(attribute => attribute.PseudoClasses)
            .Distinct()
            .ToArray();

        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(property => property.GetMethod is { IsPublic: true } && property.GetIndexParameters().Length == 0)
            .Select(property => new ApiProperty(
                property.Name,
                TypeName(property.PropertyType),
                Summary(xml, $"P:{type.FullName}.{property.Name}"),
                Default(property, type)))
            .ToArray();

        var events = type.GetEvents(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(@event => @event.AddMethod is { IsPublic: true })
            .Select(@event => new ApiEvent(
                @event.Name,
                TypeName(@event.EventHandlerType ?? typeof(EventHandler)),
                Summary(xml, $"E:{type.FullName}.{@event.Name}")))
            .ToArray();

        var members = type.IsEnum
            ? Enum.GetNames(type)
            : null;

        return new ApiType(
            type.Name,
            type.Namespace ?? string.Empty,
            kind,
            type.BaseType is { Namespace: not "System" } baseType ? baseType.FullName : null,
            Summary(xml, $"T:{type.FullName}"),
            pseudoClasses,
            properties,
            events,
            members);
    }

    private static string TargetFramework(Assembly assembly)
    {
        var framework = assembly.GetCustomAttribute<System.Runtime.Versioning.TargetFrameworkAttribute>();

        var version = framework?.FrameworkName?.Split("Version=v") is { Length: 2 } parts
            ? parts[1]
            : "11.0";

        return "net" + version;
    }

    private static object? Default(PropertyInfo property, Type declaringType)
    {
        var field = declaringType.GetField(
            property.Name + "Property",
            BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

        if (field?.GetValue(null) is not AvaloniaProperty avaloniaProperty)
            return null;

        var metadata = avaloniaProperty.GetMetadata(declaringType);
        var defaultValue = metadata.GetType().GetProperty("DefaultValue")?.GetValue(metadata);

        return defaultValue switch
        {
            null => null,
            string text => text,
            bool flag => flag,
            Enum value => value.ToString(),
            IFormattable formattable => formattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
            _ => defaultValue.ToString(),
        };
    }

    private static XDocument? LoadDocumentation(Assembly assembly)
    {
        var path = Path.Combine(AppContext.BaseDirectory, assembly.GetName().Name + ".xml");
        return File.Exists(path) ? XDocument.Load(path) : null;
    }

    private static string? Summary(XDocument? xml, string member)
    {
        var summary = xml?.Descendants("member")
            .FirstOrDefault(element => (string?)element.Attribute("name") == member)
            ?.Element("summary");

        if (summary is null)
            return null;

        var text = string.Join(" ", summary.Nodes().Select(TextOf));
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+([,.;:)])", "$1");

        return text.Length == 0 ? null : text;
    }

    private static string TextOf(XNode node) => node switch
    {
        XText text => text.Value,
        XElement element => element.Name.LocalName switch
        {
            "see" or "seealso" or "paramref" => Reference(element),
            _ => string.Join(" ", element.Nodes().Select(TextOf)),
        },
        _ => string.Empty,
    };

    private static string Reference(XElement element)
    {
        var reference = (string?)element.Attribute("cref") ?? (string?)element.Attribute("name") ?? string.Empty;

        // crefs look like "T:MavUI.Controls.Icons"; the last segment reads best in prose.
        return reference.Length == 0 ? string.Empty : reference[(reference.LastIndexOf(':') + 1)..].Split('.').Last();
    }

    private static string TypeName(Type type)
    {
        if (type == typeof(void)) return "void";
        if (type == typeof(string)) return "string";
        if (type == typeof(object)) return "object";
        if (type == typeof(bool)) return "bool";
        if (type == typeof(int)) return "int";
        if (type == typeof(double)) return "double";
        if (type == typeof(Thickness)) return "Thickness";
        if (type == typeof(CornerRadius)) return "CornerRadius";
        if (type.IsArray) return TypeName(type.GetElementType()!) + "[]";

        if (type.IsGenericType)
        {
            var name = type.Name[..type.Name.IndexOf('`')];
            var arguments = string.Join(", ", type.GetGenericArguments().Select(TypeName));
            return $"{name}<{arguments}>";
        }

        return type.Name;
    }

    private sealed record ApiFile(string Version, string TargetFramework, ApiType[] Types);

    private sealed record ApiType(
        string Name,
        string Namespace,
        string Kind,
        string? BaseType,
        string? Summary,
        string[] PseudoClasses,
        ApiProperty[] Properties,
        ApiEvent[] Events,
        string[]? Members);

    private sealed record ApiProperty(string Name, string Type, string? Summary, object? Default);

    private sealed record ApiEvent(string Name, string Type, string? Summary);
}
