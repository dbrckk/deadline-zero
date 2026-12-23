using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DeadlineZero.Core
{
    /// <summary>
    /// Compact dependency-free JSON parser/writer for Unity (JsonUtility cannot handle dictionaries).
    /// Object model: Dictionary&lt;string, object&gt;, List&lt;object&gt;, string, long, double, bool, null.
    /// </summary>
    public static class DzJson
    {
        public static object Parse(string json)
        {
            if (json == null)
            {
                throw new FormatException("JSON input is null.");
            }
            int index = 0;
            object value = ParseValue(json, ref index);
            SkipWhitespace(json, ref index);
            if (index != json.Length)
            {
                throw new FormatException("Unexpected trailing JSON content at position " + index + ".");
            }
            return value;
        }

        public static bool TryParse(string json, out object value)
        {
            try
            {
                value = Parse(json);
                return true;
            }
            catch (Exception)
            {
                value = null;
                return false;
            }
        }

        public static string Stringify(object value)
        {
            return Stringify(value, "\t");
        }

        public static string Stringify(object value, string indent)
        {
            StringBuilder builder = new StringBuilder();
            WriteValue(builder, value, indent, 0);
            return builder.ToString();
        }

        public static string GetString(IDictionary<string, object> data, string key, string fallback)
        {
            object value;
            if (data == null || !data.TryGetValue(key, out value) || value == null)
            {
                return fallback;
            }
            string text = value as string;
            if (text != null)
            {
                return text;
            }
            if (value is bool)
            {
                return ((bool)value) ? "true" : "false";
            }
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        public static int GetInt(IDictionary<string, object> data, string key, int fallback)
        {
            object value;
            if (data == null || !data.TryGetValue(key, out value) || value == null)
            {
                return fallback;
            }
            if (value is bool)
            {
                return ((bool)value) ? 1 : 0;
            }
            if (value is long)
            {
                long longValue = (long)value;
                if (longValue > int.MaxValue) return int.MaxValue;
                if (longValue < int.MinValue) return int.MinValue;
                return (int)longValue;
            }
            if (value is int) return (int)value;
            if (value is double) return (int)(double)value;
            if (value is float) return (int)(float)value;
            if (value is decimal) return (int)(decimal)value;
            string text = value as string;
            if (text != null)
            {
                text = text.Trim();
                long parsedLong;
                if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedLong))
                {
                    if (parsedLong > int.MaxValue) return int.MaxValue;
                    if (parsedLong < int.MinValue) return int.MinValue;
                    return (int)parsedLong;
                }
                double parsedDouble;
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedDouble))
                {
                    return (int)parsedDouble;
                }
            }
            return fallback;
        }

        public static float GetFloat(IDictionary<string, object> data, string key, float fallback)
        {
            object value;
            if (data == null || !data.TryGetValue(key, out value) || value == null)
            {
                return fallback;
            }
            if (value is bool)
            {
                return ((bool)value) ? 1f : 0f;
            }
            if (value is float) return (float)value;
            if (value is double) return (float)(double)value;
            if (value is long) return (float)(long)value;
            if (value is int) return (float)(int)value;
            if (value is decimal) return (float)(decimal)value;
            string text = value as string;
            if (text != null)
            {
                float parsedFloat;
                if (float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedFloat))
                {
                    return parsedFloat;
                }
            }
            return fallback;
        }

        public static bool GetBool(IDictionary<string, object> data, string key, bool fallback)
        {
            object value;
            if (data == null || !data.TryGetValue(key, out value) || value == null)
            {
                return fallback;
            }
            if (value is bool) return (bool)value;
            if (value is long) return (long)value != 0L;
            if (value is int) return (int)value != 0;
            if (value is double) return (double)value != 0.0;
            if (value is float) return (float)value != 0f;
            string text = value as string;
            if (text != null)
            {
                text = text.Trim();
                if (string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || text == "1")
                {
                    return true;
                }
                if (string.Equals(text, "false", StringComparison.OrdinalIgnoreCase) || text == "0")
                {
                    return false;
                }
            }
            return fallback;
        }

        public static Dictionary<string, object> GetObject(IDictionary<string, object> data, string key)
        {
            object value;
            if (data == null || !data.TryGetValue(key, out value))
            {
                return null;
            }
            return value as Dictionary<string, object>;
        }

        public static List<object> GetArray(IDictionary<string, object> data, string key)
        {
            object value;
            if (data == null || !data.TryGetValue(key, out value))
            {
                return null;
            }
            return value as List<object>;
        }

        public static List<string> GetStringList(IDictionary<string, object> data, string key)
        {
            List<string> result = new List<string>();
            List<object> raw = GetArray(data, key);
            if (raw == null)
            {
                return result;
            }
            for (int i = 0; i < raw.Count; i++)
            {
                object item = raw[i];
                if (item == null)
                {
                    continue;
                }
                string text = item as string;
                if (text != null)
                {
                    result.Add(text);
                }
                else
                {
                    result.Add(Convert.ToString(item, CultureInfo.InvariantCulture));
                }
            }
            return result;
        }

        private static void SkipWhitespace(string json, ref int index)
        {
            while (index < json.Length)
            {
                char c = json[index];
                if (c == ' ' || c == '\t' || c == '\n' || c == '\r')
                {
                    index++;
                }
                else
                {
                    break;
                }
            }
        }

        private static object ParseValue(string json, ref int index)
        {
            SkipWhitespace(json, ref index);
            if (index >= json.Length)
            {
                throw new FormatException("Unexpected end of JSON.");
            }
            char c = json[index];
            if (c == '{')
            {
                return ParseObject(json, ref index);
            }
            if (c == '[')
            {
                return ParseArray(json, ref index);
            }
            if (c == '"')
            {
                return ParseString(json, ref index);
            }
            if (c == 't')
            {
                ExpectLiteral(json, ref index, "true");
                return true;
            }
            if (c == 'f')
            {
                ExpectLiteral(json, ref index, "false");
                return false;
            }
            if (c == 'n')
            {
                ExpectLiteral(json, ref index, "null");
                return null;
            }
            if (c == '-' || (c >= '0' && c <= '9'))
            {
                return ParseNumber(json, ref index);
            }
            throw new FormatException("Unexpected JSON character '" + c + "' at position " + index + ".");
        }

        private static Dictionary<string, object> ParseObject(string json, ref int index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>(StringComparer.Ordinal);
            index++; // '{'
            SkipWhitespace(json, ref index);
            if (index < json.Length && json[index] == '}')
            {
                index++;
                return result;
            }
            while (true)
            {
                SkipWhitespace(json, ref index);
                if (index >= json.Length || json[index] != '"')
                {
                    throw new FormatException("Expected JSON object key at position " + index + ".");
                }
                string key = ParseString(json, ref index);
                SkipWhitespace(json, ref index);
                if (index >= json.Length || json[index] != ':')
                {
                    throw new FormatException("Expected ':' after JSON key at position " + index + ".");
                }
                index++;
                object value = ParseValue(json, ref index);
                result[key] = value;
                SkipWhitespace(json, ref index);
                if (index >= json.Length)
                {
                    throw new FormatException("Unterminated JSON object.");
                }
                char c = json[index];
                if (c == ',')
                {
                    index++;
                    continue;
                }
                if (c == '}')
                {
                    index++;
                    return result;
                }
                throw new FormatException("Expected ',' or '}' in JSON object at position " + index + ".");
            }
        }

        private static List<object> ParseArray(string json, ref int index)
        {
            List<object> result = new List<object>();
            index++; // '['
            SkipWhitespace(json, ref index);
            if (index < json.Length && json[index] == ']')
            {
                index++;
                return result;
            }
            while (true)
            {
                object value = ParseValue(json, ref index);
                result.Add(value);
                SkipWhitespace(json, ref index);
                if (index >= json.Length)
                {
                    throw new FormatException("Unterminated JSON array.");
                }
                char c = json[index];
                if (c == ',')
                {
                    index++;
                    continue;
                }
                if (c == ']')
                {
                    index++;
                    return result;
                }
                throw new FormatException("Expected ',' or ']' in JSON array at position " + index + ".");
            }
        }

        private static string ParseString(string json, ref int index)
        {
            StringBuilder builder = new StringBuilder();
            index++; // opening quote
            while (index < json.Length)
            {
                char c = json[index++];
                if (c == '"')
                {
                    return builder.ToString();
                }
                if (c == '\\')
                {
                    if (index >= json.Length)
                    {
                        throw new FormatException("Unterminated JSON escape.");
                    }
                    char esc = json[index++];
                    switch (esc)
                    {
                        case '"': builder.Append('"'); break;
                        case '\\': builder.Append('\\'); break;
                        case '/': builder.Append('/'); break;
                        case 'b': builder.Append('\b'); break;
                        case 'f': builder.Append('\f'); break;
                        case 'n': builder.Append('\n'); break;
                        case 'r': builder.Append('\r'); break;
                        case 't': builder.Append('\t'); break;
                        case 'u':
                            if (index + 4 > json.Length)
                            {
                                throw new FormatException("Invalid JSON unicode escape.");
                            }
                            string hex = json.Substring(index, 4);
                            int code;
                            if (!int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                            {
                                throw new FormatException("Invalid JSON unicode escape.");
                            }
                            builder.Append((char)code);
                            index += 4;
                            break;
                        default:
                            throw new FormatException("Invalid JSON escape '\\" + esc + "'.");
                    }
                }
                else
                {
                    builder.Append(c);
                }
            }
            throw new FormatException("Unterminated JSON string.");
        }

        private static object ParseNumber(string json, ref int index)
        {
            int start = index;
            if (json[index] == '-')
            {
                index++;
            }
            while (index < json.Length && json[index] >= '0' && json[index] <= '9')
            {
                index++;
            }
            bool isFloat = false;
            if (index < json.Length && json[index] == '.')
            {
                isFloat = true;
                index++;
                while (index < json.Length && json[index] >= '0' && json[index] <= '9')
                {
                    index++;
                }
            }
            if (index < json.Length && (json[index] == 'e' || json[index] == 'E'))
            {
                isFloat = true;
                index++;
                if (index < json.Length && (json[index] == '+' || json[index] == '-'))
                {
                    index++;
                }
                while (index < json.Length && json[index] >= '0' && json[index] <= '9')
                {
                    index++;
                }
            }
            string token = json.Substring(start, index - start);
            if (!isFloat)
            {
                long longValue;
                if (long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out longValue))
                {
                    return longValue;
                }
            }
            double doubleValue;
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out doubleValue))
            {
                throw new FormatException("Invalid JSON number '" + token + "'.");
            }
            return doubleValue;
        }

        private static void ExpectLiteral(string json, ref int index, string literal)
        {
            if (index + literal.Length > json.Length ||
                string.CompareOrdinal(json, index, literal, 0, literal.Length) != 0)
            {
                throw new FormatException("Invalid JSON literal at position " + index + ".");
            }
            index += literal.Length;
        }

        private static void WriteValue(StringBuilder builder, object value, string indent, int depth)
        {
            if (value == null)
            {
                builder.Append("null");
                return;
            }
            string text = value as string;
            if (text != null)
            {
                WriteString(builder, text);
                return;
            }
            if (value is bool)
            {
                builder.Append(((bool)value) ? "true" : "false");
                return;
            }
            if (value is char)
            {
                WriteString(builder, value.ToString());
                return;
            }
            if (value is float)
            {
                float floatValue = (float)value;
                if (float.IsNaN(floatValue) || float.IsInfinity(floatValue))
                {
                    builder.Append("null");
                }
                else
                {
                    builder.Append(floatValue.ToString("R", CultureInfo.InvariantCulture));
                }
                return;
            }
            if (value is double)
            {
                double doubleValue = (double)value;
                if (double.IsNaN(doubleValue) || double.IsInfinity(doubleValue))
                {
                    builder.Append("null");
                }
                else
                {
                    builder.Append(doubleValue.ToString("R", CultureInfo.InvariantCulture));
                }
                return;
            }
            if (value is sbyte || value is byte || value is short || value is ushort ||
                value is int || value is uint || value is long || value is ulong ||
                value is decimal)
            {
                builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
                return;
            }
            IDictionary<string, object> typedDictionary = value as IDictionary<string, object>;
            if (typedDictionary != null)
            {
                WriteDictionary(builder, typedDictionary, indent, depth);
                return;
            }
            IDictionary dictionary = value as IDictionary;
            if (dictionary != null)
            {
                Dictionary<string, object> converted = new Dictionary<string, object>(StringComparer.Ordinal);
                foreach (DictionaryEntry entry in dictionary)
                {
                    converted[Convert.ToString(entry.Key, CultureInfo.InvariantCulture)] = entry.Value;
                }
                WriteDictionary(builder, converted, indent, depth);
                return;
            }
            IEnumerable enumerable = value as IEnumerable;
            if (enumerable != null)
            {
                WriteArray(builder, enumerable, indent, depth);
                return;
            }
            WriteString(builder, Convert.ToString(value, CultureInfo.InvariantCulture));
        }

        private static void WriteDictionary(StringBuilder builder, IDictionary<string, object> dictionary, string indent, int depth)
        {
            if (dictionary.Count == 0)
            {
                builder.Append("{}");
                return;
            }
            builder.Append('{');
            builder.Append('\n');
            bool first = true;
            foreach (KeyValuePair<string, object> pair in dictionary)
            {
                if (!first)
                {
                    builder.Append(",\n");
                }
                first = false;
                AppendIndent(builder, indent, depth + 1);
                WriteString(builder, pair.Key);
                builder.Append(": ");
                WriteValue(builder, pair.Value, indent, depth + 1);
            }
            builder.Append('\n');
            AppendIndent(builder, indent, depth);
            builder.Append('}');
        }

        private static void WriteArray(StringBuilder builder, IEnumerable enumerable, string indent, int depth)
        {
            List<object> items = new List<object>();
            foreach (object item in enumerable)
            {
                items.Add(item);
            }
            if (items.Count == 0)
            {
                builder.Append("[]");
                return;
            }
            builder.Append('[');
            builder.Append('\n');
            for (int i = 0; i < items.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(",\n");
                }
                AppendIndent(builder, indent, depth + 1);
                WriteValue(builder, items[i], indent, depth + 1);
            }
            builder.Append('\n');
            AppendIndent(builder, indent, depth);
            builder.Append(']');
        }

        private static void AppendIndent(StringBuilder builder, string indent, int depth)
        {
            if (string.IsNullOrEmpty(indent))
            {
                return;
            }
            for (int i = 0; i < depth; i++)
            {
                builder.Append(indent);
            }
        }

        private static void WriteString(StringBuilder builder, string text)
        {
            builder.Append('"');
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                switch (c)
                {
                    case '"': builder.Append("\\\""); break;
                    case '\\': builder.Append("\\\\"); break;
                    case '\b': builder.Append("\\b"); break;
                    case '\f': builder.Append("\\f"); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\t': builder.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                        {
                            builder.Append("\\u");
                            builder.Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            builder.Append(c);
                        }
                        break;
                }
            }
            builder.Append('"');
        }
    }
}
