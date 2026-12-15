using System.Globalization;
using System.Xml.Linq;

namespace Clayzor.Lib.Web.Settings;

/// <summary>Корпоративные форматы отображения из общего файла приложений Clayzor.</summary>
public sealed class ClayCorporateCulture
{
    private ClayCorporateCulture(CultureInfo culture, string longDateShortTimePattern)
    {
        Culture = CultureInfo.ReadOnly(culture);
        LongDateShortTimePattern = longDateShortTimePattern;
    }

    /// <summary>Культура приложения, установленная при запуске.</summary>
    public static ClayCorporateCulture? Current { get; private set; }

    /// <summary>Параметры отображения чисел и дат.</summary>
    public CultureInfo Culture { get; }

    private string LongDateShortTimePattern { get; }

    /// <summary>Загружает общую конфигурацию без изменения культуры процесса.</summary>
    public static ClayCorporateCulture Load(string path)
    {
        var settings = XDocument.Load(path).Root?.Element("appSettings")?.Elements("add")
            .ToDictionary(item => (string)item.Attribute("key")!, item => (string)item.Attribute("value")!, StringComparer.Ordinal);
        string Read(string key) => settings?.GetValueOrDefault("Culture." + key)
            ?? throw new InvalidOperationException($"Отсутствует параметр корпоративной культуры Culture.{key}.");
        int Decimals(string section) => int.Parse(Read(section + ".Decimals"), CultureInfo.InvariantCulture);
        int Pattern(string key, params string[] patterns)
        {
            var value = Read(key);
            var index = Array.IndexOf(patterns, value);
            return index >= 0 ? index : throw new InvalidOperationException($"Недопустимый шаблон Culture.{key}.");
        }

        var culture = new CultureInfo(Read("Name"), useUserOverride: false);
        _ = Pattern("Number.PositivePattern", "n");
        var number = culture.NumberFormat;
        number.NumberNegativePattern = Pattern("Number.NegativePattern", "(n)", "-n", "- n", "n-", "n -");
        number.NumberDecimalDigits = Decimals("Number");
        number.NumberDecimalSeparator = Read("Number.DecimalSeparator");
        number.NumberGroupSeparator = Read("Number.GroupSeparator");
        number.PercentPositivePattern = Pattern("Percent.PositivePattern", "n %", "n%", "%n", "% n");
        number.PercentNegativePattern = Pattern("Percent.NegativePattern",
            "-n %", "-n%", "-%n", "%-n", "%n-", "n-%", "n%-", "-% n", "n %-", "% n-", "% -n", "n- %");
        number.PercentDecimalDigits = Decimals("Percent");
        number.PercentDecimalSeparator = Read("Percent.DecimalSeparator");
        number.PercentGroupSeparator = Read("Percent.GroupSeparator");
        number.PercentSymbol = Read("Percent.Symbol");
        number.CurrencyPositivePattern = Pattern("Currency.PositivePattern", "$n", "n$", "$ n", "n $");
        number.CurrencyNegativePattern = Pattern("Currency.NegativePattern", "($n)", "-$n", "$-n", "$n-", "(n$)", "-n$",
            "n-$", "n$-", "-n $", "-$ n", "n $-", "$ n-", "$ -n", "n- $", "($ n)", "(n $)", "$- n");
        number.CurrencyDecimalDigits = Decimals("Currency");
        number.CurrencyDecimalSeparator = Read("Currency.DecimalSeparator");
        number.CurrencyGroupSeparator = Read("Currency.GroupSeparator");
        number.CurrencySymbol = Read("Currency.Symbol");

        var date = culture.DateTimeFormat;
        date.DateSeparator = Read("DateTime.DatePartsSeparator");
        date.TimeSeparator = Read("DateTime.TimePartsSeparator");
        date.AMDesignator = Read("DateTime.AM");
        date.PMDesignator = Read("DateTime.PM");
        date.ShortDatePattern = Read("DateTime.ShortDatePattern");
        date.LongDatePattern = Read("DateTime.LongDatePattern");
        date.ShortTimePattern = Read("DateTime.ShortTimePattern");
        date.LongTimePattern = Read("DateTime.LongTimePattern");
        date.FullDateTimePattern = Read("DateTime.FullDateTimePattern");
        date.MonthDayPattern = Read("DateTime.MonthDayPattern");
        date.YearMonthPattern = Read("DateTime.MonthYearPattern");
        return new ClayCorporateCulture(culture, Read("DateTime.LongDateShortTimePattern"));
    }

    /// <summary>Устанавливает корпоративную культуру для приложения и его новых потоков.</summary>
    public static void Apply(string? directory = null)
    {
        var configuration = Load(Path.Combine(string.IsNullOrWhiteSpace(directory) ? AppContext.BaseDirectory : directory, "Clayzor.Culture.config"));
        Current = configuration;
        CultureInfo.DefaultThreadCurrentCulture = configuration.Culture;
        CultureInfo.DefaultThreadCurrentUICulture = configuration.Culture;
        CultureInfo.CurrentCulture = configuration.Culture;
        CultureInfo.CurrentUICulture = configuration.Culture;
    }

    /// <summary>Форматирует дату, включая отдельный корпоративный шаблон f.</summary>
    public string FormatDateTime(DateTime value, string format) =>
        value.ToString(format == "f" ? LongDateShortTimePattern : format, Culture);
}
