using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

if (args.Length == 0) throw new ArgumentException("Pass one or more Phase 3 beat-map JSON paths.");

CheckContact();
CheckFairness();
var tracks = args.OrderBy(path => path, StringComparer.Ordinal).Select(path =>
{
    var map = JsonSerializer.Deserialize<SongData>(File.ReadAllText(path), new JsonSerializerOptions { IncludeFields = true });
    Require(map != null && map.beats?.Count > 0, $"Empty beat map: {path}");
    return (name: Path.GetFileNameWithoutExtension(path), beats: map.beats.Count, context: new SongBeatContext(map));
}).ToArray();

const int firstSeed = 1000;
const int seedsPerScenario = 32;
var matchRows = new List<object>();
var policyProbes = new List<object>();
var predictionRows = new List<object>();
foreach (PlayerProfile profile in Enum.GetValues<PlayerProfile>())
{
    var frequency = new Counters();
    var bigram = new Counters();
    int observations = 0;
    for (int seed = firstSeed; seed < firstSeed + seedsPerScenario; seed++)
    {
        var random = new Random(seed);
        var history = new PlayerActionPredictor();
        for (int beat = 0; beat < 160; beat++)
        {
            var simple = history.Predict(false, beat);
            var adaptive = history.Predict(true, beat);
            var actual = PlayerMove(profile, beat, random);
            frequency.Observe(simple.MostLikely, actual);
            bigram.Observe(adaptive.MostLikely, actual);
            history.Observe(beat, actual);
            observations++;
        }
    }
    predictionRows.Add(new { profile = profile.ToString(), observations, frequencyCorrect = frequency.Correct, bigramCorrect = bigram.Correct });

    var corner = new OpponentPolicy(OpponentMode.Adaptive, OpponentDifficulty.Standard, 42);
    var backedAway = corner.Decide(0, 1, 0, false, true, tooClose: true);
    Require(backedAway.Movement == MoveIntent.Retreat && backedAway.Action == CombatAction.Guard,
        "Opponent tried to move closer from inside its attack reach.");

    foreach (OpponentDifficulty difficulty in Enum.GetValues<OpponentDifficulty>())
    foreach (OpponentMode mode in Enum.GetValues<OpponentMode>())
    {
        var metrics = new MatchMetrics();
        foreach (var track in tracks)
        for (int seed = firstSeed; seed < firstSeed + seedsPerScenario; seed++)
            RunMatch(profile, mode, difficulty, seed, track.beats, track.context, metrics);
        matchRows.Add(metrics.Report(profile, mode, difficulty));
    }
}

foreach (OpponentMode mode in Enum.GetValues<OpponentMode>())
{
    int low = 0, high = 0, spam = 0, idle = 0;
    for (int seed = firstSeed; seed < firstSeed + seedsPerScenario; seed++)
    {
        low += ProbeAttacks(mode, seed, 0.15, -0.10, CombatAction.Guard);
        high += ProbeAttacks(mode, seed, 0.85, 0.10, CombatAction.Guard);
        spam += ProbeAttacks(mode, seed, 0.50, 0, CombatAction.Attack);
        idle += ProbeAttacks(mode, seed, 0.50, 0, CombatAction.Idle);
    }
    policyProbes.Add(new { mode = mode.ToString(), beatsPerCondition = seedsPerScenario * 64,
        lowEnergyAttacks = low, highEnergyAttacks = high, attackSpamAttacks = spam, idlePlayerAttacks = idle });
}

Console.WriteLine(JsonSerializer.Serialize(new
{
    firstSeed, seedsPerScenario, tracks = tracks.Select(track => new { track.name, track.beats }),
    deterministicChecks = "passed", predictions = predictionRows, policyProbes, matches = matchRows
}, new JsonSerializerOptions { WriteIndented = true }));

static int ProbeAttacks(OpponentMode mode, int seed, double energy, double sectionBias, CombatAction observed)
{
    var policy = new OpponentPolicy(mode, OpponentDifficulty.Standard, seed);
    int attacks = 0;
    for (int beat = 0; beat < 80; beat++)
    {
        var result = policy.Decide(beat, energy, sectionBias, true, true);
        if (beat >= 16 && result.Action == CombatAction.Attack) attacks++;
        policy.Observe(beat, observed);
    }
    return attacks;
}

static void CheckContact()
{
    static bool Near(float actual, float expected) => Math.Abs(actual - expected) < 0.001f;
    foreach (float side in new[] { -1f, 1f })
    {
        // Fighters may pass through each other. The arena alone limits travel.
        int facing = (int)side;
        float x = -side;
        for (int step = 1; step <= 4; step++)
        {
            x = HorizontalContact.ClampToArena(x, x + side * .5f, -3f, 3f);
            Require(Near(x, side * (step * .5f - 1f)), "Crossover stopped inside the arena.");
            facing = HorizontalContact.Facing(-x, facing);
            Require(facing == (step <= 2 ? side : -side), "Facing changed early or failed to reverse.");
        }
        Require(Near(HorizontalContact.ClampToArena(x, x - side * .5f, -3f, 3f), side * .5f),
            "Retreat after crossover was blocked.");
        const float inset = 0.10f;
        float limit = side * 3f;
        float stationary = limit + side * inset;
        float inward = stationary - side * 0.04f;
        Require(Near(HorizontalContact.ClampToArena(stationary, stationary, -3f, 3f), stationary),
            "Narrowing the viewport moved an idle fighter.");
        Require(Near(HorizontalContact.ClampToArena(stationary, stationary + side, -3f, 3f), stationary),
            "An out-of-bounds fighter moved farther outward.");
        Require(Near(HorizontalContact.ClampToArena(stationary, inward, -3f, 3f), inward),
            "An out-of-bounds fighter could not return under its own input.");
        Require(Near(HorizontalContact.ClampToArena(0f, side * 4f, -3f, 3f), limit),
            "A fighter walking outward crossed the arena edge.");
    }
    Require(Near(HorizontalContact.InnerExtension(.7f, .4f, 1f), .25f),
        "An offset strike did not cover the crossover gap.");
    Require(Near(HorizontalContact.InnerExtension(-.7f, -.4f, 1f), .25f),
        "Mirroring a strike changed its inward reach.");
    Require(Near(HorizontalContact.InnerExtension(.2f, 0f, 1f), 0f),
        "A strike already covering the center gained extra reach.");
}

static void CheckFairness()
{
    var aggressive = new PlayerActionPredictor();
    var quiet = new PlayerActionPredictor();
    for (int beat = 0; beat < 40; beat++)
    {
        aggressive.Observe(beat, CombatAction.Attack);
        quiet.Observe(beat, CombatAction.Idle);
    }
    Require(aggressive.Predict(true, 40).Attack > 0.80, "Did not learn repeated attacks.");
    Require(quiet.Predict(true, 40).Idle > 0.80, "Idle was not modeled.");
    var before = quiet.Predict(true, 40);
    quiet.Observe(40, CombatAction.Attack);
    quiet.Observe(41, CombatAction.Guard);
    Require(quiet.Predict(true, 40).Idle >= before.Idle - 0.01, "Current or future observation affected prediction.");

    var gaps = new PlayerActionPredictor();
    for (int beat = 0; beat < 20; beat += 2) gaps.Observe(beat, CombatAction.Attack);
    Require(gaps.Predict(true, 19).Attack == gaps.Predict(false, 19).Attack,
        "Skipped beats became bigram transitions.");

    var low = new OpponentPolicy(OpponentMode.MusicOnly, OpponentDifficulty.Standard, 42);
    var high = new OpponentPolicy(OpponentMode.MusicOnly, OpponentDifficulty.Standard, 42);
    Require(high.Decide(0, 1, 0.1, true, true).AttackChance > low.Decide(0, 0, -0.1, true, true).AttackChance,
        "Music context did not change aggression.");

    var spam = new OpponentPolicy(OpponentMode.Adaptive, OpponentDifficulty.Standard, 42);
    var passive = new OpponentPolicy(OpponentMode.Adaptive, OpponentDifficulty.Standard, 42);
    for (int beat = 0; beat < 12; beat++)
    {
        spam.Decide(beat, 0.5, 0, false, true);
        passive.Decide(beat, 0.5, 0, false, true);
        spam.Observe(beat, CombatAction.Attack);
        passive.Observe(beat, CombatAction.Idle);
    }
    var cautious = spam.Decide(12, 0.5, 0, true, true);
    var predictionBeforeFuture = passive.Predict(13, true);
    passive.Observe(13, CombatAction.Attack);
    Require(passive.Predict(13, true).Idle == predictionBeforeFuture.Idle, "Policy accepted a future action.");
    var pressure = passive.Decide(12, 0.5, 0, true, true);
    Require(cautious.State == OpponentState.Defensive && pressure.State == OpponentState.Aggressive &&
        cautious.AttackChance < pressure.AttackChance, "Prior player behavior did not change strategy.");

    foreach (OpponentDifficulty difficulty in Enum.GetValues<OpponentDifficulty>())
    foreach (OpponentMode mode in Enum.GetValues<OpponentMode>())
    {
        var policy = new OpponentPolicy(mode, difficulty, 42);
        var replay = new OpponentPolicy(mode, difficulty, 42);
        int lastAttack = -100;
        int recovery = difficulty == OpponentDifficulty.Easy ? 2 : difficulty == OpponentDifficulty.Standard ? 1 : 0;
        for (int beat = 0; beat < 160; beat++)
        {
            bool ready = beat % 7 != 0, inRange = beat % 13 != 0;
            var decision = policy.Decide(beat, 0.87, 0.1, inRange, ready);
            Require(replay.Decide(beat, 0.87, 0.1, inRange, ready).Action == decision.Action,
                "Same seed and inputs produced different actions.");
            if (!ready) Require(decision.Action == CombatAction.Idle, "Action committed while locked.");
            if (decision.Action == CombatAction.Attack)
            {
                Require(inRange && beat - lastAttack > recovery, "Illegal attack.");
                lastAttack = beat;
            }
            Require(policy.Decide(beat, 1, 0.1, true, true).Action == CombatAction.Idle, "Duplicate action on the same beat.");
            policy.Observe(beat, CombatAction.Idle);
            replay.Observe(beat, CombatAction.Idle);
        }
    }
}

static CombatAction PlayerMove(PlayerProfile profile, int beat, Random random)
{
    double roll = random.NextDouble();
    return profile switch
    {
        PlayerProfile.Pattern => (CombatAction)(beat % 3),
        PlayerProfile.Spam => CombatAction.Attack,
        PlayerProfile.Defensive => roll < 0.75 ? CombatAction.Guard : roll < 0.90 ? CombatAction.Attack : CombatAction.Idle,
        PlayerProfile.Mixed => beat % 16 < 4 ? CombatAction.Attack :
            beat % 16 < 8 ? CombatAction.Guard : (CombatAction)random.Next(3),
        _ => (CombatAction)random.Next(3)
    };
}

static void RunMatch(PlayerProfile profile, OpponentMode mode, OpponentDifficulty difficulty, int seed,
    int beats, SongBeatContext context, MatchMetrics metrics)
{
    // Give every policy the same scripted engagement schedule and independent player stream.
    var playerRandom = new Random(seed);
    var policy = new OpponentPolicy(mode, difficulty, seed + 50000);
    int playerHp = 100, enemyHp = 100, attackStreak = 0;
    for (int beat = 0; beat < beats && playerHp > 0 && enemyHp > 0; beat++)
    {
        var (energy, sectionBias) = context.At(beat);
        bool inRange = beat % 16 >= 3;
        var decision = policy.Decide(beat, energy, sectionBias, inRange, true);
        var player = PlayerMove(profile, beat, playerRandom);
        int playerDamage = inRange && decision.Action == CombatAction.Attack ? player == CombatAction.Guard ? 2 : 10 : 0;
        int enemyDamage = inRange && player == CombatAction.Attack ? decision.Action == CombatAction.Guard ? 2 : 10 : 0;
        playerHp -= playerDamage;
        enemyHp -= enemyDamage;
        metrics.Beat(decision.Action, energy, attackStreak >= 3 && player == CombatAction.Attack && inRange);
        attackStreak = player == CombatAction.Attack ? attackStreak + 1 : 0;
        policy.Observe(beat, player);
    }

    metrics.End(Math.Max(0, enemyHp).CompareTo(Math.Max(0, playerHp)));
}

static void Require(bool check, string message)
{
    if (!check) throw new InvalidOperationException(message);
}

enum PlayerProfile { Pattern, Spam, Defensive, Mixed, Random }

sealed class Counters
{
    public int Correct { get; private set; }
    public void Observe(CombatAction prediction, CombatAction actual)
    {
        if (prediction == actual) Correct++;
    }
}

sealed class MatchMetrics
{
    private readonly int[] actions = new int[3];
    private int wins, losses, draws, highBeats, highAttacks, lowBeats, lowAttacks, repeatedAttacks, guardedRepeats;

    public void Beat(CombatAction action, double energy, bool repeatedAttack)
    {
        actions[(int)action]++;
        if (energy >= 0.65)
        {
            highBeats++;
            if (action == CombatAction.Attack) highAttacks++;
        }
        if (energy <= 0.35)
        {
            lowBeats++;
            if (action == CombatAction.Attack) lowAttacks++;
        }
        if (repeatedAttack)
        {
            repeatedAttacks++;
            if (action == CombatAction.Guard) guardedRepeats++;
        }
    }

    public void End(int outcome)
    {
        if (outcome > 0) wins++;
        else if (outcome < 0) losses++;
        else draws++;
    }

    public object Report(PlayerProfile profile, OpponentMode mode, OpponentDifficulty difficulty) => new
    {
        profile = profile.ToString(), mode = mode.ToString(), difficulty = difficulty.ToString(),
        wins, losses, draws,
        idle = actions[(int)CombatAction.Idle], attack = actions[(int)CombatAction.Attack], guard = actions[(int)CombatAction.Guard],
        actionDiversity = actions.Count(count => count > 0),
        actionEntropyBits = Math.Round(actions.Where(count => count > 0).Sum(count =>
        {
            double fraction = count / (double)actions.Sum();
            return -fraction * Math.Log2(fraction);
        }), 4),
        highBeats, highAttacks, lowBeats, lowAttacks, repeatedAttacks, guardedRepeats
    };
}
