

using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine.Localization;

namespace ProbablyHelpful
{
    public static class ModTooltipRegistration
    {
        public static Dictionary<string, RichStringText> CustomManufacturers = new Dictionary<string, RichStringText>();
        public struct RichStringText
        {
            public string ModId { get; }
            public string EnglishName { get; }
            public string LocaleKey { get; }
            public RenderHandler.ColorPalette Color { get; }
            public bool Bold { get; }
            public bool Italic { get; }
            public bool Underline { get; }
            public bool Strikethrough { get; }
            public RenderHandler.ColorPalette BackgroundColor { get; }
            public RenderHandler.ColorPalette UnderlineColor { get; }
            public RenderHandler.ColorPalette StrikethroughColor { get; }
            public string Text()
            {
                if (LocaleKey == null) return EnglishName;
                if (LocaleKey != null)
                {
                    var text = ModHelper.GetLocalized(ModId, LocaleKey);
                    if (text != null && text != LocaleKey) return text;
                }
                return EnglishName;
            }

            public RichStringText(string modId, string englishName, string localeKey
            , RenderHandler.ColorPalette color = RenderHandler.ColorPalette.None, bool bold = false, bool italic = false, bool underline = false, bool strikethrough = false
            , RenderHandler.ColorPalette backgroundColor = RenderHandler.ColorPalette.None, RenderHandler.ColorPalette underlineColor = RenderHandler.ColorPalette.None, RenderHandler.ColorPalette strikethroughColor = RenderHandler.ColorPalette.None)
            {
                ModId = modId;
                EnglishName = englishName;
                LocaleKey = localeKey;
                Color = color;
                Bold = bold;
                Italic = italic;
                Underline = underline;
                Strikethrough = strikethrough;
                BackgroundColor = backgroundColor;
                UnderlineColor = underlineColor;
                StrikethroughColor = strikethroughColor;
            }
            // Settings
            public void Deconstruct(out RenderHandler.ColorPalette color, out bool bold, out bool italic, out bool underline, out bool strikethrough
            , out RenderHandler.ColorPalette backgroundColor, out RenderHandler.ColorPalette underlineColor, out RenderHandler.ColorPalette strikethroughColor)
            {
                color = Color;
                bold = Bold;
                italic = Italic;
                underline = Underline;
                strikethrough = Strikethrough;
                backgroundColor = BackgroundColor;
                underlineColor = UnderlineColor;
                strikethroughColor = StrikethroughColor;
            }

        }

        public static void RegisterManufacturer(string modId, string manufacturer, string englishName, string localeKey = null
            , RenderHandler.ColorPalette color = RenderHandler.ColorPalette.None)
        {
            CustomManufacturers[manufacturer] = new RichStringText(modId, englishName, localeKey, color, underline: true);
        }

        public static Action<RichTextBuilder, GameItem> RegisterTagValue(string tagKey, RichStringText rst, Func<GameItem,string> getValue)
        {
            return (builder, item) =>
            {
                if (!item.IsTag(tagKey)) return;
                builder.AddLine($" {rst.Text()}: {getValue(item)}", ignoreEmpty: true, color: rst.Color);
            };
        }
        public static Action<RichTextBuilder, GameItem> RegisterTagStringValue(string modId, string tagKey, string englishName, string localeKey = null
            , RenderHandler.ColorPalette color = RenderHandler.ColorPalette.LightCyan) =>
            RegisterTagValue(tagKey, new RichStringText(modId, englishName, localeKey, color), (item) => item.GetTagReadonly(tagKey).GetString());
        public static Action<RichTextBuilder, GameItem> RegisterTagIntValue(string modId, string tagKey, string englishName, string localeKey = null
            , RenderHandler.ColorPalette color = RenderHandler.ColorPalette.LightCyan) =>
            RegisterTagValue(tagKey, new RichStringText(modId, englishName, localeKey, color), (item) => item.GetTagReadonly(tagKey).GetInt().ToString());
        public static Action<RichTextBuilder, GameItem> RegisterTagFloatValue(string modId, string tagKey, string englishName, string localeKey = null
            , RenderHandler.ColorPalette color = RenderHandler.ColorPalette.LightCyan, int precision = 2) =>
            RegisterTagValue(tagKey, new RichStringText(modId, englishName, localeKey, color), (item) => item.GetTagReadonly(tagKey).GetFloat().ToString($"F{precision}"));
    }

    [HarmonyPatch]
    public static class HarmonyTooltipRegistration
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameItem), nameof(GameItem.DisplayManufacturer))]
        public static void DisplayManufacturerPostfix(GameItem __instance, RichTextBuilder builder, string manufacturer)
        {
            if (manufacturer == null) return;
            if (!ModTooltipRegistration.CustomManufacturers.TryGetValue(manufacturer, out var rst)) return;
            builder.AddLine(rst);
        }
    }

    // Extension Method
    public static class RichTextBuilderExtensions
    {
        public static RichTextBuilder AddLine(this RichTextBuilder builder, ModTooltipRegistration.RichStringText rst, bool ignoreEmpty = true)
        {
            var (color, bold, italic, underline, strikethrough, backgroundColor, underlineColor, strikethroughColor) = rst;
            return builder.AddLine(rst.Text(), ignoreEmpty, color, bold, italic, underline, strikethrough, backgroundColor, underlineColor, strikethroughColor);
        }
    }
}