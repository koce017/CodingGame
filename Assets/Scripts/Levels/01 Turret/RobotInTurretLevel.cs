using UnityEngine;

public class RobotInTurretLevel : MonoBehaviour
{
    private int id;
    
    [SerializeField] private float speed = 10f;

    private Turret turret;
    private Animator animator;
    private Executor executor;
    private PigeonCodeEditor codeEditor;

    private Vector3 spawnPosition;

    private void Awake()
    {
        spawnPosition = transform.position;
        animator = GetComponent<Animator>();
        turret = FindAnyObjectByType<Turret>();
        executor = FindAnyObjectByType<Executor>();
        transform.LookAt(turret.transform.position);
        codeEditor = FindAnyObjectByType<PigeonCodeEditor>(FindObjectsInactive.Include);
    }

    private void Update()
    {
        if (!executor.IsRunning)
            return;

        animator.SetBool("Walk_Anim", true);

        // move toward another object's position while keeping its own Y height unchanged
        Vector3 targetPosition = new Vector3(turret.transform.position.x, transform.position.y, turret.transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, turret.transform.position) < 5f)
        {
            gameObject.SetActive(false);
            turret.gameObject.SetActive(false);
        }
    }

    private void OnGUI()
    {
        if (codeEditor.gameObject.activeSelf)
            return;
        GUI.contentColor = Color.red;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
        GUI.Label(new Rect(screenPos.x, Screen.height - screenPos.y, 200, 30), id.ToString());
        GUI.contentColor = Color.white;
    }

    public void Reset()
    {
        gameObject.SetActive(true);
        transform.position = spawnPosition;
        animator.SetBool("Walk_Anim", false);
    }

    public void SetId(int id)
    {
        this.id = id;
    }
}
