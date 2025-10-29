using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public BallController target;
    private float offset;
    // Start is called before the first frame update
    void Awake()
    {
        offset = transform.position.y - target.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        //get the current position
        Vector3 curPos = transform.position;
        //set the current position to the offset of y added to target position
        curPos.y = target.transform.position.y + offset;
        //set the position to the current position
        transform.position = curPos;
    }
}
