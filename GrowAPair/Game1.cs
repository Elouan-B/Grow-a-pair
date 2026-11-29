using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Graphics;

namespace GrowAPair;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Player player1;
    private Player player2;
    private Tilemap _map;
    private SpriteFont _font;
    private TextureAtlas _slimeAtlas;
    private readonly List<Slime> _slimes = new();
    private readonly Random _random = new();
    private float _slimeSpawnTimer;
    private const float SlimeSpawnInterval = 3f;
    private const float SlimeScale = 4f;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        TextureAtlas planterAtlas = TextureAtlas.FromFile(Content, "sprites/Farmer1_atlas.xml");
        TextureAtlas farmerAtlas = TextureAtlas.FromFile(Content, "sprites/Farmer2_atlas.xml");
        TextureAtlas plantAtlas = TextureAtlas.FromFile(Content, "sprites/plant_atlas.xml");
        _slimeAtlas = TextureAtlas.FromFile(Content, "sprites/slime_atlas.xml");

        _font = Content.Load<SpriteFont>("fonts/Power");

        _map = new Tilemap(plantAtlas, 15, 10, 4f);

        _graphics.PreferredBackBufferWidth = (int)(_map.Columns * _map.TileWidth);
        _graphics.PreferredBackBufferHeight = (int)(_map.Rows * _map.TileHeight);
        _graphics.ApplyChanges();

        player1 = new Player(planterAtlas, new Vector2(100, 100), 4f);
        Vector2 player2Spawn = new Vector2(
            _graphics.PreferredBackBufferWidth - 100 - 80,
            _graphics.PreferredBackBufferHeight - 100 - 80);
        player2 = new AnimatedPlayer(farmerAtlas, player2Spawn, 4f);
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

        player1.Update(gameTime);
        player2.Update(gameTime);

        _map.PlantAt(player1.Feet);
        player2.AuraScore += _map.HarvestAt(player2.Feet);
        _map.Update(gameTime);

    UpdateSlimes(gameTime);
        base.Update(gameTime);
    }

    private void UpdateSlimes(GameTime gameTime)
    {
        _slimeSpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_slimeSpawnTimer >= SlimeSpawnInterval)
        {
            _slimeSpawnTimer -= SlimeSpawnInterval;
            SpawnSlime();
        }

        Rectangle planter = player1.Bounds;
        Vector2 target = new Vector2(planter.Center.X, planter.Center.Y);
        foreach (Slime slime in _slimes)
            slime.Update(gameTime, target);
    }

    private void SpawnSlime()
    {
        Slime slime = new Slime(_slimeAtlas, Vector2.Zero, SlimeScale);

        float right = _graphics.PreferredBackBufferWidth - slime.Width;
        float bottom = _graphics.PreferredBackBufferHeight - slime.Height;

        int corner = _random.Next(4);

        if (corner == 0)
            slime.Position = new Vector2(0, 0);
        else if (corner == 1)
            slime.Position = new Vector2(right, 0);
        else if (corner == 2)
            slime.Position = new Vector2(0, bottom);
        else
            slime.Position = new Vector2(right, bottom);

        _slimes.Add(slime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _map.Draw(_spriteBatch);
        player1.Draw(_spriteBatch);
        player2.Draw(_spriteBatch);
        foreach (Slime slime in _slimes)
            slime.Draw(_spriteBatch);
        _spriteBatch.DrawString(_font, "Aura: " + player2.AuraScore, new Vector2(10, 10), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
