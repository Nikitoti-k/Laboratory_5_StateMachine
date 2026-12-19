using Godot;

/// <summary>
/// Машина состояний (контекст паттерна State). Хранит текущее состояние,
/// делегирует ему Enter / Process / Exit и принимает запросы на переход
/// от самих состояний через ChangeState.
/// </summary>
[GlobalClass]
public partial class StateMachine : Node
{
    /// <summary>Текущее активное состояние.</summary>
    public State CurrentState { get; private set; }

    /// <summary>Сигнал: состояние изменилось (передаётся имя класса).</summary>
    [Signal]
    public delegate void OnStateChangedEventHandler(string stateName);

    /// <summary>
    /// Переключает машину на новое состояние: Exit старого → Enter нового.
    /// Вызывается из State.Process при выполнении условия перехода.
    /// </summary>
    public void ChangeState(State newState)
    {
        if (newState == null)
        {
            return;
        }
        // Порядок важен: сначала корректно выходим из старого состояния,
        // только потом входим в новое.
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
        EmitSignal(SignalName.OnStateChanged, newState.GetType().Name);
    }

    public override void _Process(double delta)
    {
        CurrentState?.Process(delta);
    }
}