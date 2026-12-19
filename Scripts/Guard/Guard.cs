using Godot;

/// <summary>
/// Сущность-охранник. Связывает компоненты (зрение, движение, тревога)
/// с машиной состояний и визуальной обратной связью. Сама логика поведения
/// инкапсулирована в классах состояний — Guard только предоставляет им доступ
/// к компонентам и обновляет визуал.
/// </summary>
public partial class Guard : CharacterBody3D
{
    /// <summary>Сколько секунд цель должна продержаться в радиусе, чтобы перейти в Chase.</summary>
    [Export] public float SuspicionTime { get; set; } = 2.0f;

    /// <summary>Сколько секунд цель может отсутствовать в радиусе удержания, чтобы уйти в Search.</summary>
    [Export] public float LoseTargetTime { get; set; } = 3.0f;

    /// <summary>Сколько секунд длится поиск перед возвратом на маршрут.</summary>
    [Export] public float SearchDuration { get; set; } = 5.0f;

    /// <summary>Задержка перед перезагрузкой сцены после поимки игрока.</summary>
    [Export] public float CatchDelay { get; set; } = 0.3f;

    /// <summary>
    /// Цель слежения (обычно игрок). Задаётся на инстансе Guard в сцене уровня,
    /// т.к. цель — часть уровня, а не самой сущности. В _Ready() передаётся
    /// в VisionComponent.
    /// </summary>
    [Export] public Node3D Target { get; set; }

    /// <summary>
    /// Точки маршрута патрулирования. Задаются на инстансе Guard в сцене уровня,
    /// т.к. точки — часть уровня, а не самой сущности. В _Ready() передаются
    /// в MovementComponent.
    /// </summary>
    [Export] public Godot.Collections.Array<Node3D> PatrolPoints { get; set; } = new Godot.Collections.Array<Node3D>();

    /// <summary>Компонент зрения (радиусы обнаружения и удержания цели).</summary>
    public VisionComponent Vision { get; private set; }

    /// <summary>Компонент движения (скорости, маршрут патрулирования).</summary>
    public MovementComponent Movement { get; private set; }

    /// <summary>Компонент уровня тревоги (числовые уровни + сигнал).</summary>
    public AlertComponent Alert { get; private set; }

    /// <summary>Машина состояний, управляющая поведением.</summary>
    public StateMachine StateMachine { get; private set; }

    private MeshInstance3D _mesh;
    private Label3D _label;
    private Area3D _catchArea;
    private bool _playerCaught;

    public override void _Ready()
    {
        Vision = GetNode<VisionComponent>("VisionComponent");
        Movement = GetNode<MovementComponent>("MovementComponent");
        Alert = GetNode<AlertComponent>("AlertComponent");
        StateMachine = GetNode<StateMachine>("StateMachine");
        _mesh = GetNode<MeshInstance3D>("MeshInstance3D");
        _label = GetNode<Label3D>("Label3D");
        _catchArea = GetNode<Area3D>("CatchArea");

        // Передаём цель и маршрут патруля в компоненты. Оба приходят
        // из инстанса Guard в сцене уровня (TestLevel.tscn).
        Vision.Target = Target;
        Movement.PatrolPoints = PatrolPoints;

        // Имя состояния в Label3D обновляем по сигналу FSM.
        StateMachine.OnStateChanged += OnStateChanged;

        // Зона поимки — Area3D вокруг охранника; срабатывает на вход Player.
        _catchArea.BodyEntered += OnCatchAreaBodyEntered;

        // Стартовое состояние: патрулирование (FSM сама не выбирает состояние).
        StateMachine.ChangeState(new PatrolState(this, StateMachine));
    }

    private void OnStateChanged(string stateName)
    {
        _label.Text = stateName;
    }

    /// <summary>
    /// Обработчик поимки игрока. Отключает зону, ждёт CatchDelay и перезагружает сцену.
    /// </summary>
    private async void OnCatchAreaBodyEntered(Node3D body)
    {
        // Защита от повторного срабатывания и от касания не-игрока.
        if (_playerCaught || body is not Player)
        {
            return;
        }
        _playerCaught = true;
        // SetDeferred — чтобы не менять состояние физики внутри сигнала физики.
        _catchArea.SetDeferred(Area3D.PropertyName.Monitoring, false);
        _label.Text = "Caught!";
        await ToSignal(GetTree().CreateTimer(CatchDelay), SceneTreeTimer.SignalName.Timeout);
        GetTree().ReloadCurrentScene();
    }

    /// <summary>
    /// Устанавливает цвет меша охранника (визуальная обратная связь по состоянию).
    /// </summary>
    public void SetMeshColor(Color color)
    {
        StandardMaterial3D material = _mesh.GetActiveMaterial(0) as StandardMaterial3D;
        if (material == null)
        {
            material = new StandardMaterial3D();
        }
        else
        {
            // Duplicate — чтобы не изменить общий материал, если он используется
            // на других мешах (иначе цвет «потечёт» на весь уровень).
            material = material.Duplicate() as StandardMaterial3D;
        }
        material.AlbedoColor = color;
        _mesh.SetSurfaceOverrideMaterial(0, material);
    }
}