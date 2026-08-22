using UnityEngine;
using UnityEngine.UI;

namespace GuardLighthouse.Phase1
{
    public sealed class Phase1TestHud : MonoBehaviour
    {
        [SerializeField] private Text goldText;
        [SerializeField] private Text seedText;

        public void Configure(Text goldLabel, Text seedLabel)
        {
            goldText = goldLabel;
            seedText = seedLabel;
        }

        private void Update()
        {
            if (goldText != null)
            {
                goldText.text = "GOLD  $" + Phase1EconomyBridge.CurrentGold;
            }
            if (seedText != null && RunContext.Instance != null)
            {
                seedText.text = "SEED  " + RunContext.Instance.RunSeed;
            }
        }
    }
}
