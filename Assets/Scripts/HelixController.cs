using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelixController : MonoBehaviour
{
    private Vector2 lastTapPos;
    private Vector3 startRotation;

    //the top and buttom platform
    public Transform topTransform;
    public Transform goalTransform;

    public GameObject helixLevelPrefab;

    public List<Stage> allStages = new List<Stage>();
    //distance between the top and bottom platform
    private float helixDistance;
    //contain all the levels we have, every single level is a game object
    private List<GameObject> spawnedLevels = new List<GameObject>();
    // Start is called before the first frame update
    void Awake()
    {
        //this gives us the angle of our object in terms of a 3d vector
        startRotation = transform.localEulerAngles;
        //distance between top and buttom
        helixDistance = topTransform.localPosition.y - (goalTransform.localPosition.y + 0.1f);
        LoadStage(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            //gets the cur pos of your mouse or screen
            Vector2 curTapPos = Input.mousePosition;

            if (lastTapPos == Vector2.zero)
            {
                lastTapPos = curTapPos;
            }

            //this calculates how far you moved you're finger on the screen
            float delta = lastTapPos.x - curTapPos.x;
            lastTapPos = curTapPos;

            //this rotate to how far you move your finger
            transform.Rotate(Vector3.up * delta);
        }

        //once you release your finger reset the position to zero
        if (Input.GetMouseButtonUp(0))
        {
            lastTapPos = Vector2.zero;
        }
    }

    //creating new helix platform which we called level
    public void LoadStage(int stageNumber)
    {
        //this gets all the stages making sure its never less than 0 or greater than the number of stages
        Stage stage = allStages[Mathf.Clamp(stageNumber, 0, allStages.Count - 1)];

        if (stage == null)
        {
            Debug.LogError("No stages " + stageNumber + " found in allStages List. Are all stages assigned in the list?");
            return;
        }

        //change color of the background of the stage
        Camera.main.backgroundColor = allStages[stageNumber].stageBackgroundColor;
        //change color of the ball in stage
        FindObjectOfType<BallController>().GetComponent<MeshRenderer>().material.color = allStages[stageNumber].stageBallColor;
        
        //reset helix rotation
        transform.localEulerAngles = startRotation;

        // destro old levels if any
        foreach (GameObject go in spawnedLevels)
        {
            //go stands for GameObject
            Destroy(go);
        }
        //create new level
        float levelDistance = helixDistance / stage.levels.Count;
        float spawnPosY = topTransform.localPosition.y;

        //the reason levels is in capital letter is because in the stage script, we used levels to store the list.
        for (int i = 0; i < stage.levels.Count; i++)
        {

            // this creates the new y position, but search on it
            spawnPosY -= levelDistance;
            //creates level within our scene
            GameObject level = Instantiate(helixLevelPrefab, transform);
            Debug.Log("Levels spawned");
            level.transform.localPosition = new Vector3(0, spawnPosY, 0);
            spawnedLevels.Add(level);

            //partCount is from the stage script, it,s the number of partCount in the prefab.
            int partsToDisable = 12 - stage.levels[i].partCount;
            List <GameObject> disabledParts = new List<GameObject>();

            //baiscally this de-activate random parts of the level.
            while (disabledParts.Count < partsToDisable)
            {
                GameObject randomPart = level.transform.GetChild(Random.Range(0, level.transform.childCount)).gameObject;
                //the if statement checks if the random part has been  deactivated and added to disabledParts
                if (!disabledParts.Contains(randomPart))
                {
                    randomPart.SetActive(false);
                    disabledParts.Add(randomPart);
                }
            }

            //changing the color, left part is all the parts that are not disabled
            List<GameObject> leftParts = new List<GameObject>();
            foreach (Transform t in level.transform)
            {
                t.GetComponent<MeshRenderer>().material.color = allStages[stageNumber].stageLevelPartColor;
                if (t.gameObject.activeInHierarchy)
                {
                    leftParts.Add(t.gameObject);
                }
            }

            //creating the death parts
            List<GameObject> deathParts = new List<GameObject>();

            while (deathParts.Count < stage.levels[i].deathPartCount)
            {
                GameObject randomPart = leftParts[(Random.Range(0, leftParts.Count))];
                if (!deathParts.Contains(randomPart))
                {
                    //from death part script, adding the death part
                    randomPart.gameObject.AddComponent<DeathPart>();
                    deathParts.Add(randomPart);
                 }
            }
        }

    }
}
