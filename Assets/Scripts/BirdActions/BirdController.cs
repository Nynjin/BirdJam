using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Cinemachine;

public class BirdController : MonoBehaviour
{
    [SerializeField]
    private Transform camera;

    [SerializeField]
    private float speed = 60f;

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


    [Header("Sounds")]
    [SerializeField]
    private AudioClip featherImpact;
    [SerializeField]
    private AudioClip birdScream;

    private bool _canFly = true;

    private Transform _visual;
    private Vector3 _visualOffset;
    private Quaternion _visualRotation;

    private ControlsPopup _controlsPopup;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _visual = GetComponentInChildren<Animator>().transform;
        _visualOffset = Quaternion.Inverse(transform.rotation) * (_visual.position - transform.position);
        _visualRotation = Quaternion.Inverse(transform.rotation) * _visual.rotation;
        _currentHealth = maxHealth;
        _grabComponent = GetComponentInChildren<Grab>();
        _controlsPopup = FindAnyObjectByType<ControlsPopup>();
        Respawn();
    }

    // Runs with physics and goes through the Rigidbody: writing to the transform
    // would cancel its interpolation and make the flight stutter.
    private void FixedUpdate()
    {
        Vector3 direction = camera.forward;
        _rb.angularVelocity = Vector3.zero;
        _rb.MoveRotation(Quaternion.LookRotation(direction));

        if (!_startedFlying)
            return;

        float currentSpeed = speed;
        if (Input.GetMouseButton(1))
            currentSpeed = speed / 3f;
        else if (Input.GetMouseButton(0))
            currentSpeed = speed * 3f;

        _rb.linearVelocity = direction * currentSpeed;
    }

    // The Rigidbody only turns at the physics rate, so the model is turned every frame.
    private void LateUpdate()
    {
        Quaternion aim = Quaternion.LookRotation(camera.forward);
        _visual.SetPositionAndRotation(transform.position + aim * _visualOffset, aim * _visualRotation);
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
        // The click closing the popup does not launch the bird
        if (_controlsPopup != null && _controlsPopup.IsOpen)
        {
            _controlsPopup.Close();
            return;
        }

        if (!_startedFlying && _canFly)
        {
            _startedFlying = true;
            if (GameManager.Instance != null)
                GameManager.Instance.OnBirdLaunched();
        }
    }

    private void Die()
    {
        //Afficher scene game over
        StartCoroutine(WaitForDeath());
    }

    private void Respawn()
    {
        _currentHealth = maxHealth;
        _startedFlying = false;
        _canFly = true;
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        Vector3 previousPosition = transform.position;
        transform.position = respawnPoint.position;
        _rb.position = respawnPoint.position;
        // Move the camera with the bird instead of letting it glide back from the crash site
        CinemachineCore.Instance.OnTargetObjectWarped(transform, transform.position - previousPosition);
    }

    private IEnumerator WaitForDeath()
    {
        GameObject vfx = Instantiate(deathVFX, transform.position, Quaternion.identity);
        vfx.SetActive(true);
        _startedFlying = false;
        _canFly = false;
        _rb.linearVelocity = Vector3.zero;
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
