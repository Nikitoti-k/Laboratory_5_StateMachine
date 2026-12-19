using Godot;

/// <summary>
/// Состояние возврата на маршрут (уровень тревоги Patrol).
/// Сущность идёт к ближайшей точке патруля; по достижении — в Patrol.
/// Если по пути снова видит цель — в Suspicious.
/// </summary>
public partial class ReturnState : State
{
    public ReturnState(Guard guard, StateMachine stateMachine) : base(guard, stateMachine) { }

    public override void Enter()
    {
        // Идём к ближайшей точке маршрута, а не к текущей по индексу —
        // иначе после погони можно пробежать полкарты.
        Guard.Movement.SetNearestPatrolIndex();
        // Возврат сбрасывает тревогу: серый цвет + уровень Patrol.
        Guard.Alert.SetLevel(Guard.Alert.PatrolLevel);
        Guard.SetMeshColor(new Color(0.55f, 0.55f, 0.55f));
    }

    public override void Process(double delta)
    {
        // По пути замечает цель — снова подозревает.
        if (Guard.Vision.IsTargetInDetectionRange())
        {
            StateMachine.ChangeState(new SuspiciousState(Guard, StateMachine));
            return;
        }

        bool arrived = Guard.Movement.MoveAlongPatrol(Guard.Movement.ReturnSpeed, delta);
        if (arrived)
        {
            StateMachine.ChangeState(new PatrolState(Guard, StateMachine));
        }
    }

    public override void Exit()
    {
    }
}