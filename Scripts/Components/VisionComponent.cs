using Godot;
using System;

/// <summary>
/// Компонент «зрения» сущности. Определяет, видит ли сущность цель
/// по радиусу, и хранит последнюю известную позицию цели.
/// </summary>
[GlobalClass]
public partial class VisionComponent : Node
{
    [Export] public float DetectionRadius { get; set; } = 10.0f;
    [Export] public float LoseTargetRadius { get; set; } = 15.0f;

    /// <summary>
    /// Цель слежения (обычно игрок). Не экспортируется: цель — часть уровня,
    /// а не сущности, поэтому задаётся на инстансе Guard в Guard.Target
    /// и передаётся сюда в Guard._Ready().
    /// </summary>
    public Node3D Target { get; set; }

    /// <summary>Последняя позиция, где цель была в радиусе обнаружения.</summary>
    public Vector3 LastKnownTargetPosition { get; private set; } = Vector3.Zero;

    public override void _Process(double delta)
    {
        // Обновляем «память» только пока цель реально видна —
        // иначе SearchState пойдёт по устаревшей точке.
        if (IsTargetInDetectionRange())
        {
            LastKnownTargetPosition = Target.GlobalPosition;
        }
    }

    /// <summary>Цель в радиусе обнаружения (DetectionRadius).</summary>
    public bool IsTargetInDetectionRange()
    {
        if (Target == null)
        {
            return false;
        }
        Node3D owner = GetParent<Node3D>();
        float distance = owner.GlobalPosition.DistanceTo(Target.GlobalPosition);
        return distance <= DetectionRadius;
    }

    /// <summary>Цель в расширенном радиусе удержания (LoseTargetRadius).</summary>
    public bool IsTargetWithinLoseRange()
    {
        if (Target == null)
        {
            return false;
        }
        Node3D owner = GetParent<Node3D>();
        float distance = owner.GlobalPosition.DistanceTo(Target.GlobalPosition);
        return distance <= LoseTargetRadius;
    }

    /// <summary>Дистанция до цели; float.MaxValue, если цель не назначена.</summary>
    public float GetDistanceToTarget()
    {
        if (Target == null)
        {
            return float.MaxValue;
        }
        Node3D owner = GetParent<Node3D>();
        return owner.GlobalPosition.DistanceTo(Target.GlobalPosition);
    }
}