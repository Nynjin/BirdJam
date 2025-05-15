using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndScoreHandler : MonoBehaviour
{

    [SerializeField]
    private Transform nest;
    [SerializeField]
    private Transform camera;

    private int score = 0;

    [SerializeField]
    private float scalePerPoint = 0.1f;
    [SerializeField]
    private float cameraBackingSpeed = 0.1f;

    [Header("Animation Settings")]
    [SerializeField]
    private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField]
    private float scaleDuration = 1f;

    [SerializeField]
    private AudioSource musicPlayer;
    [SerializeField]
    private AudioClip scoreClip;

    private Vector3 targetScale;
    private Vector3 startScale;
    private float scaleTimer = 0f;
    private bool isScaling = false;

    private void Start()
    {
        // Initialize with base scale
        score = 100;
        targetScale = Vector3.one * (nest.localScale.x + GameManager.Instance.GetScore() * scalePerPoint);
        Debug.Log(targetScale);
        //transform.localScale = targetScale;
        startScale = nest.localScale;
        isScaling = true;
        AudioSource.PlayClipAtPoint(scoreClip, transform.position);
        camera.LookAt(nest);
    }

    private void Update()
    {
        if (isScaling)
        {
            scaleTimer += Time.deltaTime;
            float t = Mathf.Clamp01(scaleTimer / scaleDuration);
            float curveValue = scaleCurve.Evaluate(t);
            nest.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            camera.position = camera.position - camera.forward * cameraBackingSpeed * Time.deltaTime;
            if (t >= 1f)
            {
                isScaling = false;
                musicPlayer.Play();
            }
        }
    }
}
