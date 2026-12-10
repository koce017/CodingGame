using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Turret : MonoBehaviour
{
    public Transform firePoint;

    private float lastShoot;
    private RobotInTurretLevel[] robots;

    private int killedRobots;
    private RobotInTurretLevel currentTarget;
    private readonly Queue<RobotInTurretLevel> targets = new();

    private Executor executor;

    private LineRenderer lineRenderer;

    internal readonly float FireDelay = 1f;

    void Start()
    {
        lastShoot = Time.time;
        lineRenderer = GetComponent<LineRenderer>();
        robots = FindObjectsByType<RobotInTurretLevel>();
        executor = FindAnyObjectByType<ExecutorInTurretLevel>();
    }

    void Update()
    {
        if (!executor.IsRunning)
            return;

        if (killedRobots == robots.Length)
        {
            Success();
            return;
        }

        if (targets.Count == 0 && currentTarget == null)
            return;

        if (currentTarget == null)
            currentTarget = targets.Dequeue();

        if (Time.time - lastShoot > FireDelay)
        {
            Shoot(currentTarget);
            lastShoot = Time.time;
            currentTarget = null;
        }
    }

    private void Shoot(RobotInTurretLevel target)
    {
        ++killedRobots;
        transform.LookAt(target.transform.position);
        lineRenderer.SetPosition(0, firePoint.position);
        lineRenderer.SetPosition(1, new Vector3(target.transform.position.x, firePoint.position.y, target.transform.position.z));
        StartCoroutine(ShootLaser());
        target.gameObject.SetActive(false);
    }

    private IEnumerator ShootLaser()
    {
        lineRenderer.enabled = true;
        yield return new WaitForSeconds(0.1f);
        lineRenderer.enabled = false;
    }

    private void Success()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (SceneManager.sceneCountInBuildSettings > nextSceneIndex)
            SceneManager.LoadScene(nextSceneIndex);
    }

    public void Reset()
    {
        targets.Clear();
        killedRobots = 0;
        gameObject.SetActive(true);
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
        targets.Enqueue(robots[(int)args[0]]);
        return null;
    }
}

