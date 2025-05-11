using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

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

    private float _deathVFXDuration = 1f;

    [SerializeField]
    private float _stopCooldown = 5f;

    [SerializeField]
    private float _stopDuration = 2f;

    private float _stopTimer = 0f;

    [SerializeField]
    private Image stopCooldownBar;

    [Header("Sounds")]
    [SerializeField]
    private AudioClip featherImpact;
    [SerializeField]
    private AudioClip birdScream;

    private bool _canFly = true;
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _currentHealth = maxHealth;
        _grabComponent = GetComponentInChildren<Grab>();
        Respawn();
    }
    private void Update()
    {
        transform.forward = camera.forward;
        if(_startedFlying)
            _rb.velocity = transform.forward * speed;

        if (_stopTimer > 0f)
        {
            _stopTimer -= Time.deltaTime;
            stopCooldownBar.fillAmount = 1 - (_stopTimer / _stopCooldown);
        }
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
        if (!_startedFlying && _canFly)
            _startedFlying = true;
    }

    public void OnStopFly()
    {
        if (_startedFlying && _stopTimer <= 0f)
        {
            _stopTimer = _stopCooldown;
            StartCoroutine(StopFlying());
        }
    }

    private void Die()
    {
        //Afficher scene game over
        StartCoroutine(WaitForDeath());
    }

    private void Respawn()
    {
        _startedFlying = false;
        _canFly = true;
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        transform.position = respawnPoint.position;
    }

    private IEnumerator StopFlying()
    {
        _startedFlying = false;
        _rb.velocity = Vector3.zero;
        yield return new WaitForSeconds(_stopDuration);
        _startedFlying = true;
    }

    private IEnumerator WaitForDeath()
    {
        GameObject vfx = Instantiate(deathVFX, transform.position, Quaternion.identity);
        vfx.SetActive(true);
        _startedFlying = false;
        _canFly = false;
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity= Vector3.zero;
        AudioSource.PlayClipAtPoint(birdScream, transform.position);
        AudioSource.PlayClipAtPoint(featherImpact, transform.position);
        birdRenderer.enabled = false;
        yield return new WaitForSeconds(_deathVFXDuration);
        _grabComponent.OnDeath();
        birdRenderer.enabled = true;
        Respawn();
        Destroy(vfx);
    }
}
