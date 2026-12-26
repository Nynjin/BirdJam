using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Helps to find the ressources. The ones close to the bird always sparkle.
/// The bird vision ability also reveals the nearest ones, however far they are,
/// for a few seconds and then recharges. When the bird cannot carry more, it
/// reveals the nest instead.
/// </summary>
// Runs after Cinemachine has moved the camera, otherwise the arrows lag behind
[DefaultExecutionOrder(1000)]
public class BirdVision : MonoBehaviour
{
    private struct Candidate
    {
        public Transform Target;
        public float Distance;
    }

    [SerializeField]
    private KeyCode key = KeyCode.Space;
    [SerializeField]
    private float duration = 3f;
    [SerializeField, Tooltip("Time to recharge once the vision is over")]
    private float cooldown = 8f;
    [SerializeField]
    private float fadeDuration = 0.25f;

    [Header("Targets")]
    [SerializeField, Tooltip("Ressources closer than this always sparkle, even without the vision")]
    private float proximityRange = 30f;
    [SerializeField]
    private BirdVisionMarker markerPrefab;
    [SerializeField, Tooltip("The vision reveals one ressource per arrow, nearest first")]
    private BirdVisionArrow[] arrows;

    [Header("Gauge")]
    [SerializeField]
    private Image gaugeFill;
    [SerializeField]
    private CanvasGroup gaugeGroup;
    [SerializeField]
    private Color readyColor = Color.white;
    [SerializeField]
    private Color rechargingColor = Color.gray;

    private readonly List<BirdVisionMarker> _markers = new List<BirdVisionMarker>();
    private readonly List<Candidate> _ressources = new List<Candidate>();
    private readonly List<Transform> _revealed = new List<Transform>();
    private static readonly System.Comparison<Candidate> ByDistance = (a, b) => a.Distance.CompareTo(b.Distance);

    private Grab _grab;
    private Camera _camera;
    private float _activeTime;
    private float _cooldownLeft;
    private bool _isActive;

    public bool IsActive => _isActive;
    public bool IsReady => HasGameStarted && !_isActive && _cooldownLeft <= 0f;
    // The vision is locked until the bird is launched
    private static bool HasGameStarted => GameManager.Instance != null && GameManager.Instance.HasStarted;

    private void Start()
    {
        _grab = FindAnyObjectByType<Grab>();
        _camera = Camera.main;
        UpdateArrows();
        UpdateGauge();
    }

    private void LateUpdate()
    {
        if (Input.GetKeyDown(key))
            Activate();

        UpdateTimers();
        FindRessources();
        FindRevealed();
        UpdateMarkers();
        UpdateArrows();
        UpdateGauge();
    }

    public void Activate()
    {
        if (!IsReady)
            return;
        _isActive = true;
        _activeTime = 0f;
    }

    private void UpdateTimers()
    {
        if (_isActive)
        {
            _activeTime += Time.deltaTime;
            if (_activeTime >= duration)
            {
                _isActive = false;
                _cooldownLeft = cooldown;
            }
        }
        else if (_cooldownLeft > 0f)
        {
            _cooldownLeft -= Time.deltaTime;
        }
    }

    // Nearest first
    private void FindRessources()
    {
        _ressources.Clear();
        if (GameManager.Instance == null)
            return;

        Vector3 viewer = _camera.transform.position;
        foreach (GameObject ressource in GameManager.Instance.AvailableRessources)
        {
            if (ressource == null)
                continue;
            Transform target = ressource.transform;
            _ressources.Add(new Candidate { Target = target, Distance = Vector3.Distance(target.position, viewer) });
        }
        _ressources.Sort(ByDistance);
    }

    private void FindRevealed()
    {
        _revealed.Clear();
        if (!_isActive)
            return;

        if (_grab.IsFull)
        {
            _revealed.Add(_grab.Nest);
            return;
        }

        for (int i = 0; i < _ressources.Count && i < arrows.Length; i++)
            _revealed.Add(_ressources[i].Target);
    }

    private void UpdateMarkers()
    {
        foreach (Transform target in _revealed)
            AttachMarker(target);
        foreach (Candidate ressource in _ressources)
        {
            if (ressource.Distance > proximityRange)
                break;
            AttachMarker(ressource.Target);
        }

        foreach (BirdVisionMarker marker in _markers)
        {
            if (!marker.gameObject.activeSelf)
                continue;
            bool isRevealed = marker.Target != null && _revealed.Contains(marker.Target);
            marker.Refresh(_camera.transform, isRevealed, isRevealed || IsNearbyRessource(marker.Target));
        }
    }

    private bool IsNearbyRessource(Transform target)
    {
        if (target == null)
            return false;
        foreach (Candidate ressource in _ressources)
        {
            if (ressource.Distance > proximityRange)
                return false;
            if (ressource.Target == target)
                return true;
        }
        return false;
    }

    private void AttachMarker(Transform target)
    {
        BirdVisionMarker free = null;
        foreach (BirdVisionMarker marker in _markers)
        {
            if (!marker.gameObject.activeSelf)
                free = marker;
            else if (marker.Target == target)
                return;
        }

        if (free == null)
        {
            free = Instantiate(markerPrefab, transform);
            _markers.Add(free);
        }
        free.Attach(target);
    }

    private void UpdateArrows()
    {
        float strength = Mathf.Clamp01(Mathf.Min(_activeTime, duration - _activeTime) / fadeDuration);
        for (int i = 0; i < arrows.Length; i++)
        {
            if (i < _revealed.Count)
                arrows[i].Show(_revealed[i].position, _camera, strength);
            else
                arrows[i].Hide();
        }
    }

    private void UpdateGauge()
    {
        if (_isActive)
            gaugeFill.fillAmount = 1f - _activeTime / duration;
        else
            gaugeFill.fillAmount = cooldown > 0f ? 1f - Mathf.Clamp01(_cooldownLeft / cooldown) : 1f;

        bool isUsable = _isActive || IsReady;
        gaugeFill.color = isUsable ? readyColor : rechargingColor;
        gaugeGroup.alpha = isUsable ? 1f : 0.5f;
    }
}
