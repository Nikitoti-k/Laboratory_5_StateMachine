using Godot;

/// <summary>
/// Абстрактный базовый класс состояния в машине состояний (паттерн State).
/// Каждое конкретное состояние реализует Enter / Process / Exit и само
/// инициирует переход, вызывая StateMachine.ChangeState.
/// </summary>
public abstract partial class State : RefCounted
{
    /// <summary>Сущность, которой управляет состояние.</summary>
    protected Guard Guard { get; private set; }

    /// <summary>Машина состояний, через которую выполняется переход.</summary>
    protected StateMachine StateMachine { get; private set; }

    protected State(Guard guard, StateMachine stateMachine)
    {
        Guard = guard;
        StateMachine = stateMachine;
    }

    /// <summary>Вызывается при входе в состояние: инициализация, визуал.</summary>
    public abstract void Enter();

    /// <summary>Вызывается каждый кадр: логика состояния и проверка перехода.</summary>
    public abstract void Process(double delta);

    /// <summary>Вызывается при выходе из состояния: сброс временных данных.</summary>
    public abstract void Exit();
}