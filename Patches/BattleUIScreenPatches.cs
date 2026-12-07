using System;
using NorvinskMaps.Utils;
using EFT.UI;

namespace NorvinskMaps.Patches
{
    internal static class BattleUIScreenShowPatch
    {
        public static bool IsAttached { get; private set; }
        public static EftBattleUIScreen LastBattleUI { get; private set; }

        internal static void TrySetLastBattleUI(EftBattleUIScreen ui)
        {
            if (ui == null) return;

            LastBattleUI = ui;

            if (!GameUtils.ShouldShowMapInRaid())
            {
                IsAttached = false;
                return;
            }

            try
            {
                NorvinskMapsPlugin.Instance?.TryAttachToBattleUIScreen(ui);
                IsAttached = true;

                try
                {
                    NorvinskMapsPlugin.Instance?.Map?.WarmupForCurrentRaid();
                }
                catch (Exception e)
                {
                    NorvinskMapsPlugin.Log.LogWarning($"[BattleUIScreenShowPatch] Warmup: {e.Message}");
                }
            }
            catch (Exception e)
            {
                NorvinskMapsPlugin.Log.LogError($"[BattleUIScreenShowPatch] {e.Message}\n{e.StackTrace}");
            }
        }
    }
}