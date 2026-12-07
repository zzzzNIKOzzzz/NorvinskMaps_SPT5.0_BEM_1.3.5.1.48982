using EFT.UI;
using NorvinskMaps.Patches;
using NorvinskMaps.Utils;
using UnityEngine;

namespace NorvinskMaps.UI
{
    public class BattleUIScreenWatcher : MonoBehaviour
    {
        private float _timer = 0f;
        private const float CheckInterval = 0.3f;

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _timer = CheckInterval;

            try
            {
                if (!GameUtils.IsInRaid()) return;

                // Если BattleUIScreen ещё не найден — ищем
                if (BattleUIScreenShowPatch.LastBattleUI == null)
                {
                    var battleUI = Object.FindObjectOfType<EftBattleUIScreen>();
                    if (battleUI != null)
                    {
                        NorvinskMapsPlugin.Log.LogInfo("[Watcher] BattleUIScreen found — attaching peek + warmup");
                        BattleUIScreenShowPatch.TrySetLastBattleUI(battleUI);
                    }
                }
            }
            catch (System.Exception e)
            {
                NorvinskMapsPlugin.Log.LogWarning($"[Watcher] {e.Message}");
            }
        }
    }
}