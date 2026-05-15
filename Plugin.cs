using BepInEx;
using BepInEx.Logging;
using EFT.UI;
using SPT.Reflection.Patching;
using System;
using UnityEngine;

namespace TraderSpace
{
    [BepInPlugin("com.fiodor.traderspace", "Trader Space", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource LogSource;

        private void Awake()
        {
            LogSource = Logger;
            Settings.Init(Config, OnConfigChanged);
            new TradingPlayerPanelSetPatch().Enable();

            Logger.LogInfo("Trader Space 1.0.0 loaded.");
        }

        private void OnConfigChanged(object sender, EventArgs e)
        {
            RefreshOpenPanels();
        }

        private static void RefreshOpenPanels()
        {
            foreach (TradingPlayerPanel panel in Resources.FindObjectsOfTypeAll<TradingPlayerPanel>())
            {
                if (panel != null && panel.gameObject.activeInHierarchy)
                    TradingPlayerPanelSetPatch.Compact(panel);
            }
        }
    }
}
