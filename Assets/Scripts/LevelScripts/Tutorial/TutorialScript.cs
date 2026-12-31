using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/**
 ****Level mangment rules****
 *all wait until events must be wrapped in as an objective. they dont need to have text ascociated but must be wrapped
 *the only exception is aknowledge or wait
 **/
public class TutorialScript : MonoBehaviour
{
    [SerializeField] private bool playScript = false;
    [SerializeField] private GameObject teleporter;
    [SerializeField] private GameObject teleporter2;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject uIDocument;
    [SerializeField] private GameObject tutorial1Door;
    [SerializeField] private Cinemachine.CinemachineVirtualCamera teleporterCam;
    [SerializeField] private Cinemachine.CinemachineVirtualCamera teleporterCam2;
    [SerializeField] private Cinemachine.CinemachineVirtualCamera playerCam;
    [SerializeField] private float[] playArea = { 50, 50 }; //generic play area
    [SerializeField] private Collider2D jumpTrigger;
    [SerializeField] private Collider2D asteroidTrigger;
    [SerializeField] private Collider2D eTrigger;
    [SerializeField] private Collider2D stationExitTrigger;
    private SpaceManController spaceManController;
    private DoorController tutorial1DoorController;
    private TeleporterController teleporterController1;
    private UIHandler uIHandler;
    private float playerSpawnTime = 0.0f;
    private float playerJumpTime = 0.0f;
    private float playerOpenTime = 0.0f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(initialCoroutine());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator initialCoroutine()
    {
        uIHandler = uIDocument.GetComponent<UIHandler>();
        spaceManController = player.GetComponent<SpaceManController>();
        if (playScript)
        {
            teleporterCam.Priority = 2; //just so the camera is set up at start
            playerCam.Priority = 1;

            StartCoroutine(gameScript());
            StartCoroutine(failConditions());
        }
        yield return null;
    }

    private IEnumerator gameScript()
    {
        //KEEP UP WITH THE COMMENTS!!!
        //Each action should have a comment

        //sets teleporter cam to main cam
        VCamController teleporterCamController = teleporterCam.GetComponent<VCamController>();
        //turns off player simulation
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        playerRb.simulated = false;
        //activate teleporter
        teleporterController1 = teleporter.GetComponent<TeleporterController>();
        teleporterController1.turnOnOff(true);
        yield return new WaitForSeconds(1f);

        //turns on the transport beam
        teleporterController1.triggerBeam();
        //shakes camera
        teleporterCamController.setShake(true);
        yield return new WaitForSeconds(.2f);
        
        //turns off teleporter
        teleporterController1.turnOnOff(false);
        yield return new WaitForSeconds(.75f);
        //puts player on pad(spawnPoint)
        teleporterController1.setAtSpawnPoint(player);
        //changes camera to player
        teleporterCam.Priority = 1;
        playerCam.Priority = 2;
        //start simulation of player
        playerRb.simulated = true;
        //set player back to visible
        setPlayerOpacity(1f,player);
        //shuts off the beam
        teleporterController1.forceBeamOff();
        yield return new WaitForSeconds(2f);

        //waits for player to leave spawn, if dont leave, display left right animation
        yield return new WaitUntil(playerLeaveSpawn);

        //waits for the player to jump to first asteroid, if they dont jump, display space animation
        yield return new WaitUntil(playerJump);

        tutorial1DoorController = tutorial1Door.GetComponent<DoorController>();
        //waits for the player to press e, if they dont press e, display e animation
        yield return new WaitUntil(playerE);

        //waits for player to exit the second station
        TeleporterController teleporterController2 = teleporter2.GetComponent<TeleporterController>();
        yield return new WaitUntil(() => stationExitTrigger.IsTouching(spaceManController.getCollider()));
        //turn on second teleporter
        teleporterController2.turnOnOff(true);

        //waits until player gets on pad
        yield return new WaitUntil(() => teleporterController2.getPlayerOnPad());
        //changes camera to teleporter2
        teleporterCam2.Priority = 2;
        playerCam.Priority = 1;
        //turns on the transport beam
        teleporterController2.triggerBeam();
        //moves player off pad
        player.transform.position = Vector2.zero;
        //returns to main menu
        //SceneManager.LoadScene("MainMenu");
    }

    private bool playerLeaveSpawn()
    {
        bool leftSpawn = !teleporterController1.getPlayerOnPad();
        if (!leftSpawn)
        {
            playerSpawnTime += Time.deltaTime;
            if (playerSpawnTime > 5f)
            {
                uIHandler.setElementVisible("leftRight", true);
                uIHandler.runAnimation("leftRightAnimation", true);
            }
        }
        else
        {
            uIHandler.setElementVisible("leftRight", false);
            uIHandler.runAnimation("leftRightAnimation", false);
        }
            return leftSpawn;
    }

    private bool playerJump()
    {
        bool playerJumped = asteroidTrigger.IsTouching(spaceManController.getCollider());
        bool playerEnteredumpTrigger = jumpTrigger.IsTouching(spaceManController.getCollider());
        if (playerEnteredumpTrigger)
        {
            playerJumpTime += Time.deltaTime;
            if (playerJumpTime > 5f)
            {
                uIHandler.setElementVisible("space", true);
                uIHandler.runAnimation("spaceAnimation", true);
            }
        }

        if(playerJumped)
        {
            uIHandler.setElementVisible("space", false);
            uIHandler.runAnimation("spaceAnimation", false);
        }
        return playerJumped;
    }

    private bool playerE()
    {
        bool doorOpen = tutorial1DoorController.getOpen();

        bool playerEnteredETrigger = eTrigger.IsTouching(spaceManController.getCollider());
        if (playerEnteredETrigger)
        {
            playerOpenTime += Time.deltaTime;
            if (playerOpenTime > 5f)
            {
                uIHandler.setElementVisible("e", true);
                uIHandler.runAnimation("eAnimation", true);
            }
        }

        if (doorOpen || !playerEnteredETrigger)
        {
            playerOpenTime = 0;
            uIHandler.setElementVisible("e", false);
            uIHandler.runAnimation("eAnimation", false);
        }
        return doorOpen;
    }

    private IEnumerator failConditions()
    {
        while (true)
        {
            //for all the failure conditions
            if(spaceManController.getDead()|| 
                //(Mathf.Abs(player.transform.position.x) > playArea[0] || Mathf.Abs(player.transform.position.y) > playArea[1])||
                spaceManController.getCurrentFuel()==0)
            {
                //uIHandler.showLevelEnd(false);
                yield return new WaitForSeconds(5f);
                SceneManager.LoadScene("MainMenu");
            }
            yield return new WaitForSeconds(.2f);
        }
    }

    private void setPlayerOpacity(float opacity,GameObject gameObject)
    {
        //recursivley sets all children of the player to an opacity. could be used for other things too
        SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            HelperFunctions.changeOpacity(sr, opacity);
        }
        foreach(Transform child in gameObject.transform)
        {
            if(gameObject.name != "Explode")
                setPlayerOpacity(opacity, child.gameObject);
        }
    }


}
