using Godot;
using Globals;


public partial class Player : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

	[Export] private int _qtdMaxJump =  2;
	private int _qtdJumpeds = 0;

	public override void _Ready()
	{
		GD.Print("Olá, Mundo. Edição!");
		GD.Print("Novo Teste");

	
		if(SteamManager.Instance.IsSteamConnected)
		{	
			//GodotObject Steam = Engine.GetSingleton("Steam");

			string nameSteam = SteamManager.Instance.Steam.Call("getPersonaName").AsString();
			GD.Print($"O nome do meu jogador é {nameSteam} + Sabys");
		}
	
	}


	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;


		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
			
		} 
		else
		{
			_qtdJumpeds = 0;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && _qtdJumpeds < _qtdMaxJump)
		{
			velocity.Y = JumpVelocity;
			_qtdJumpeds++;
		}


		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
