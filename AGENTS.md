> Глобальные правила и обзор решения — в корневом /AGENTS.md. Здесь — только специфика проекта Clayzor.Lib.Web.Settings.

Сборка `Clayzor.Lib.Web.Settings` содержит классы настроек и конфигурации Clayzor:
- `ClayAppSettings` — биндинг конфигурации (`BindClaySettings()`): явное чтение ключей `AppName`, `ClayGrid:DefaultPageSize`, `Sql:CommandTimeout`, `ClayApp:LdapPath`; connection string через `ConfigurationManager`
- `ClayDraftSettings` — глобальный переключатель `ClayDraft:Enabled` через `BindClayDraftSettings()`: читает `appSettings` web.config, по умолчанию `true`; не использует БД
- `ClayCorporateCulture` — загружает `Clayzor.Culture.config`, применяет ru-RU без Windows overrides к процессу и новым потокам, предоставляет `FormatDateTime` с отдельным шаблоном `f`. Файл копируется в output/publish; приложения вызывают `ClayCorporateCulture.Apply()` до создания остальных сервисов
- Не зависит от DALC и БД — только конфигурационные биндинги
- Зависимость `System.Configuration.ConfigurationManager` — для чтения `<connectionStrings>` и `<appSettings>` из `web.config`

## Connection string

`ConnectionString` заполняется по цепочке:
1. `settings.ApplicationName` = `configuration["AppName"] ?? "Clayzor"`; `DefaultPageSize` = `configuration["ClayGrid:DefaultPageSize"]`; `CommandTimeout` = `configuration["Sql:CommandTimeout"]`; `LdapPath` = `configuration["ClayApp:LdapPath"]`
2. Имя строки подключения читается из `configuration["ClayGrid:Dynamic:ConnectionStringName"]` (по умолчанию `"DefaultConnection"`)
3. Строка подключения с этим именем читается из `web.config` через `ConfigurationManager.OpenMappedExeConfiguration().ConnectionStrings`

## AppSettings из web.config

`URI_help_clayGrid` (URL справки ClayGrid) читается из `web.config` через `ConfigurationManager.OpenMappedExeConfiguration().AppSettings`. Имя ключа: `URI_help_clayGrid`. Свойство: `ClayAppSettings.UriHelpClayGrid`. Если ключ отсутствует или пуст — кнопка справки на тулбаре грида не отображается.

`AddWebConfigUriSettings(path)` загружает все ключи `URI_*` из `appSettings` указанного `web.config` как корневые ключи `IConfiguration`; путь должен строиться от `ContentRootPath`, чтобы одинаково работать в корневом и вложенном IIS-приложении. Остальные appSettings этот загрузчик не публикует.

Детали конфигурации — в корневом /AGENTS.md, раздел «## Configuration — connection string priority».
