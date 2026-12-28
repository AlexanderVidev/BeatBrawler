using System;
using System.Collections.Generic;

internal enum CombatAction { Idle, Attack, Guard }
internal enum OpponentMode { Scripted, MusicOnly, PlayerOnly, Adaptive }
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

    internal ActionPrediction Predict(bool useTransitions, int upcomingBeat)
    {
        var frequencies = new int[3];
        var transitions = new int[3, 3];
        int last = 0, previousBeat = -2, count = 0;
        foreach (var observation in history)
        {
            // The policy's observation boundary is strictly before the current beat.
            if (observation.beat >= upcomingBeat) break;
            int current = (int)observation.action;
            frequencies[current]++;
            if (observation.beat == previousBeat + 1) transitions[last, current]++;
            last = current;
            previousBeat = observation.beat;
            count++;
        }

        double attack = (frequencies[(int)CombatAction.Attack] + 1d) / (count + 3);
        double guard = (frequencies[(int)CombatAction.Guard] + 1d) / (count + 3);
        if (!useTransitions || previousBeat != upcomingBeat - 1) return new ActionPrediction(attack, guard);

        int rowTotal = transitions[last, 0] + transitions[last, 1] + transitions[last, 2];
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
    internal ActionPrediction Predict(int beat, bool transitions) => predictor.Predict(transitions, beat);

    internal OpponentDecision Decide(int beat, double energy, double sectionBias, bool inRange, bool actionAvailable, bool tooClose = false)
    {
        bool readsPlayer = mode == OpponentMode.Adaptive || mode == OpponentMode.PlayerOnly;
        bool readsMusic = mode == OpponentMode.Adaptive || mode == OpponentMode.MusicOnly;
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
            tooClose || state == OpponentState.Defensive ? MoveIntent.Retreat : MoveIntent.Hold;

        if (!actionAvailable)
            return new OpponentDecision(CombatAction.Idle, state, MoveIntent.Hold, 0, prediction, "action locked", aggression);
        if (!inRange || beat < nextAttackBeat)
            return new OpponentDecision(CombatAction.Guard, state, movement, 0, prediction,
                tooClose ? "opening attack distance" : !inRange ? "closing distance" : "attack recovery", aggression);

        double attackChance = Math.Clamp(aggression *
            (difficulty == OpponentDifficulty.Easy ? .65 : difficulty == OpponentDifficulty.Hard ? 1.25 : 1), .03, .95);
        bool attack = mode == OpponentMode.Scripted ? beat % 2 == 0 : random.NextDouble() < attackChance;
        if (attack)
        {
            int recovery = difficulty == OpponentDifficulty.Easy ? 2 :
                difficulty == OpponentDifficulty.Standard ? 1 : 0;
            nextAttackBeat = beat + recovery + 1;
        }
        return new OpponentDecision(attack ? CombatAction.Attack : CombatAction.Guard,
            state, movement, mode == OpponentMode.Scripted ? (attack ? 1 : 0) : attackChance, prediction,
            mode == OpponentMode.Scripted ? "scripted cadence" : "strategy sample", aggression);
    }
}
