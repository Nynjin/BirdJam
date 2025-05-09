using UnityEngine;

public class BirdController : MonoBehaviour
{
    [SerializeField]
    private Transform camera;

    [SerializeField]
    private float speed;

    [SerializeField]
    private int maxHealth;
    private Rigidbody _rb;

    private int _currentHealth;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        _currentHealth = maxHealth;
    }
    private void Update()
    {
        transform.forward = camera.forward;
        _rb.velocity = transform.forward * speed;
    }

    public void GetDamaged(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth < 0) {
            Die();
        }
    }

    private void Die()
    {
        //Afficher scene game over
    }

    public void Grab()
    {
      
    }
}
