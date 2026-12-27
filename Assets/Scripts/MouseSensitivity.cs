using Cinemachine;
using UnityEngine;

/// <summary>
/// Applies the mouse sensitivity chosen in the settings menu to the camera, and so to the
/// bird that follows it. It scales the speed of the axes rather than the mouse input:
/// Cinemachine caps the speed, so a larger input would not make quick moves any faster.
/// </summary>
[RequireComponent(typeof(CinemachineFreeLook))]
public class MouseSensitivity : MonoBehaviour
{
    public const int DefaultPercent = 100;

    private const string Key = "mouseSensitivity";

    /// <summary>Saved sensitivity, 100 being the speed set on the camera.</summary>
    public static int Percent
    {
        get => PlayerPrefs.GetInt(Key, DefaultPercent);
        set => PlayerPrefs.SetInt(Key, value);
    }

    private void Awake()
    {
        CinemachineFreeLook freeLook = GetComponent<CinemachineFreeLook>();
        float scale = Percent / 100f;
        freeLook.m_XAxis.m_MaxSpeed *= scale;
        freeLook.m_YAxis.m_MaxSpeed *= scale;
    }
}
