using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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

    [SerializeField]
    private Transform respawnPoint;

    private Grab _grabComponent;

    private bool _startedFlying;

    [SerializeField]
    private GameObject deathVFX;

    [SerializeField]
    private Renderer birdRenderer;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        _currentHealth = maxHealth;
        _grabComponent = GetComponentInChildren<Grab>();
        Respawn();
    }
    private void Update()
    {
        transform.forward = camera.forward;
        if(_startedFlying)
        _rb.velocity = transform.forward * speed;
    }

    public void GetDamaged(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth < 0) {
            Die();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 7)
            GetDamaged(1);
    }

    public void OnStartFly()
    {
        if (!_startedFlying)
            _startedFlying = true;
    }
    private void Die()
    {
        //Afficher scene game over
        StartCoroutine(WaitForDeath());
    }

    private void Respawn()
    {
        _startedFlying = false;
        _rb.velocity = Vector3.zero;
        transform.position = respawnPoint.position;
    }

    public void Grab()
    {
      
    }

    private IEnumerator WaitForDeath()
    {
        GameObject vfx = Instantiate(deathVFX, transform.position, Quaternion.identity);
        vfx.SetActive(true);
        _startedFlying = false;
        _rb.velocity = Vector3.zero;
        birdRenderer.enabled = false;
        yield return new WaitForSeconds(1f);
        _grabComponent.OnDeath();
        birdRenderer.enabled = true;
        Respawn();
        Destroy(vfx);
    }
}
