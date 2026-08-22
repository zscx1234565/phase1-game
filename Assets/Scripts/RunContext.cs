using System;
using System.Collections.Generic;
using UnityEngine;

public enum RunRandomChannel
{
    Evolution,
    Wave,
    Event
}

public class RunContext : MonoBehaviour
{
    public static RunContext Instance { get; private set; }

    [Header("Profession")]
    public ProfessionData startingProfession;

    [Header("Run Seed")]
    [Tooltip("开发阶段建议勾选，便于稳定复现同一局随机结果。")]
    public bool useFixedSeed = true;

    public int fixedSeed = 20260806;

    public ProfessionData ActiveProfession { get; private set; }
    public int CurrentSeed { get; private set; }

    private readonly Dictionary<RunRandomChannel, System.Random> randomStreams =
        new Dictionary<RunRandomChannel, System.Random>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ActiveProfession = startingProfession;

        InitializeSeed();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetProfession(ProfessionData profession)
    {
        ActiveProfession = profession;
    }

    public double NextDouble(RunRandomChannel channel)
    {
        EnsureStream(channel);
        return randomStreams[channel].NextDouble();
    }

    public int NextInt(RunRandomChannel channel, int minInclusive, int maxExclusive)
    {
        EnsureStream(channel);
        return randomStreams[channel].Next(minInclusive, maxExclusive);
    }

    private void InitializeSeed()
    {
        if (useFixedSeed)
        {
            CurrentSeed = fixedSeed;
        }
        else
        {
            unchecked
            {
                CurrentSeed = (int)DateTime.UtcNow.Ticks ^ Environment.TickCount;
            }
        }

        randomStreams.Clear();

        Debug.Log($"[RunContext] Run Seed = {CurrentSeed}");
    }

    private void EnsureStream(RunRandomChannel channel)
    {
        if (randomStreams.ContainsKey(channel))
            return;

        int salt;

        switch (channel)
        {
            case RunRandomChannel.Evolution:
                salt = 0x1F123BB5;
                break;
            case RunRandomChannel.Wave:
                salt = 0x2A51C7D3;
                break;
            case RunRandomChannel.Event:
                salt = 0x13D91A67;
                break;
            default:
                salt = 0x0F0F0F0F;
                break;
        }

        int streamSeed;

        unchecked
        {
            streamSeed = (CurrentSeed * 397) ^ salt;
        }

        randomStreams[channel] = new System.Random(streamSeed);
    }
}
