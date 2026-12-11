using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log = new StringBuilder();
    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(World world, string interactionsPath)
    {
        _world = world;
        _targets = LoadTargets(interactionsPath);
    }

    private static List<ReplayCell> LoadTargets(string path)
    {
        List<ReplayCell> targets = new List<ReplayCell>();

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');
            targets.Add(new ReplayCell(int.Parse(parts[0]), int.Parse(parts[1])));
        }

        return targets;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(_world.GetMapRows(), _world.Player.Health,
            _completedSteps, _targets.Count, _lastTarget, _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];
        GameObject? gameObject = _world.FindAt(target.X, target.Y);
        string result = gameObject == null
            ? "Объект для взаимодействия отсутствует."
            : gameObject.Interact(_world.Player);

        _lastTarget = target;
        _completedSteps++;
        _log.AppendGameEvent(_completedSteps, target, result);

        if (_completedSteps == _targets.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
            File.WriteAllText("game.log", _log.ToString());
        }
    }
}
