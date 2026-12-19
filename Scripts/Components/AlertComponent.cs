using Godot;
using System;

/// <summary>
/// Компонент уровня тревоги сущности. Хранит текущий числовой уровень
/// (Patrol/Suspicious/Chase) и уведомляет подписчиков об изменении.
/// </summary>
[GlobalClass]
public partial class AlertComponent : Node
{
    [Export] public int PatrolLevel { get; set; } = 0;
    [Export] public int SuspiciousLevel { get; set; } = 1;
    [Export] public int ChaseLevel { get; set; } = 2;

    /// <summary>Текущий уровень тревоги.</summary>
    public int CurrentLevel { get; private set; } = 0;

    /// <summary>Сигнал: уровень тревоги изменился.</summary>
    [Signal]
    public delegate void OnLevelChangedEventHandler(int newLevel);

    public override void _Ready()
    {
        CurrentLevel = PatrolLevel;
    }

    /// <summary>
    /// Устанавливает новый уровень тревоги. Если уровень не изменился —
    /// сигнал не отправляется (защита от лишних уведомлений).
    /// </summary>
    public void SetLevel(int newLevel)
    {
        if (newLevel == CurrentLevel)
        {
            return;
        }
        CurrentLevel = newLevel;
        EmitSignal(SignalName.OnLevelChanged, newLevel);
    }
}