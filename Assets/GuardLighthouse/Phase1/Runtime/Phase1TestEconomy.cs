using UnityEngine;

namespace GuardLighthouse.Phase1
{
    public sealed class Phase1TestEconomy : MonoBehaviour
    {
        public static Phase1TestEconomy Instance { get; private set; }

        [SerializeField, Min(0)] private int startingGold = 1000;

        public int CurrentGold { get; private set; }

        private void Awake()
        {
            Instance = this;
            CurrentGold = startingGold;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Configure(int gold)
        {
            startingGold = Mathf.Max(0, gold);
            CurrentGold = startingGold;
        }

        public bool TrySpendGold(int amount)
        {
            amount = Mathf.Max(0, amount);
            if (CurrentGold < amount)
            {
                return false;
            }

            CurrentGold -= amount;
            return true;
        }

        public void AddGold(int amount)
        {
            CurrentGold += Mathf.Max(0, amount);
        }
    }
}
