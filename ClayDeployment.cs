using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace Clayzor.Lib.Web.Settings;

/// <summary>Загрузка параметров среды перед регистрацией сервисов приложения.</summary>
public static class ClayDeployment
{
    /// <summary>Применяет настройки среды и локальные исключения. Переменные окружения добавляются последними.</summary>
    public static IConfigurationBuilder AddClayDeployment(this IConfigurationBuilder builder, string contentRoot, string? directory)
    {
        var local = Path.Combine(contentRoot, "web.config");
        builder.AddWebConfig(local);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            if (!Path.IsPathFullyQualified(directory))
                throw new InvalidOperationException("CLAYZOR_CONFIG должен содержать абсолютный путь.");

            foreach (var name in new[] { "Connections.config", "URI.config", "Settings.config" })
                AddValues(builder, Path.Combine(directory, name));
        }

        else if (File.Exists(local))
        {
            var developmentSource = (string?)XDocument.Load(local).Root?.Element("appSettings")?
                .Elements("add").FirstOrDefault(e => (string?)e.Attribute("key") == "Clay:DevelopmentConnections")?
                .Attribute("value");
            if (!string.IsNullOrWhiteSpace(developmentSource) && File.Exists(Path.Combine(contentRoot, developmentSource)))
                AddValues(builder, Path.GetFullPath(developmentSource, contentRoot), connectionsOnly: true);
        }

        if (File.Exists(local))
            AddValues(builder, local);
        return builder;
    }

    private static void AddValues(IConfigurationBuilder builder, string path, bool connectionsOnly = false)
    {
        var root = XDocument.Load(path).Root;
        if (root?.Name != "configuration")
            throw new InvalidDataException($"Ожидался элемент configuration в {path}.");

        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var section in root.Elements())
        {
            var connections = section.Name == "connectionStrings";
            if (!connections && (connectionsOnly || section.Name != "appSettings"))
                continue;

            foreach (var entry in section.Elements("add"))
            {
                var key = (string?)entry.Attribute(connections ? "name" : "key");
                var value = (string?)entry.Attribute(connections ? "connectionString" : "value");
                if (string.IsNullOrWhiteSpace(key) || value is null)
                    throw new InvalidDataException($"Некорректный элемент add в {path}.");
                if (!values.TryAdd(connections ? "ConnectionStrings:" + key : key, value))
                    throw new InvalidDataException($"Ключ {key} повторяется в {path}.");
            }
        }
        builder.AddInMemoryCollection(values);
    }

    /// <summary>Возвращает обязательное подключение без вывода его значения в сообщении об ошибке.</summary>
    public static string RequireConnection(this IConfiguration configuration, string name)
    {
        var value = configuration.GetConnectionString(name);
        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Не задана строка подключения {name} в Connections.config или web.config.")
            : value;
    }
}
