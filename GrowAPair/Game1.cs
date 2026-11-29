using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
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
    private TextureAtlas _planterAtlas;
    private TextureAtlas _farmerAtlas;
    private TextureAtlas _plantAtlas;
    private bool _isGameOver;
    private Song _music;
    private SoundEffect _collectSound;
    private SoundEffect _destroyedSound;
    private SoundEffect _loseSound;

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

        _planterAtlas = TextureAtlas.FromFile(Content, "sprites/Farmer1_atlas.xml");
        _farmerAtlas = TextureAtlas.FromFile(Content, "sprites/Farmer2_atlas.xml");
        _plantAtlas = TextureAtlas.FromFile(Content, "sprites/plant_atlas.xml");
        _slimeAtlas = TextureAtlas.FromFile(Content, "sprites/slime_atlas.xml");

        _font = Content.Load<SpriteFont>("fonts/Power");

        _music = Content.Load<Song>("audio/aura_music");
        _collectSound = Content.Load<SoundEffect>("audio/collect");
        _destroyedSound = Content.Load<SoundEffect>("audio/destroyed");
        _loseSound = Content.Load<SoundEffect>("audio/lose");
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.5f;

        _map = new Tilemap(_plantAtlas, 15, 10, 4f);

        _graphics.PreferredBackBufferWidth = (int)(_map.Columns * _map.TileWidth);
        _graphics.PreferredBackBufferHeight = (int)(_map.Rows * _map.TileHeight);
        _graphics.ApplyChanges();

        ResetGame();
    }

    private void ResetGame()
    {
        _map = new Tilemap(_plantAtlas, 15, 10, 4f);
        _slimes.Clear();
        _slimeSpawnTimer = 0f;
        _isGameOver = false;

        player1 = new Player(_planterAtlas, new Vector2(100, 100), 4f);
        Vector2 player2Spawn = new Vector2(
            _graphics.PreferredBackBufferWidth - 100 - 80,
            _graphics.PreferredBackBufferHeight - 100 - 80);
        player2 = new AnimatedPlayer(_farmerAtlas, player2Spawn, 4f);

        MediaPlayer.Play(_music);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        KeyboardState keyboard = Keyboard.GetState();

        if (_isGameOver)
        {
            if (keyboard.IsKeyDown(Keys.R) || keyboard.IsKeyDown(Keys.Enter))
                ResetGame();

            base.Update(gameTime);
            return;
        }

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
        int harvested = _map.HarvestAt(player2.Feet);
        if (harvested > 0)
        {
            player2.AuraScore += harvested;
            _collectSound.Play();
        }
        _map.Update(gameTime);

        UpdateSlimes(gameTime);
        CheckCollisions();
        base.Update(gameTime);
    }

    private void CheckCollisions()
    {
        Rectangle planter = player1.Bounds;
        Rectangle cutter = player2.Bounds;

        if (cutter.Intersects(planter))
        {
            TriggerGameOver();
            return;
        }

        for (int i = _slimes.Count - 1; i >= 0; i--)
        {
            Rectangle slime = _slimes[i].Bounds;

            if (slime.Intersects(planter))
            {
                TriggerGameOver();
                return;
            }

            if (slime.Intersects(cutter))
            {
                _slimes.RemoveAt(i);
                _destroyedSound.Play();
            }
        }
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
        if (_isGameOver)
            DrawGameOver();
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void TriggerGameOver()
    {
        _isGameOver = true;
        MediaPlayer.Stop();
        _loseSound.Play();
    }

    private void DrawGameOver()
    {
        Vector2 screenCenter = new Vector2(
            _graphics.PreferredBackBufferWidth / 2f,
            _graphics.PreferredBackBufferHeight / 2f);

        string[] lines =
        {
            "GAME OV3R",
            "xXAuraXx: " + player2.AuraScore,
            "Press R to restart",
        };

        float lineHeight = _font.LineSpacing * 1.2f;
        float startY = screenCenter.Y - lineHeight * lines.Length / 2f;

        for (int i = 0; i < lines.Length; i++)
        {
            Vector2 size = _font.MeasureString(lines[i]);
            Vector2 position = new Vector2(screenCenter.X - size.X / 2f, startY + i * lineHeight);
            _spriteBatch.DrawString(_font, lines[i], position + new Vector2(2, 2), Color.Black);
            _spriteBatch.DrawString(_font, lines[i], position, Color.LightCoral);
        }
    }
}
