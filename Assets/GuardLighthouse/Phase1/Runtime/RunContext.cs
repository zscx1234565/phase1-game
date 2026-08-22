using System;
using System.Collections.Generic;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    [DefaultExecutionOrder(-900)]
    public sealed class RunContext : MonoBehaviour
    {
        public static RunContext Instance { get; private set; }

        [SerializeField] private ProfessionData startingProfession;
        [SerializeField] private bool useFixedSeed = true;
        [SerializeField] private int fixedSeed = 20260811;

        private System.Random evolutionRandom;
        private System.Random waveRandom;
        private System.Random eventRandom;

        public ProfessionData StartingProfession { get { return startingProfession; } }
        public bool UseFixedSeed { get { return useFixedSeed; } }
        public int RunSeed { get; private set; }
        public System.Random WaveRandom { get { EnsureRandomStreams(); return waveRandom; } }
        public System.Random EventRandom { get { EnsureRandomStreams(); return eventRandom; } }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject);
                }
                return;
            }

            Instance = this;
            ResetRandomStreams();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Configure(ProfessionData profession, bool fixedSeedEnabled, int seed)
        {
            startingProfession = profession;
            useFixedSeed = fixedSeedEnabled;
            fixedSeed = seed;
            ResetRandomStreams();
        }

        public List<TowerData> DrawEvolutionCandidates(IReadOnlyList<TowerData> pool, int count)
        {
            EnsureRandomStreams();
            List<TowerData> candidates = new List<TowerData>();
            if (pool == null || count <= 0)
            {
                return candidates;
            }

            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null && !candidates.Contains(pool[i]))
                {
                    candidates.Add(pool[i]);
                }
            }

            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int swapIndex = evolutionRandom.Next(0, i + 1);
                TowerData temp = candidates[i];
                candidates[i] = candidates[swapIndex];
                candidates[swapIndex] = temp;
            }

            if (candidates.Count > count)
            {
                candidates.RemoveRange(count, candidates.Count - count);
            }

            return candidates;
        }

        private void EnsureRandomStreams()
        {
            if (evolutionRandom == null)
            {
                ResetRandomStreams();
            }
        }

        private void ResetRandomStreams()
        {
            RunSeed = useFixedSeed ? fixedSeed : Environment.TickCount;
            evolutionRandom = new System.Random(CombineSeed(RunSeed, 101));
            waveRandom = new System.Random(CombineSeed(RunSeed, 211));
            eventRandom = new System.Random(CombineSeed(RunSeed, 307));
        }

        private static int CombineSeed(int seed, int stream)
        {
            unchecked
            {
                return (seed * 397) ^ stream;
            }
        }
    }
}
