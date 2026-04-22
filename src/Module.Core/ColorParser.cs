using Lab.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace Lab.Implementations.GenCode3;
public class ColorParser : IColorParser
{
    // Словарь с названиями цветов
    private static readonly Dictionary<string, string> ColorNames = new Dictionary<string,
   string>(StringComparer.OrdinalIgnoreCase)
    {
        ["#000000"] = "Black",
        ["#FFFFFF"] = "White",
        ["#FF0000"] = "Red",
        ["#00FF00"] = "Green",
        ["#0000FF"] = "Blue",
        ["#FFFF00"] = "Yellow",
        ["#FF00FF"] = "Magenta",
        ["#00FFFF"] = "Cyan",
        ["#808080"] = "Gray",
        ["#C0C0C0"] = "Silver",
        ["#800000"] = "Maroon",
        ["#808000"] = "Olive",
        ["#008000"] = "Dark Green",
        ["#800080"] = "Purple",
        ["#008080"] = "Teal",
        ["#000080"] = "Navy",
        ["#FFA500"] = "Orange",
        ["#FFC0CB"] = "Pink",
        ["#A52A2A"] = "Brown",
        ["#F0F8FF"] = "Alice Blue",
        ["#FAEBD7"] = "Antique White",
        ["#7FFFD4"] = "Aquamarine",
        ["#F0FFFF"] = "Azure",
        ["#F5F5DC"] = "Beige",
        ["#FFE4C4"] = "Bisque",
        ["#FFEBCD"] = "Blanched Almond",
        ["#8A2BE2"] = "Blue Violet",
        ["#DEB887"] = "Burly Wood"
    };
    public string RgbToHex(int r, int g, int b)
    {
        ValidateRgbValue(r, nameof(r));
        ValidateRgbValue(g, nameof(g));
        ValidateRgbValue(b, nameof(b));
        // Используем форматирование с двумя символами (добавляем ведущий ноль если
        нужно)
 return $"#{r:X2}{g:X2}{b:X2}";
    }
    public int[] HexToRgb(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            throw new ArgumentException("HEX значение не может быть пустым.", nameof(hex));
        // Очищаем входную строку
        string cleanHex = hex.Trim();
        // Проверяем формат HEX
        if (!IsValidHexFormat(cleanHex))
            throw new ArgumentException($"Некорректный формат HEX: {hex}. Ожидаемые
           форматы: #RGB, #RRGGBB, RGB, RRGGBB", nameof(hex));
 try
        {
            // Убираем # если есть
            string hexWithoutHash = cleanHex.TrimStart('#');
            // Преобразуем короткую запись (3 символа) в полную (6 символов)
            if (hexWithoutHash.Length == 3)
            {
                hexWithoutHash = ExpandShortHex(hexWithoutHash);
            }
            // Парсим компоненты
            int r = Convert.ToInt32(hexWithoutHash.Substring(0, 2), 16);
            int g = Convert.ToInt32(hexWithoutHash.Substring(2, 2), 16);
            int b = Convert.ToInt32(hexWithoutHash.Substring(4, 2), 16);
            return new int[] { r, g, b };
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Ошибка при парсинге HEX значения: {hex}",
           nameof(hex), ex);
        }
    }

    public string GetColorName(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            throw new ArgumentException("HEX значение не может быть пустым.", nameof(hex));
        try
        {
            // Нормализуем HEX к формату #RRGGBB для поиска в словаре
            string normalizedHex = NormalizeHexToUpper(hex);
            // Проверяем наличие в словаре
            if (ColorNames.TryGetValue(normalizedHex, out string colorName))
            {
                return colorName;
            }
            // Дополнительная проверка для короткой записи (например, #FFF -> #FFFFFF)
            if (normalizedHex.Length == 4) // #RGB
            {
                string expandedHex = ExpandShortHex(normalizedHex.Substring(1));
                if (ColorNames.TryGetValue($"#{expandedHex}", out colorName))
                {
                    return colorName;
                }
            }
            return "Unknown";
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Ошибка при получении названия цвета для HEX:
           { hex }", nameof(hex), ex);
        }
    }
    #region Private Methods
    private void ValidateRgbValue(int value, string paramName)
    {
        if (value < 0 || value > 255)
            throw new ArgumentException($"RGB компонента должна быть в диапазоне 0-255.
           Получено значение: { value }", paramName);
    }
    private bool IsValidHexFormat(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            return false;
        // Паттерн для HEX: может начинаться с # или без, 3 или 6 символов (A-F, a-f, 0-9)
        string pattern = @"^#?([0-9A-Fa-f]{3}|[0-9A-Fa-f]{6})$";
        return Regex.IsMatch(hex, pattern);
    }
    private string NormalizeHexToUpper(string hex)
    {
        string cleanHex = hex.Trim();
        // Добавляем # если его нет
        if (!cleanHex.StartsWith("#"))
        {
            cleanHex = "#" + cleanHex;
        }
        // Приводим к верхнему регистру
        return cleanHex.ToUpperInvariant();
    }
    private string ExpandShortHex(string shortHex)
    {
        if (shortHex.Length != 3)
            return shortHex;
        // Преобразуем #RGB в #RRGGBB (например, #F0F -> #FF00FF)
        return
       $"{shortHex[0]}{shortHex[0]}{shortHex[1]}{shortHex[1]}{shortHex[2]}{shortHex[2]}";
    }
    #endregion
}

