using BepInEx.Configuration;
using System;
using System.Collections.Generic;

namespace TraderSpace
{
    internal static class Settings
    {
        public static ConfigFile Config;
        public static List<ConfigEntryBase> ConfigEntries = new List<ConfigEntryBase>();

        public static ConfigEntry<float> PanelWidth;
        public static ConfigEntry<float> NameOffsetX;
        public static ConfigEntry<float> NameOffsetY;
        public static ConfigEntry<float> MoneyOffsetX;
        public static ConfigEntry<float> MoneyOffsetY;
        public static ConfigEntry<float> LevelIconOffsetX;
        public static ConfigEntry<float> LevelIconOffsetY;
        public static ConfigEntry<float> TraderRequirementsOffsetX;
        public static ConfigEntry<float> TraderRequirementsOffsetY;
        public static ConfigEntry<float> DividerLineOffsetX;
        public static ConfigEntry<float> DividerLineOffsetY;

        public static void Init(ConfigFile config, EventHandler onChanged)
        {
            Config = config;
            ConfigEntries.Clear();

            // --- General ---
            ConfigEntries.Add(PanelWidth = Bind(config, onChanged, "Background Panel", "Panel Width", 415f,
                new ConfigDescription(
                    "Horizontal size of the background panel.",
                    new AcceptableValueRange<float>(0f, 650f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(NameOffsetX = Bind(config, onChanged, "Name", "Name X Offset", 420f,
                new ConfigDescription(
                    "Horizontal offset for the player name.",
                    new AcceptableValueRange<float>(104f, 600f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(NameOffsetY = Bind(config, onChanged, "Name", "Name Y Offset", -2f,
                new ConfigDescription(
                    "Vertical offset for the player name.",
                    new AcceptableValueRange<float>(-132f, 24f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(MoneyOffsetX = Bind(config, onChanged, "Money", "Money X Offset", 154f,
                new ConfigDescription(
                    "Horizontal offset for the money display.",
                    new AcceptableValueRange<float>(32f, 540f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(MoneyOffsetY = Bind(config, onChanged, "Money", "Money Y Offset", -5f,
                new ConfigDescription(
                    "Vertical offset for the money display.",
                    new AcceptableValueRange<float>(-103f, 55f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(LevelIconOffsetX = Bind(config, onChanged, "Level Icon", "Level Icon X Offset", 300f,
                new ConfigDescription(
                    "Horizontal offset for the player level icon.",
                    new AcceptableValueRange<float>(-123f, 380f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(LevelIconOffsetY = Bind(config, onChanged, "Level Icon", "Level Icon Y Offset", -3f,
                new ConfigDescription(
                    "Vertical offset for the player level icon.",
                    new AcceptableValueRange<float>(-90f, 7f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(TraderRequirementsOffsetX = Bind(config, onChanged, "Trader Requirements", "Requirements X Offset", 200f,
                new ConfigDescription(
                    "Horizontal offset for the trader requirements block.",
                    new AcceptableValueRange<float>(0f, 600f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(TraderRequirementsOffsetY = Bind(config, onChanged, "Trader Requirements", "Requirements Y Offset", -8f,
                new ConfigDescription(
                    "Vertical offset for the trader requirements block.",
                    new AcceptableValueRange<float>(-23f, 100f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(DividerLineOffsetX = Bind(config, onChanged, "Divider Line", "Divider Line X Offset", 260f,
                new ConfigDescription(
                    "Horizontal offset for the divider line.",
                    new AcceptableValueRange<float>(100f, 630f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            ConfigEntries.Add(DividerLineOffsetY = Bind(config, onChanged, "Divider Line", "Line Y Offset", -10f,
                new ConfigDescription(
                    "Vertical offset for the divider line.",
                    new AcceptableValueRange<float>(-85f, 87f),
                    new ConfigurationManagerAttributes { IsAdvanced = false })));
            RecalcOrder();
        }

        private static ConfigEntry<float> Bind(ConfigFile config, EventHandler onChanged, string section, string key, float defaultValue, ConfigDescription description)
        {
            ConfigEntry<float> entry = config.Bind(section, key, defaultValue, description);
            entry.SettingChanged += onChanged;
            return entry;
        }

        private static void RecalcOrder()
        {
            // Set the Order field for all settings, to avoid unnecessary changes when adding new settings
            int settingOrder = ConfigEntries.Count;
            foreach (var entry in ConfigEntries)
            {
                ConfigurationManagerAttributes attributes = entry.Description.Tags[0] as ConfigurationManagerAttributes;
                if (attributes != null)
                {
                    attributes.Order = settingOrder;
                }

                settingOrder--;
            }
        }
    }
}
