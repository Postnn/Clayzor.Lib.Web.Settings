using Microsoft.Extensions.Configuration;

namespace Clayzor.Lib.Web.Settings;

/// <summary>Настройки клиентского черновика полей.</summary>
public sealed class ClayDraftSettings
{
    /// <summary>Включает регистрацию, восстановление и сохранение черновиков; по умолчанию включено.</summary>
    public bool Enabled { get; set; } = true;
}

/// <summary>Привязка настроек черновика к конфигурации приложения.</summary>
public static class ClayDraftSettingsExtensions
{
    /// <summary>Читает ClayDraft:Enabled из appSettings web.config либо обычной конфигурации.</summary>
    public static ClayDraftSettings BindClayDraftSettings(this IConfiguration configuration)
    {
        var raw = WebConfigExtensions.ReadAppSettingFromWebConfig("ClayDraft:Enabled")
            ?? configuration["ClayDraft:Enabled"];
        return new ClayDraftSettings
        {
            Enabled = !bool.TryParse(raw, out var enabled) || enabled,
        };
    }
}
