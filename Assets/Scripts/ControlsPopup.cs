using Cinemachine;
using UnityEngine;

/// <summary>
/// Explains the goal and the controls when the level starts. While it is open the
/// cursor is shown and the mouse does not turn the camera, nor the bird that follows it.
/// A click also closes it, see BirdController: that click must not launch the bird.
/// </summary>
public class ControlsPopup : MonoBehaviour
{
    [SerializeField, Tooltip("Keys closing the popup, on top of the left click")]
    private KeyCode[] closeKeys = { KeyCode.Space, KeyCode.Return };

    public bool IsOpen => gameObject.activeSelf;

    private void OnEnable()
    {
        CinemachineCore.GetInputAxis = IgnoreInput;
    }

    // Also called when the level is left with the popup still open
    private void OnDisable()
    {
        CinemachineCore.GetInputAxis = Input.GetAxis;
    }

    // Not in OnEnable: the GameManager locks the cursor once the scene is loaded
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        foreach (KeyCode key in closeKeys)
        {
            if (Input.GetKeyDown(key))
            {
                Close();
                return;
            }
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
        // A locked cursor is also hidden
        Cursor.lockState = CursorLockMode.Locked;
    }

    private static float IgnoreInput(string axis) => 0f;
}
