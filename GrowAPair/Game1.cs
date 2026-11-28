using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GrowAPair;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Player player1;
    private Player player2;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        player1 = new Player(GraphicsDevice, new Vector2(100, 100));
        player2 = new Player(GraphicsDevice, new Vector2(100, 100));
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        KeyboardState keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.Z))
            player1.MoveUp(gameTime);
        if (keyboard.IsKeyDown(Keys.S))
            player1.MoveDown(gameTime);
        if (keyboard.IsKeyDown(Keys.Q))
            player1.MoveLeft(gameTime);
        if (keyboard.IsKeyDown(Keys.D))
            player1.MoveRight(gameTime);        
        if (keyboard.IsKeyDown(Keys.Up))
            player2.MoveUp(gameTime);
        if (keyboard.IsKeyDown(Keys.Down))
            player2.MoveDown(gameTime);
        if (keyboard.IsKeyDown(Keys.Left))
            player2.MoveLeft(gameTime);
        if (keyboard.IsKeyDown(Keys.Right))
            player2.MoveRight(gameTime);


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin();
        player1.Draw(_spriteBatch);
        player2.Draw(_spriteBatch);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
