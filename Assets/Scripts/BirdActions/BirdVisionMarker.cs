using UnityEngine;

/// <summary>
/// World-space effect shown on a target: a halo when it is revealed by the bird
/// vision, and sparkles.
/// </summary>
public class BirdVisionMarker : MonoBehaviour
{
    [SerializeField]
    private Transform halo;
    [SerializeField]
    private ParticleSystem sparkles;

    [Header("Halo")]
    [SerializeField]
    private float haloSize = 8f;
    [SerializeField, Tooltip("Minimum size relative to the distance, keeps far targets readable")]
    private float haloSizePerMeter = 0.05f;
    [SerializeField]
    private float haloFadeDuration = 0.25f;
    [SerializeField]
    private float pulseSpeed = 6f;
    [SerializeField, Range(0f, 0.5f)]
    private float pulseAmount = 0.15f;

    [Header("Sparkles")]
    [SerializeField, Tooltip("Beyond this distance the sparkles grow, so that they always look the same size")]
    private float sparklesFullSizeDistance = 40f;
    [SerializeField, Tooltip("Sparkles emitted at once when they appear, so that they are seen immediately")]
    private int sparklesBurst = 18;

    // Kept inside the far plane of the camera, otherwise far targets would not be drawn
    private const float MaxFarPlaneRatio = 0.9f;

    private float _haloStrength;
    private Vector3 _anchor;

    /// <summary>What the marker is on, or null when it is free to be reused.</summary>
    public Transform Target { get; private set; }

    public void Attach(Transform target)
    {
        Target = target;
        _haloStrength = 0f;
        _anchor = target.position;
        transform.position = _anchor;
        gameObject.SetActive(true);
    }

    /// <summary>Called every frame. With neither effect, the marker fades out and then frees itself.</summary>
    public void Refresh(Camera viewer, bool showHalo, bool showSparkles)
    {
        // The target may have been picked up or destroyed: finish the fade where it was
        if (Target != null && (showHalo || showSparkles))
            _anchor = Target.position;

        // Brought closer in the same direction: the size follows the distance, so it looks the same
        Vector3 viewerPosition = viewer.transform.position;
        Vector3 offset = Vector3.ClampMagnitude(_anchor - viewerPosition, viewer.farClipPlane * MaxFarPlaneRatio);
        transform.position = viewerPosition + offset;
        float distance = offset.magnitude;

        _haloStrength = Mathf.MoveTowards(_haloStrength, showHalo ? 1f : 0f, Time.deltaTime / haloFadeDuration);
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        halo.rotation = viewer.transform.rotation;
        halo.localScale = Vector3.one * (Mathf.Max(haloSize, distance * haloSizePerMeter) * pulse * _haloStrength);

        sparkles.transform.localScale = Vector3.one * Mathf.Max(1f, distance / sparklesFullSizeDistance);
        if (showSparkles && !sparkles.isEmitting)
        {
            sparkles.Play();
            sparkles.Emit(sparklesBurst);
        }
        else if (!showSparkles && sparkles.isEmitting)
            sparkles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        if (!showHalo && !showSparkles && _haloStrength <= 0f && !sparkles.IsAlive())
        {
            Target = null;
            gameObject.SetActive(false);
        }
    }
}
