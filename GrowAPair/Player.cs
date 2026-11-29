using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

namespace GrowAPair;

public class Player
{
    protected readonly AnimatedSprite _sprite;

    public Vector2 Position { get; set; }
    public float Speed { get; set; }
    public int AuraScore { get; set; }

    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, (int)_sprite.Width, (int)_sprite.Height);

    public Vector2 Feet => new Vector2(Position.X + _sprite.Width / 2f, Position.Y + _sprite.Height - 1);

    public Player(TextureAtlas atlas, Vector2 position, float scale = 4f, float speed = 200f)
    {
        _sprite = atlas.CreateAnimatedSprite("farmer-idle");
        _sprite.Scale = new Vector2(scale, scale);

        Position = position;
        Speed = speed;
    }

    public virtual void Update(GameTime gameTime)
    {
        _sprite.Update(gameTime);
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
        _sprite.Effects = SpriteEffects.FlipHorizontally;
        Move(-Vector2.UnitX, gameTime);
    }

    public void MoveRight(GameTime gameTime)
    {
        _sprite.Effects = SpriteEffects.None;
        Move(Vector2.UnitX, gameTime);
    }

    protected virtual void Move(Vector2 direction, GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position += direction * Speed * dt;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, Position);
    }
}
