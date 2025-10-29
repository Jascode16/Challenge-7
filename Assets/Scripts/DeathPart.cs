using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathPart : MonoBehaviour
{
    public void OnEnable()
    {
        //turns the helix prefab red
        GetComponent<MeshRenderer>().material.color = Color.red;
    }

    public void HitDeathPart()
    {
        GameManager.singleton.RestartLevel();
    }
    
}
