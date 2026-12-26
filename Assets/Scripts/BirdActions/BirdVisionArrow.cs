using TMPro;
using UnityEngine;

/// <summary>
/// Screen indicator: floats above a visible target, or sticks to the edge of the
/// screen and points towards it when it is out of view.
/// </summary>
public class BirdVisionArrow : MonoBehaviour
{
    [SerializeField]
    private RectTransform icon;
    [SerializeField]
    private TextMeshProUGUI distanceText;
    [SerializeField]
    private CanvasGroup group;
    [SerializeField, Tooltip("Gap kept with the edge of the screen")]
    private Vector2 margin = new Vector2(110f, 110f);
    [SerializeField, Tooltip("Gap between the arrow and a visible target")]
    private float targetOffset = 70f;
    [SerializeField]
    private float textOffset = 60f;

    private RectTransform _rect;
    private RectTransform _area;
    private int _shownDistance = -1;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _area = (RectTransform)_rect.parent;
    }

    public void Show(Vector3 target, Camera viewer, float strength)
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        Vector2 areaSize = _area.rect.size;
        Vector2 limit = areaSize * 0.5f - margin;
        Vector3 viewport = viewer.WorldToViewportPoint(target);
        Vector2 position = new Vector2((viewport.x - 0.5f) * areaSize.x, (viewport.y - 0.5f) * areaSize.y);
        bool isVisible = viewport.z > 0f && Mathf.Abs(position.x) <= limit.x && Mathf.Abs(position.y) <= limit.y;

        Vector2 direction;
        if (isVisible)
        {
            direction = Vector2.down;
            position.y += targetOffset;
        }
        else
        {
            // Camera space also gives the right side for targets behind the camera
            Vector3 local = viewer.transform.InverseTransformPoint(target);
            direction = new Vector2(local.x, local.y);
            direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.down;
            position = direction * Mathf.Min(
                limit.x / Mathf.Max(Mathf.Abs(direction.x), 0.0001f),
                limit.y / Mathf.Max(Mathf.Abs(direction.y), 0.0001f));
        }

        _rect.anchoredPosition = position;
        // The arrow sprite points up
        icon.localRotation = Quaternion.FromToRotation(Vector3.up, direction);
        distanceText.rectTransform.anchoredPosition = -direction * textOffset;
        group.alpha = strength;

        int distance = Mathf.RoundToInt(Vector3.Distance(target, viewer.transform.position));
        if (distance != _shownDistance)
        {
            _shownDistance = distance;
            distanceText.SetText("{0}m", distance);
        }
    }

    public void Hide()
    {
        if (gameObject.activeSelf)
            gameObject.SetActive(false);
    }
}
