namespace game_world;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GameReplay;

public static class Program
{
    private static void Main()
    {
        var session = new GameSession("world.txt", "interactions.txt");
        ReplayScreen.Run(session);
    }
}

public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract char MapSymbol { get; }
    public abstract string Interact(Player player);
}

public class Player
{
    public int Health { get; private set; }

    public Player()
    {
        Health = 30;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;
    }

    public void Heal(int amount)
    {
        Health += amount;
        if (Health > 30) Health = 30;
    }
}

public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y) { }
    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}";
    }
}

public class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y) { }
    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        player.Heal(5);
        return $"Костёр восстановил здоровье. Здоровье: {player.Health}";
    }
}

public class Chest : GameObject
{
    private bool _isOpened = false;

    public Chest(int x, int y) : base(x, y) { }
    public override char MapSymbol => _isOpened ? 'c' : 'C';

    public override string Interact(Player player)
    {
        if (!_isOpened)
        {
            _isOpened = true;
            return "Сундук открыт!";
        }
        else
        {
            return "Сундук уже открыт.";
        }
    }
}

public class World
{
    public List<string> MapRows { get; } = new List<string>();
    public List<GameObject> Objects { get; } = new List<GameObject>();
    public int PlayerStartX { get; private set; }
    public int PlayerStartY { get; private set; }
    public Player Player { get; } = new Player();

    public static World Load(string path)
    {
        var world = new World();
        string[] lines = File.ReadAllLines(path);

        for (int y = 1; y < lines.Length; y++)
        {
            string row = lines[y];
            world.MapRows.Add(row);

            for (int x = 0; x < row.Length; x++)
            {
                char c = row[x];
                if (c == 'M') world.Objects.Add(new Monster(x, y - 1));
                else if (c == 'C') world.Objects.Add(new Chest(x, y - 1));
                else if (c == 'F') world.Objects.Add(new Campfire(x, y - 1));
                else if (c == 'P')
                {
                    world.PlayerStartX = x;
                    world.PlayerStartY = y - 1;
                }
            }
        }
        return world;
    }

    public List<string> GetCurrentMap()
    {
        var mapChars = new char[MapRows.Count][];
        for (int i = 0; i < MapRows.Count; i++)
        {
            mapChars[i] = MapRows[i].ToCharArray();
        }

        foreach (var obj in Objects)
        {
            if (obj.Y >= 0 && obj.Y < mapChars.Length && obj.X >= 0 && obj.X < mapChars[obj.Y].Length)
            {
                mapChars[obj.Y][obj.X] = obj.MapSymbol;
            }
        }

        var result = new List<string>();
        foreach (var row in mapChars)
        {
            result.Add(new string(row));
        }
        return result;
    }

    public GameObject FindAt(int x, int y)
    {
        return Objects.FirstOrDefault(o => o.X == x && o.Y == y);
    }
}

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly Player _player;
    private readonly List<(int X, int Y)> _interactions;
    private int _currentStep = 0;
    private ReplayCell? _lastTarget = null;
    private readonly StringBuilder _log = new StringBuilder();

    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);
        _player = _world.Player;
        
        _interactions = new List<(int X, int Y)>();
        string[] lines = File.ReadAllLines(interactionsPath);
        foreach (var line in lines)
        {
            var parts = line.Split('|');
            if (parts.Length == 2)
            {
                int x = int.Parse(parts[0]);
                int y = int.Parse(parts[1]);
                _interactions.Add((x, y));
            }
        }
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetCurrentMap(),
            _player.Health,
            _currentStep,
            _interactions.Count,
            _lastTarget,
            _log.ToString()
        );
    }

    public void Step()
    {
        if (_currentStep >= _interactions.Count) return;

        var target = _interactions[_currentStep];
        _lastTarget = new ReplayCell(target.X, target.Y);
        
        var obj = _world.FindAt(target.X, target.Y);

        string result;
        if (obj != null)
        {
            result = obj.Interact(_player);
        }
        else
        {
            result = "Объект для взаимодействия отсутствует.";
        }

        _log.AppendLine($"Ход {_currentStep + 1} | ({target.X}, {target.Y}) | {result}");

        if (_currentStep + 1 == _interactions.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_player.Health}.");
            File.WriteAllText("game.log", _log.ToString());
        }

        _currentStep++;
    }
}
