using Godot;

/// <summary>
/// Состояние патрулирования (уровень тревоги Patrol).
/// Сущность обходит маршрут; переходит в Suspicious при обнаружении цели.
/// </summary>
public partial class PatrolState : State
{
    public PatrolState(Guard guard, StateMachine stateMachine) : base(guard, stateMachine) { }

    public override void Enter()
    {
        // Визуальная обратная связь: зелёный цвет + уровень тревоги Patrol.
        Guard.Alert.SetLevel(Guard.Alert.PatrolLevel);
        Guard.SetMeshColor(new Color(0.2f, 0.8f, 0.2f));
    }

    public override void Process(double delta)
    {
        // Условие перехода: цель в радиусе обнаружения.
        if (Guard.Vision.IsTargetInDetectionRange())
        {
            StateMachine.ChangeState(new SuspiciousState(Guard, StateMachine));
            return;
        }
        Guard.Movement.MoveAlongPatrol(Guard.Movement.PatrolSpeed, delta);
    }

    public override void Exit()
    {
    }
}