using Godot;

/// <summary>
/// Тестовый игрок: движение по плоскости через Input Map
/// (move_left / move_right / move_forward / move_back).
/// </summary>
public partial class Player : CharacterBody3D
{
    [Export] public float MoveSpeed { get; set; } = 5.0f;
    [Export] public float Gravity { get; set; } = 9.8f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        // GetVector возвращает (X, Y) — маппим Y в ось Z мира.
        Vector3 direction = new Vector3(input.X, 0.0f, input.Y);

        float verticalVelocity = Velocity.Y;
        if (!IsOnFloor())
        {
            verticalVelocity -= Gravity * (float)delta;
        }

        Velocity = new Vector3(direction.X * MoveSpeed, verticalVelocity, direction.Z * MoveSpeed);
        MoveAndSlide();
    }
}