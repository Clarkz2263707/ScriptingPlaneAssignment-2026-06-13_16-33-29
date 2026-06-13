using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 offset;

    // Start is called before the first frame update
    void Start()
    {
        offset = new Vector3(30, 0, 10);
        transform.rotation = Quaternion.Euler(0f, -90f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (plane != null)
        {
            transform.position = plane.transform.position + offset;
        }
    }
}
