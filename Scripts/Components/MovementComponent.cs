using Godot;
using System;

/// <summary>
/// Компонент движения сущности. Отвечает за перемещение CharacterBody3D
/// к точке, обход маршрута патрулирования и гравитацию.
/// </summary>
[GlobalClass]
public partial class MovementComponent : Node
{
    [Export] public float PatrolSpeed { get; set; } = 2.0f;
    [Export] public float ChaseSpeed { get; set; } = 5.0f;
    [Export] public float SearchSpeed { get; set; } = 3.0f;
    [Export] public float ReturnSpeed { get; set; } = 3.0f;
    [Export] public float Gravity { get; set; } = 9.8f;

    /// <summary>Расстояние, при котором считается, что цель достигнута.</summary>
    [Export] public float ArrivalThreshold { get; set; } = 0.5f;

    /// <summary>
    /// Точки маршрута патрулирования (обходятся по кругу).
    /// Не экспортируется: заполняется из Guard.PatrolPoints в Guard._Ready(),
    /// т.к. точки живут в сцене уровня, а не в сцене сущности.
    /// </summary>
    public Godot.Collections.Array<Node3D> PatrolPoints { get; set; } = new Godot.Collections.Array<Node3D>();

    private CharacterBody3D _body;
    private int _currentPatrolIndex = 0;

    public override void _Ready()
    {
        // Компонент — дочерний узел сущности, чьё тело двигаем.
        _body = GetParent<CharacterBody3D>();
    }

    /// <summary>Возвращает позицию текущей точки патруля.</summary>
    public Vector3 GetCurrentPatrolPoint()
    {
        if (PatrolPoints.Count == 0)
        {
            return _body.GlobalPosition;
        }
        return PatrolPoints[_currentPatrolIndex].GlobalPosition;
    }

    /// <summary>Переключает индекс на следующую точку маршрута (циклично).</summary>
    public void AdvancePatrolIndex()
    {
        if (PatrolPoints.Count == 0)
        {
            return;
        }
        _currentPatrolIndex = (_currentPatrolIndex + 1) % PatrolPoints.Count;
    }

    /// <summary>
    /// Устанавливает индекс на ближайшую к сущности точку патруля.
    /// Используется в ReturnState, чтобы не идти к дальней точке.
    /// </summary>
    public void SetNearestPatrolIndex()
    {
        if (PatrolPoints.Count == 0)
        {
            return;
        }
        int nearestIndex = 0;
        float nearestDistance = _body.GlobalPosition.DistanceTo(PatrolPoints[0].GlobalPosition);
        for (int i = 1; i < PatrolPoints.Count; i++)
        {
            float distance = _body.GlobalPosition.DistanceTo(PatrolPoints[i].GlobalPosition);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }
        _currentPatrolIndex = nearestIndex;
    }

    /// <summary>
    /// Двигает сущность к targetPosition со скоростью speed.
    /// Возвращает true, когда цель достигнута (в пределах ArrivalThreshold).
    /// </summary>
    public bool MoveTo(Vector3 targetPosition, float speed, double delta)
    {
        Vector3 currentPosition = _body.GlobalPosition;
        Vector3 direction = targetPosition - currentPosition;
        // Движение только в горизонтальной плоскости — высоту держит гравитация.
        direction.Y = 0.0f;
        float distance = direction.Length();

        float verticalVelocity = _body.Velocity.Y;
        if (!_body.IsOnFloor())
        {
            verticalVelocity -= Gravity * (float)delta;
        }

        if (distance <= ArrivalThreshold)
        {
            _body.Velocity = new Vector3(0.0f, verticalVelocity, 0.0f);
            _body.MoveAndSlide();
            return true;
        }

        Vector3 normalizedDirection = direction.Normalized();
        _body.Velocity = new Vector3(normalizedDirection.X * speed, verticalVelocity, normalizedDirection.Z * speed);
        _body.MoveAndSlide();
        return false;
    }

    /// <summary>
    /// Один шаг обхода маршрута: идёт к текущей точке, при достижении
    /// переключает индекс на следующую. Возвращает true при достижении точки.
    /// </summary>
    public bool MoveAlongPatrol(float speed, double delta)
    {
        if (PatrolPoints.Count == 0)
        {
            return true;
        }
        Vector3 target = PatrolPoints[_currentPatrolIndex].GlobalPosition;
        bool arrived = MoveTo(target, speed, delta);
        if (arrived)
        {
            AdvancePatrolIndex();
        }
        return arrived;
    }
}