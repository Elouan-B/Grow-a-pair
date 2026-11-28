using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GrowAPair;

public class Player
{
    private readonly Texture2D _pixel;

    public Vector2 Position { get; set; }
    public int Size { get; set; }
    public float Speed { get; set; }
    public Color Color { get; set; } = Color.White;

    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

    public Player(GraphicsDevice graphicsDevice, Vector2 position, int size = 32, float speed = 200f)
    {
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        Position = position;
        Size = size;
        Speed = speed;
    }

    public void MoveUp(GameTime gameTime)
    {
        Move(-Vector2.UnitY, gameTime);
    }

    public void MoveDown(GameTime gameTime)
    {
        Move(Vector2.UnitY, gameTime);
    }

    public void MoveLeft(GameTime gameTime)
    {
        Move(-Vector2.UnitX, gameTime);
    }

    public void MoveRight(GameTime gameTime)
    {
        Move(Vector2.UnitX, gameTime);
    }

    private void Move(Vector2 direction, GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position += direction * Speed * dt;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_pixel, Bounds, Color);
    }
}
