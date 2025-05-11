using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grab : MonoBehaviour
{
    [SerializeField]
    private Transform grabHolder;
    [SerializeField]
    private int maxItemGrabbed;

    private int itemGrabbedCount;

    private List<GameObject> items = new List<GameObject>();

    [SerializeField]
    private AudioClip grabSound;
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
        //Call game manager to add point and change nest size
        for (int i = 0; i < itemGrabbedCount; i++)
        {
            GameManager.Instance.AddPoints(3);//Maybe have points based on the resource collected
            GameObject.Destroy(items[i]);
        }

        items.Clear();
        itemGrabbedCount = 0;
    }

    private void GradRessource(Transform transform)
    {
        items.Add(transform.gameObject);
        transform.parent = grabHolder;
        transform.position = grabHolder.position;
        transform.Rotate(90,0,0);
        itemGrabbedCount++;
        AudioSource.PlayClipAtPoint(grabSound, transform.position);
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
    }
}
