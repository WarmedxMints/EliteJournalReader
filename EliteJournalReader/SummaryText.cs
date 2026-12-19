using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace EliteJournalReader
{
    /// <summary>Helpers for building the text returned by <see cref="JournalEventArgs.GetSummary"/>.</summary>
    internal static class SummaryText
    {
        private const int MaxDefaultParts = 6;
        private static readonly string[] InternalNameSuffixes = ["Type", "Mode", "Slot", "Ship", "Access", "Modifications"];
        private static readonly ConcurrentDictionary<Enum, string> enumText = new();

        private static readonly Regex wordBreak = new("(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", RegexOptions.Compiled);

        /// <summary>Joins the parts that have a value with commas.</summary>
        public static string Join(params string[] parts) => Join((IEnumerable<string>)parts);

        public static string Join(IEnumerable<string> parts) => string.Join(", ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));

        /// <summary>Adds text around a value, or returns nothing if there is no value.</summary>
        public static string With(string before, string value, string after = "")
            => string.IsNullOrWhiteSpace(value) ? string.Empty : before + value + after;

        public static string When(bool condition, string text) => condition ? text : string.Empty;

        /// <summary>Uses the localised name if there is one, otherwise tidies up the game's internal name.</summary>
        public static string Name(string localised, string raw)
            => Tidy(string.IsNullOrWhiteSpace(localised) ? raw : localised);

        public static string Tidy(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim();
            if (value.StartsWith('$'))
            {
                // e.g. $npc_name_decorate:#name=Enaya Vaille; or $water_name;
                int name = value.IndexOf("#name=", StringComparison.OrdinalIgnoreCase);
                value = name >= 0 ? value[(name + 6)..].Split(';', ':')[0] : value[1..].Split(';', ':')[0];
                if (value.EndsWith("_name", StringComparison.OrdinalIgnoreCase))
                    value = value[..^5];
                value = value.Replace('_', ' ').Trim();
            }

            return value.Length == 0 ? value : char.ToUpper(value[0], CultureInfo.CurrentCulture) + value[1..];
        }

        /// <summary>Tidies the game's internal text, but leaves anything written by a player as it is.</summary>
        public static string PlayerText(string localised, string raw)
        {
            string value = string.IsNullOrWhiteSpace(localised) ? raw : localised;
            return value != null && value.StartsWith('$') ? Tidy(value) : value;
        }

        public static string Words(string value)
            => string.IsNullOrEmpty(value) ? string.Empty : wordBreak.Replace(value, " ").Replace('_', ' ');

        /// <summary>The enum's description, or its name split into words. Unknown gives no text.</summary>
        public static string Text(Enum value)
        {
            if (value == null)
                return string.Empty;

            return enumText.GetOrAdd(value, static x =>
            {
                string name = x.ToString();
                if (name == "Unknown" || x.GetType().GetField(name) == null)
                    return string.Empty;

                string description = x.StringValue();
                return description == name ? Words(name) : description;
            });
        }

        public static string Number(double value, int decimals = 0) => value.ToString("N" + decimals, CultureInfo.CurrentCulture);

        public static string Credits(long value) => Number(value) + " cr";

        /// <summary>Credits, or nothing if the amount is missing or zero.</summary>
        public static string CreditsIfAny(string before, long? value) => value is null or 0 ? string.Empty : before + Credits(value.Value);

        /// <summary>A count with its noun, e.g. "1 jump" or "3 bodies".</summary>
        public static string Count(int value, string singular, string plural = null)
            => $"{Number(value)} {(value == 1 ? singular : plural ?? singular + "s")}";

        public static string Percent(double fraction) => Number(fraction * 100) + "%";

        public static string Position(double latitude, double longitude)
            => $"{Number(latitude, 4)}\u00B0, {Number(longitude, 4)}\u00B0";

        /// <summary>The position, or nothing for the 0, 0 the game's missing values give us.</summary>
        public static string PositionIfKnown(double latitude, double longitude)
            => latitude == 0 && longitude == 0 ? string.Empty : Position(latitude, longitude);

        public static string Signals(IEnumerable<(string Localised, string Type, int Count)> signals)
            => Join(signals.Select(x => $"{Name(x.Localised, x.Type)} x{x.Count}"));

        /// <summary>Text for events without their own summary, made from the simple values in their json.</summary>
        public static string FromJson(JObject json)
        {
            if (json == null)
                return string.Empty;

            return Join(json.Properties()
                .Where(x => !IsHidden(json, x.Name))
                .Select(x => Describe(x.Name, x.Value))
                .Where(x => x.Length > 0)
                .Take(MaxDefaultParts));
        }

        private static bool IsHidden(JObject json, string name)
            => name is "timestamp" or "event"
            || name.EndsWith("ID", StringComparison.Ordinal)
            || name.EndsWith("Address", StringComparison.Ordinal)
            || json.ContainsKey(name + "_Localised");

        private static string Describe(string name, JToken value)
        {
            bool localised = name.EndsWith("_Localised", StringComparison.Ordinal);
            string label = Tidy(Words(localised ? name[..^10] : name));

            switch (value.Type)
            {
                case JTokenType.Boolean:
                    return When((bool)value, label);
                case JTokenType.Integer:
                    return $"{label}: {Number((double)value)}";
                case JTokenType.Float:
                    return $"{label}: {((double)value).ToString("#,0.##", CultureInfo.CurrentCulture)}";
                case JTokenType.Date:
                    return $"{label}: {((DateTime)value).ToString("g", CultureInfo.CurrentCulture)}";
                case JTokenType.String:
                    string text = Tidy((string)value);
                    // Split up internal names, but leave anything that could be a player, ship or station name alone
                    if (!localised && InternalNameSuffixes.Any(x => name.EndsWith(x, StringComparison.Ordinal)))
                        text = Words(text);
                    return With(With("", label, ": "), text);
                case JTokenType.Array:
                    return $"{label}: {Number(((JArray)value).Count)}";
                default:
                    return string.Empty;
            }
        }
    }
}
