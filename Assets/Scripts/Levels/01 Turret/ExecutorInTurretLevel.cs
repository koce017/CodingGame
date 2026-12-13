using Kostic017.Pigeon;
using Kostic017.Pigeon.Symbols;
using UnityEngine;

public class ExecutorInTurretLevel : Executor
{
    private Turret turret;
    private RobotInTurretLevel[] robots;

    private void Awake()
    {
        turret = FindAnyObjectByType<Turret>();
        robots = FindObjectsByType<RobotInTurretLevel>();
        for (int i = 0; i < robots.Length; i++)
            robots[i].SetId(i);
    }

    internal override void Run()
    {
        base.Run();
        StartExecution(turret);
    }

    internal override void Stop()
    {
        base.Stop();
        turret.Reset();
        foreach (var robot in robots)
            robot.Reset();
    }

    internal void StartExecution(Turret turret)
    {
        var b = new BuiltinBag();

        b.RegisterVariable(PigeonType.Int, "ROBOT_COUNT", true, robots.Length);
        b.RegisterVariable(PigeonType.Float, "TURRET_X", true, turret.transform.position.x);
        b.RegisterVariable(PigeonType.Float, "TURRET_Y", true, turret.transform.position.y);
        
        b.RegisterFunction(PigeonType.Void, "shoot", Shoot, PigeonType.Int);
        b.RegisterFunction(PigeonType.Float, "robot_x", RobotX, PigeonType.Int);
        b.RegisterFunction(PigeonType.Float, "robot_y", RobotX, PigeonType.Int);
        
        b.RegisterFunction(PigeonType.Float, "sqrt", Sqrt, PigeonType.Float);

        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.Int);
        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.Float);
        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.String);
        b.RegisterFunction(PigeonType.Void, "print", Print, PigeonType.Bool);

        Execute(new Interpreter(codeEditor.Code, b));
    }

    public object Sqrt(object[] args)
    {
        return Mathf.Sqrt((float)args[0]);
    }

    public object RobotX(object[] args)
    {
        return robots[(int)args[0]].transform.position.x;
    }

    public object RobotY(object[] args)
    {
        return robots[(int)args[0]].transform.position.y;
    }

    public int RobotCount()
    {
        return robots.Length;
    }

    public object Shoot(object[] args)
    {
        turret.AddTarget(robots[(int)args[0]]);
        return null;
    }
}