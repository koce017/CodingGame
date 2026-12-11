using UnityEngine;
using Kostic017.Pigeon;
using Kostic017.Pigeon.Symbols;
using System.Collections.Generic;

public class ExecutorInMazeLevel : Executor
{
    public GameObject robotPrefab;
    public LevelLoader levelLoader;

    private readonly Dictionary<string, object> globals = new();

    internal override void Run()
    {
        base.Run();
        var go = Instantiate(robotPrefab, levelLoader.GetTilePosition(levelLoader.Maze.Spawn.y, levelLoader.Maze.Spawn.x, 1f), Quaternion.identity);
        var robot = go.GetComponent<RobotInMazeLevel>();
        robot.SetPosition(levelLoader.Maze.Spawn.y, levelLoader.Maze.Spawn.x);
        StartExecution(robot);
    }

    internal override void Stop()
    {
        base.Stop();
        globals.Clear();
        Destroy(FindAnyObjectByType<RobotInMazeLevel>().gameObject);
    }

    internal void StartExecution(RobotInMazeLevel robot)
    {
        var b = new BuiltinBag();

        b.RegisterVariable(PigeonType.Int, "START_ROW", true, robot.Row);
        b.RegisterVariable(PigeonType.Int, "START_COL", true, robot.Col);
        
        b.RegisterVariable(PigeonType.Int, "EXIT_COL", true, levelLoader.Maze.Exit.x);
        b.RegisterVariable(PigeonType.Int, "EXIT_ROW", true, levelLoader.Maze.Exit.y);

        b.RegisterVariable(PigeonType.Int, "LEVEL_WIDTH", true, levelLoader.Maze.W);
        b.RegisterVariable(PigeonType.Int, "LEVEL_HEIGHT", true, levelLoader.Maze.H);

        b.RegisterFunction(PigeonType.Void, "move_up", robot.MoveUp);
        b.RegisterFunction(PigeonType.Void, "move_down", robot.MoveDown);
        b.RegisterFunction(PigeonType.Void, "move_left", robot.MoveLeft);
        b.RegisterFunction(PigeonType.Void, "move_right", robot.MoveRight);

        b.RegisterFunction(PigeonType.String, "get_tile", levelLoader.Maze.GetTile, PigeonType.Int, PigeonType.Int);

        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.Int);
        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.Float);
        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.String);
        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.Bool);

        Execute(new Interpreter(codeEditor.Code, b));
    }
}
