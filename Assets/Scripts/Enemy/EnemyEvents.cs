using System;
using Enemy.UtilityAI;
using UnityEngine;

public static class EnemyEvents
{
    public static Action OnEnemySpawned;
    public static Action OnEnemyDied;
    public static Action OnWaveCleared;
    public static Action<UtilitySystemBrain> OnEnemySelected;
    public static Action OnBrainUpdated;
}
