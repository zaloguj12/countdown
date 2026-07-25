using System.Threading.Tasks;
using UnityEngine;

public class player : MonoBehaviour
{

    public float speed = 5f;

    public float jumpPower = 5f;

    public float lookSpeed = 5f;

    private float lastJumpTime = -Mathf.Infinity;

    private bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(-16, 1, 15);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (isDead)
        {
            return;
        }

        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("w");
            MoveForward();
        }

        if (Input.GetKey(KeyCode.S))
        {
            Debug.Log("s");
            MoveBack();
        }

        if (Input.GetKey(KeyCode.A))
        {
            Debug.Log("a");
            StrafeLeft();
        }

        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("d");
            StrafeRight();
        }

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= lastJumpTime + 0.5f)
        {
            Debug.Log("Space");
            Jump();
            lastJumpTime = Time.time;
        }

        if (Input.GetKey(KeyCode.Q))
        {
            Debug.Log("q");
            LookLeft();
        }

        if (Input.GetKey(KeyCode.E))
        {
            Debug.Log("e");
            LookRight();
        }

    }

    void MoveForward()
    {
        transform.position += transform.right * speed * Time.deltaTime;
    }

    void MoveBack()
    {
        transform.position += -transform.right * speed * Time.deltaTime;
    }

    void StrafeLeft()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void StrafeRight()
    {
        transform.position += -transform.forward * speed * Time.deltaTime;
    }

    void Jump()
    {
        transform.position += Vector3.up * jumpPower * Time.deltaTime;
    }

    void LookLeft()
    {
        transform.Rotate(0, -90 * Time.deltaTime, 0);
    }

    void LookRight()
    {
        transform.Rotate(0, 90 * Time.deltaTime, 0);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("kill"))
        {
            Die();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("kill"))
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        GameManager gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager != null)
        {
            gameManager.GameOver();
        }
    }

}