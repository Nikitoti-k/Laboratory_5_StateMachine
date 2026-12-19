using Godot;

/// <summary>
/// Состояние преследования (уровень тревоги Chase).
/// Сущность бежит к последней известной позиции цели; если цель вне
/// LoseTargetRadius дольше LoseTargetTime — переходит в Search.
/// </summary>
public partial class ChaseState : State
{
    private float _loseTime;

    public ChaseState(Guard guard, StateMachine stateMachine) : base(guard, stateMachine) { }

    public override void Enter()
    {
        _loseTime = 0.0f;
        // Визуальная обратная связь: красный цвет + уровень тревоги Chase.
        Guard.Alert.SetLevel(Guard.Alert.ChaseLevel);
        Guard.SetMeshColor(new Color(0.9f, 0.2f, 0.2f));
    }

    public override void Process(double delta)
    {
        // Цель вне расширенного радиуса — копим время потери.
        if (!Guard.Vision.IsTargetWithinLoseRange())
        {
            _loseTime += (float)delta;
            if (_loseTime >= Guard.LoseTargetTime)
            {
                StateMachine.ChangeState(new SearchState(Guard, StateMachine));
                return;
            }
        }
        else
        {
            // Цель снова в радиусе — сбрасываем таймер потери.
            _loseTime = 0.0f;
        }

        Guard.Movement.MoveTo(Guard.Vision.LastKnownTargetPosition, Guard.Movement.ChaseSpeed, delta);
    }

    public override void Exit()
    {
    }
}