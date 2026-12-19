using Godot;

/// <summary>
/// Состояние подозрения (уровень тревоги Suspicious).
/// Сущность стоит и «присматривается»; если цель продержалась в радиусе
/// SuspicionTime — переходит в Chase, если ушла — возвращается в Patrol.
/// </summary>
public partial class SuspiciousState : State
{
    private float _elapsedTime;

    public SuspiciousState(Guard guard, StateMachine stateMachine) : base(guard, stateMachine) { }

    public override void Enter()
    {
        _elapsedTime = 0.0f;
        // Визуальная обратная связь: жёлтый цвет + уровень тревоги Suspicious.
        Guard.Alert.SetLevel(Guard.Alert.SuspiciousLevel);
        Guard.SetMeshColor(new Color(0.95f, 0.9f, 0.2f));
    }

    public override void Process(double delta)
    {
        // Цель ушла из радиуса — сбрасываем подозрение.
        if (!Guard.Vision.IsTargetInDetectionRange())
        {
            StateMachine.ChangeState(new PatrolState(Guard, StateMachine));
            return;
        }

        // Цель продержалась достаточно долго — переходим к преследованию.
        _elapsedTime += (float)delta;
        if (_elapsedTime >= Guard.SuspicionTime)
        {
            StateMachine.ChangeState(new ChaseState(Guard, StateMachine));
        }
    }

    public override void Exit()
    {
    }
}