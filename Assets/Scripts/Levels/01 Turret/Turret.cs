using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Turret : MonoBehaviour
{
    [SerializeField] private Transform firePoint;

    private int killedRobots;
    private RobotInTurretLevel[] robots;
    private RobotInTurretLevel currentTarget;
    private readonly Queue<RobotInTurretLevel> targets = new();

    private Executor executor;
    private LineRenderer lineRenderer;

    private float lastShoot;
    private readonly float FireDelay = 1f;

    private void Start()
    {
        lastShoot = Time.time;
        lineRenderer = GetComponent<LineRenderer>();
        robots = FindObjectsByType<RobotInTurretLevel>();
        executor = FindAnyObjectByType<ExecutorInTurretLevel>();
    }

    private void Update()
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
        RotateTowards(target);
        lineRenderer.SetPosition(0, firePoint.position);
        lineRenderer.SetPosition(1, new Vector3(target.transform.position.x, firePoint.position.y, target.transform.position.z));
        StartCoroutine(ShootLaser());
        target.gameObject.SetActive(false);
    }

    private void RotateTowards(RobotInTurretLevel target)
    {
        Vector3 direction = target.transform.position - transform.position; 
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Euler(transform.eulerAngles.x, lookRotation.eulerAngles.y + 90f, transform.eulerAngles.z);
        }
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
        currentTarget = null;
        gameObject.SetActive(true);
    }

    public void AddTarget(RobotInTurretLevel robot)
    {
        if (!targets.Contains(robot) && robot.gameObject.activeSelf)
            targets.Enqueue(robot);
        else
            Debug.LogWarning($"Robot {robot.name} is already targeted or destroyed.");
    }
}
