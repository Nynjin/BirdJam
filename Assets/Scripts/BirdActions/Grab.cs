using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Grab : MonoBehaviour
{
    [SerializeField]
    private Transform grabHolder;
    [SerializeField]
    private int maxItemGrabbed;
    [SerializeField]
    private int pointPerItem = 25;

    private int itemGrabbedCount;

    private List<GameObject> items = new List<GameObject>();

    [SerializeField]
    private AudioClip grabSound;

    [SerializeField]
    private TextMeshProUGUI uiItemGrabbed;

    [SerializeField]
    private TextMeshProUGUI scoreUI;

    [SerializeField]
    private float scoreFadeDuration;
    [SerializeField]
    private GameObject nestZone;

    public bool IsFull => itemGrabbedCount >= maxItemGrabbed;
    public Transform Nest => nestZone.transform;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision");
        if (other.gameObject.layer == 3 && itemGrabbedCount<maxItemGrabbed)
            GradRessource(other.transform);
        else if (other.gameObject.layer == 6)
            DropRessources();
    }

    private void DropRessources()
    {
        if (itemGrabbedCount == 0)
            return;
        //Call game manager to add point and change nest size
        for (int i = 0; i < itemGrabbedCount; i++)
        {
            GameManager.Instance.AddPoints(pointPerItem);//Maybe have points based on the resource collected
            GameObject.Destroy(items[i]);
        }

        items.Clear();
        scoreUI.text = "+" + (itemGrabbedCount * pointPerItem);
        itemGrabbedCount = 0;
        nestZone.SetActive(false);
        StartCoroutine(FadeInOut());
        uiItemGrabbed.text = itemGrabbedCount + "/3";
    }

    private void GradRessource(Transform transform)
    {
        items.Add(transform.gameObject);
        GameManager.Instance.OnRessourceGrabbed(transform.gameObject);
        transform.parent = grabHolder;
        transform.position = grabHolder.position;
        transform.Rotate(90,0,0);
        itemGrabbedCount++;
        uiItemGrabbed.text = itemGrabbedCount.ToString()+"/3";
        AudioSource.PlayClipAtPoint(grabSound, transform.position);
        nestZone.SetActive(true);
    }
    public void OnDeath()
    {
        for (int i = 0; i < itemGrabbedCount; i++)
        {
            GameObject.Destroy(items[i]);
            GameManager.Instance.SpawnRessource();
        }

        items.Clear();
        itemGrabbedCount = 0;
        nestZone.SetActive(false);
        uiItemGrabbed.text = itemGrabbedCount + "/3";
    }

    private IEnumerator FadeTextAlpha(float startAlpha, float endAlpha, float duration)
    {
        Color originalColor = scoreUI.color;
        float timer = 0f;

        while (timer <= duration)
        {
            float alpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            scoreUI.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            timer += Time.deltaTime;
            yield return null;
        }

        scoreUI.color = new Color(originalColor.r, originalColor.g, originalColor.b, endAlpha);
    }

    private IEnumerator FadeInOut()
    {
        // Fade In
        yield return StartCoroutine(FadeTextAlpha(0f, 1f, scoreFadeDuration));
        // Optional: Wait before fading out
        yield return new WaitForSeconds(0.5f);
        // Fade Out
        yield return StartCoroutine(FadeTextAlpha(1f, 0f, scoreFadeDuration));
    }
}
