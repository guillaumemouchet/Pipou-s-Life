using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Quests : MonoBehaviour
{
    enum QuitState
    {
        None,
        ConfirmQuit,
        Quit
    }
    [SerializeField]
    private GameObject textQuest;

    [SerializeField]
    private bool QuestTomatoDone;

    [SerializeField]
    private bool QuestTreeDone;

    [SerializeField]
    private bool QuestLogDone;

    private GameObject[] tomatoPlants;

    private GameObject tree;

    public GameObject[] Logs;


    [SerializeField]
    private Mesh tomato_mesh_lod0;
    [SerializeField]
    private Mesh tree_mesh;
    [SerializeField]
    private Mesh log_mesh;

    [SerializeField]
    private GameObject star_tomato;
    [SerializeField]
    private GameObject star_tree;
    [SerializeField]
    private GameObject star_log;

    [SerializeField]
    private GameObject player;

    private int tomatoIndex = 0;
    private int logIndex = 0;

    private int nbTomatos = 0;
    private int nbLogs = 0;

    QuitState currentQuitState = QuitState.None;

    private bool first = true;

    // Start is called before the first frame update
    void Start()
    {
        tomatoPlants = GameObject.FindGameObjectsWithTag("QuestTomato");
        Logs = GameObject.FindGameObjectsWithTag("QuestLog");
        tree = GameObject.FindGameObjectWithTag("QuestTree");
        nbTomatos = tomatoPlants.Length;
        nbLogs = Logs.Length;
        foreach (var item in tomatoPlants)
        {
            item.SetActive(false);
        }
        foreach (var item in Logs)
        {
            item.SetActive(false);
        }
        tree.SetActive(false);
    }


    void Update()
    {
        //Check if the game is finished
        if (QuestLogDone && QuestTomatoDone && QuestTreeDone && first)
        {
            StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("I did a really good job, everything seems to be back to normal", 3));
            first = false;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            currentQuitState = QuitState.ConfirmQuit;
            StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("Are you sure you want to quit? Y/N", 0.5f));

        }
        if (currentQuitState == QuitState.ConfirmQuit)
        {
            StartCoroutine(WaitReset());
        }
    }


    private IEnumerator WaitReset()
    {
        yield return new WaitForSeconds(0.5f);
        if (Input.GetKeyDown(KeyCode.Y))
        {
            currentQuitState = QuitState.Quit;
            Application.Quit();
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            currentQuitState = QuitState.None;
        }
    }



    //The collision is in front of the house to bring bag the items
    private void OnTriggerEnter(Collider other)
    {

        GameObject right = player.GetComponent<PickupItem>().GetRightpickableItem();
        GameObject left = player.GetComponent<PickupItem>().GetLeftpickableItem();
        
        /**
         * TOMATO QUEST
         * Bring back 12 tomatos
         * 
         */
        tomatoQuest(right, left);

        /**
         * TREE QUEST
         * Bring back 1 tree
         * 
         */
        treeQuest(right, left);

        /**
         * Log QUEST
         * Bring back 14 branches tree
         * 
         */
        logQuest(right, left);
    }
    private bool TryFinishTomatoQuest()
    {
        if (tomatoIndex != nbTomatos)
        {
            return false;
        }
        StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("This seems way more than enough.\nTomato soup, here i come !",1));
        //Start end of quest events
        QuestTomatoDone = true;
        star_tomato.GetComponent<StarController>().finishedQuest = true;
        star_tomato.SetActive(true);
        return true;
    }

    // We check what kind of object has the player in his hand to advance the different quests
    private void tomatoQuest(GameObject right, GameObject left)
    {

        if (!QuestTomatoDone)
        {
            if (right != null)
            {
                MeshCollider ms_right = right.GetComponent<MeshCollider>();

                if (ms_right.sharedMesh == tomato_mesh_lod0)
                {
                    // add a tomato plant
                    tomatoPlants[tomatoIndex].SetActive(true);
                    tomatoIndex++;
                    //remove the item from the inventory
                    player.GetComponent<PickupItem>().dropItem(right, false);
                    Destroy(right);
                    //display important text
                    StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("Tomatoes and cabbages goes well together", 0.2f));
                    TryFinishTomatoQuest();
                }
            }
       
            if (left != null)
            {
                MeshCollider ms_left = left.GetComponent<MeshCollider>();

                if (ms_left.sharedMesh == tomato_mesh_lod0)
                {
                    // add a tomato plant

                    tomatoPlants[tomatoIndex].SetActive(true);
                    tomatoIndex++;
                    //remove the item from the inventory
                    player.GetComponent<PickupItem>().dropItem(left, true);
                    Destroy(left);

                    //display important text
                    StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("It will be a beautifull garden", 0.5f));

                    TryFinishTomatoQuest();
                }
            }

        }
       
    }
    // We check what kind of object has the player in his hand to advance the different quests

    private void treeQuest(GameObject right, GameObject left)
    {
        if (!QuestTreeDone)
        {
            if (right != null)
            {
                MeshCollider ms_right = right.GetComponent<MeshCollider>();

                if (ms_right.sharedMesh == tree_mesh)
                {
                    tree.SetActive(true);

                    //remove the item from the inventory
                    player.GetComponent<PickupItem>().dropItem(right, false);
                    Destroy(right);
                    //Start end of quest events
                    StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("Merry Christmas !! to me..", 1));
                    star_tree.GetComponent<StarController>().finishedQuest = true;
                    star_tree.SetActive(true);
                    QuestTreeDone = true;
                }
            }
            if (left != null)
            {
                MeshCollider ms_left = left.GetComponent<MeshCollider>();

                if (ms_left.sharedMesh == tree_mesh)
                {
                    tree.SetActive(true);
                    //remove the item from the inventory
                    player.GetComponent<PickupItem>().dropItem(left, true);
                    Destroy(left);

                    //Start end of quest events
                    StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("Merry Christmas !! to me..",1));
                    star_tree.GetComponent<StarController>().finishedQuest = true;
                    star_tree.SetActive(true);
                    QuestTreeDone = true;

                }
            }
        }
    }
    private bool TryFinishLogQuest()
    {
        if (logIndex != nbLogs)
        {
            return false;
        }
        StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("This is going to last me every winter, I did a nice job",1));
        //Start end of quest events
        QuestLogDone = true;
        star_log.GetComponent<StarController>().finishedQuest = true;
        star_log.SetActive(true);
        return true;
    }    
    // We check what kind of object has the player in his hand to advance the different quests
    private void logQuest(GameObject right, GameObject left)
    {
        if (!QuestLogDone)
        {
            if (right != null)
            {
                MeshCollider ms_right = right.GetComponent<MeshCollider>();

                if (ms_right.sharedMesh == log_mesh)
                {
                    Logs[logIndex].SetActive(true);
                    logIndex++;
                    //remove the item from the inventory
                    player.GetComponent<PickupItem>().dropItem(right, false);
                    Destroy(right);
                    //display important text
                    StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("To keep myself warm",0.2f));
                   
                    TryFinishLogQuest();
                }
            }

            if (left != null)
            {
                MeshCollider ms_left = left.GetComponent<MeshCollider>();

                if (ms_left.sharedMesh == log_mesh)
                {
                    Logs[logIndex].SetActive(true);
                    logIndex++;

                    //remove the item from the inventory
                    player.GetComponent<PickupItem>().dropItem(left, true);
                    Destroy(left);

                    //display important text
                    StartCoroutine(player.GetComponent<PickupItem>().DisplayImportantText("Do bears play fetch?", 0.5f));

                   
                    TryFinishLogQuest();
                }
            }
        }


    }
}
