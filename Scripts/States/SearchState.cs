using Godot;

/// <summary>
/// Состояние поиска (уровень тревоги Chase).
/// Сущность идёт к последней известной позиции цели и осматривается.
/// Если снова видит цель — переходит в Chase, по истечении SearchDuration —
/// в Return.
/// </summary>
public partial class SearchState : State
{
    private float _searchTime;

    public SearchState(Guard guard, StateMachine stateMachine) : base(guard, stateMachine) { }

    public override void Enter()
    {
        _searchTime = 0.0f;
        // Уровень тревоги остаётся Chase, но цвет — оранжевый, чтобы
        // визуально отличать поиск от активного преследования.
        Guard.Alert.SetLevel(Guard.Alert.ChaseLevel);
        Guard.SetMeshColor(new Color(1.0f, 0.55f, 0.1f));
    }

    public override void Process(double delta)
    {
        // Цель снова в радиусе обнаружения — возвращаемся к преследованию.
        if (Guard.Vision.IsTargetInDetectionRange())
        {
            StateMachine.ChangeState(new ChaseState(Guard, StateMachine));
            return;
        }

        // Истекло время поиска — сдаёмся и возвращаемся на маршрут.
        _searchTime += (float)delta;
        if (_searchTime >= Guard.SearchDuration)
        {
            StateMachine.ChangeState(new ReturnState(Guard, StateMachine));
            return;
        }

        Guard.Movement.MoveTo(Guard.Vision.LastKnownTargetPosition, Guard.Movement.SearchSpeed, delta);
    }

    public override void Exit()
    {
    }
}