using System;
using System.Collections.Generic;

internal enum CombatAction { Idle, Attack, Guard }
internal enum OpponentMode { Scripted, MusicOnly, PlayerOnly, Adaptive, BaselineAdaptive }
internal enum OpponentDifficulty { Easy, Standard, Hard }
internal enum OpponentState { Neutral, Aggressive, Defensive }
internal enum MoveIntent { Hold, Approach, Retreat }

internal readonly struct ActionPrediction
{
    internal readonly double Attack;
    internal readonly double Guard;
    internal double Idle => 1 - Attack - Guard;

    internal ActionPrediction(double attack, double guard)
    {
        Attack = attack;
        Guard = guard;
    }

    internal CombatAction MostLikely => Attack >= Guard && Attack > Idle ? CombatAction.Attack :
        Guard > Idle ? CombatAction.Guard : CombatAction.Idle;
}

internal sealed class PlayerActionPredictor
{
    private const int HistoryLimit = 32;
    private readonly Queue<(int beat, CombatAction action)> history = new();
    private int lastBeat = -1;

    internal void Observe(int beat, CombatAction action)
    {
        if (beat <= lastBeat) return;
        if (history.Count == HistoryLimit) history.Dequeue();
        history.Enqueue((beat, action));
        lastBeat = beat;
    }

    internal ActionPrediction Predict(bool useTransitions, int upcomingBeat, bool recent = false)
    {
        var frequencies = new double[3];
        var transitions = new double[3, 3];
        int last = 0, previousBeat = -2;
        double count = 0;
        foreach (var observation in history)
        {
            // The policy's observation boundary is strictly before the current beat.
            if (observation.beat >= upcomingBeat) break;
            int current = (int)observation.action;
            // Relative age keeps predictions stable across missing observations.
            if (recent && count > 0)
            {
                count *= .87;
                for (int i=0; i<3; i++)
                {
                    frequencies[i] *= .87;
                    for (int j=0; j<3; j++) transitions[i,j] *= .87;
                }
            }
            frequencies[current]++;
            if (observation.beat == previousBeat + 1) transitions[last, current]++;
            last = current;
            previousBeat = observation.beat;
            count++;
        }

        double attack = (frequencies[(int)CombatAction.Attack] + 1d) / (count + 3);
        double guard = (frequencies[(int)CombatAction.Guard] + 1d) / (count + 3);
        if (!useTransitions || previousBeat != upcomingBeat - 1) return new ActionPrediction(attack, guard);

        double rowTotal = transitions[last, 0] + transitions[last, 1] + transitions[last, 2];
        const double backoffWeight = 4;
        return new ActionPrediction(
            (transitions[last, (int)CombatAction.Attack] + backoffWeight * attack) / (rowTotal + backoffWeight),
            (transitions[last, (int)CombatAction.Guard] + backoffWeight * guard) / (rowTotal + backoffWeight));
    }
}

internal readonly struct OpponentDecision
{
    internal readonly CombatAction Action;
    internal readonly OpponentState State;
    internal readonly MoveIntent Movement;
    internal readonly double Aggression;
    internal readonly double AttackChance;
    internal readonly ActionPrediction Prediction;
    internal readonly string Reason;

    internal OpponentDecision(CombatAction action, OpponentState state, MoveIntent movement,
        double attackChance, ActionPrediction prediction, string reason, double aggression = 0.5)
    {
        Action = action;
        State = state;
        Movement = movement;
        Aggression = aggression;
        AttackChance = attackChance;
        Prediction = prediction;
        Reason = reason;
    }
}

internal sealed class OpponentPolicy
{
    private readonly OpponentMode mode;
    private readonly OpponentDifficulty difficulty;
    private readonly Random random;
    private readonly PlayerActionPredictor predictor = new();
    private int lastDecisionBeat = -1;
    private int nextAttackBeat;
    private int guards, attacks;
    private bool missed;
    private bool defended;
    private int priorBlock = -10, lastBlock = -10;
    internal void RecordBlock()
    {
        if (lastDecisionBeat < 0 || lastDecisionBeat == lastBlock) return;
        priorBlock = lastBlock;
        lastBlock = lastDecisionBeat;
        defended = true;
    }

    // Schedule an attempt only. The controller must still press in the timing
    // window and choose guard on the beat. Only previous contacts are visible.
    internal bool ExpectPressure(int beat) => mode == OpponentMode.Adaptive &&
        difficulty != OpponentDifficulty.Easy && lastBlock == beat-1 && priorBlock == beat-2;
    internal void RecordStrike(bool connected) => missed = !connected;

    internal OpponentPolicy(OpponentMode mode, OpponentDifficulty difficulty, int seed)
    {
        this.mode = mode;
        this.difficulty = difficulty;
        random = new Random(seed);
    }

    internal void Observe(int beat, CombatAction action)
    {
        if (beat <= lastDecisionBeat) predictor.Observe(beat, action);
    }
    internal ActionPrediction Predict(int beat, bool transitions) => predictor.Predict(transitions, beat, mode == OpponentMode.Adaptive);

    internal OpponentDecision Decide(int beat, double energy, double sectionBias, bool inRange, bool actionAvailable, bool tooClose = false)
    {
        bool adaptive = mode == OpponentMode.Adaptive;
        bool readsPlayer = adaptive || mode == OpponentMode.BaselineAdaptive || mode == OpponentMode.PlayerOnly;
        bool readsMusic = adaptive || mode == OpponentMode.BaselineAdaptive || mode == OpponentMode.MusicOnly;
        int observationBoundary = difficulty == OpponentDifficulty.Easy ? beat - 1 : beat;
        ActionPrediction prediction = readsPlayer ? Predict(observationBoundary, true) :
            new ActionPrediction(1d / 3, 1d / 3);
        if (beat <= lastDecisionBeat)
            return new OpponentDecision(CombatAction.Idle, OpponentState.Neutral, MoveIntent.Hold, 0, prediction, "duplicate beat");

        lastDecisionBeat = beat;
        double adaptation = difficulty == OpponentDifficulty.Easy ? 0.30 :
            difficulty == OpponentDifficulty.Standard ? 0.55 : 0.80;
        double music = readsMusic ? 0.45 * (energy - 0.5) + sectionBias : 0;
        // Guard against expected attacks, and pressure idle opponents. Guard-heavy players invite chip pressure.
        double player = readsPlayer ? adaptation * (0.75 * prediction.Idle + 0.25 * prediction.Guard - prediction.Attack) : 0;
        double aggression = Math.Clamp(0.5 + music + player, 0.08, 0.92);
        var state = aggression >= 0.62 ? OpponentState.Aggressive :
            aggression <= 0.37 ? OpponentState.Defensive : OpponentState.Neutral;
        // Even a defensive opponent closes distance before it can defend or counter in range.
        var movement = !inRange && !tooClose ? MoveIntent.Approach :
            tooClose || (!adaptive && state == OpponentState.Defensive) ? MoveIntent.Retreat : MoveIntent.Hold;

        bool justBlocked = defended;
        defended = false;
        if (!actionAvailable)
            return new OpponentDecision(CombatAction.Idle, state, MoveIntent.Hold, 0, prediction, "action locked", aggression);
        if (!inRange || beat < nextAttackBeat)
            return new OpponentDecision(CombatAction.Guard, state, movement, 0, prediction,
                tooClose ? "opening attack distance" : !inRange ? "closing distance" : "attack recovery", aggression);

        double attackChance = Math.Clamp(aggression *
            (difficulty == OpponentDifficulty.Easy ? .65 : difficulty == OpponentDifficulty.Hard ? 1.25 : 1), .03, .95);
        string reason = mode == OpponentMode.Scripted ? "scripted cadence" : "strategy sample";
        if (adaptive)
        {
            // Count only available in-range decisions, never windup or recovery.
            if (attacks >= 2 || missed)
            {
                attackChance = 0;
                reason = missed ? "reset spacing after miss" : "break attack streak";
                if (missed) movement = MoveIntent.Approach;
            }
            else if (justBlocked && prediction.Attack < .55 && difficulty != OpponentDifficulty.Easy)
            {
                attackChance = difficulty == OpponentDifficulty.Hard ? .95 : .8;
                reason = "counter confirmed block";
            }
            else if (guards >= (difficulty == OpponentDifficulty.Easy ? 5 : 3))
            {
                attackChance = 1;
                reason = "counter after sustained defense";
            }
            else if (prediction.Attack >= .55)
            {
                attackChance *= .55;
                reason = "defend predicted attack";
            }
            else if (prediction.Guard >= .55)
            {
                attackChance = Math.Min(.9,attackChance+.12);
                reason = "pressure repeated guard";
            }
            missed = false;
        }
        bool attack = mode == OpponentMode.Scripted ? beat % 2 == 0 : random.NextDouble() < attackChance;
        if (adaptive)
        {
            attacks = attack ? attacks+1 : 0;
            guards = attack ? 0 : guards+1;
        }
        if (attack)
        {
            int recovery = difficulty == OpponentDifficulty.Easy ? 2 :
                difficulty == OpponentDifficulty.Standard ? 1 : 0;
            nextAttackBeat = beat + recovery + 1;
        }
        return new OpponentDecision(attack ? CombatAction.Attack : CombatAction.Guard,
            state, movement, mode == OpponentMode.Scripted ? (attack ? 1 : 0) : attackChance, prediction,
            reason, aggression);
    }
}
