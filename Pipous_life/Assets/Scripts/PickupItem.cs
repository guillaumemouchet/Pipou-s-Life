using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

//https://www.youtube.com/watch?v=OzN3cARDjCA

public class PickupItem : MonoBehaviour
{
    [SerializeField]
    private GameObject textQuest;
    [SerializeField]
    private GameObject pickupText;
    [SerializeField]
    private GameObject dropText;

    [SerializeField]
    private Mesh tomato_mesh_lod0;
    [SerializeField]
    private Mesh tree_mesh;
    [SerializeField]
    private Mesh log_mesh;
    [SerializeField]
    private Mesh teddybear_mesh;

    [SerializeField]
    private GameObject player;

    private Animator animator;

    private GameObject LeftpickableItem;
    private GameObject RightpickableItem;
    public GameObject playerRightHand;
    public GameObject playerLeftHand;
    public bool isHoldingLeft;
    public bool isHoldingRight;

    private bool textEnded;
    private bool isGathering = false;

    Dictionary<Collider, UnityEngine.Color> originalColor = new Dictionary<Collider, UnityEngine.Color>();

    float groundLevel = 0;
    // Start is called before the first frame update
    void Start()
    {
        textEnded = true;
        animator = GetComponent<Animator>();
        StartCoroutine(DisplayText("The sky seems strange today, I should go see around"));
    }

    // Update is called once per frame
    void Update()
    {
        if (isHoldingLeft || isHoldingRight)
        {
            dropText.SetActive(true);

        }else
        {
            dropText.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Q)) 
        {
            dropItems();

        }
    }

    //Display the text, with no priority and can be overwritten
    private IEnumerator DisplayText(string text)
    {
        textQuest.GetComponent<TextMeshPro>().text = text;
        textQuest.SetActive(true);

        yield return new WaitForSeconds(3f);
        textQuest.SetActive(false);
        textQuest.GetComponent<TextMeshPro>().text = "Thinking...";

    }
    //Important text wait that the other text has ended to display himself
    //The time helps to not have many action to start at the same time and skip the waitUntil
    public IEnumerator DisplayImportantText(string text, float time)
    {
        yield return new WaitForSeconds(time);

        yield return new WaitUntil(() => textEnded);

        textEnded = false;
        textQuest.GetComponent<TextMeshPro>().text = text;
        textQuest.SetActive(true);

        yield return new WaitForSeconds(3f);
        textQuest.SetActive(false);
        textQuest.GetComponent<TextMeshPro>().text = "Thinking...";
        textEnded = true;
    }

    public void dropItems()
    {
        if (isHoldingRight)
        {
            dropItem(RightpickableItem, false);
        }
        else if (isHoldingLeft)
        {
            dropItem(LeftpickableItem, true);
        }
    }

    public void dropItem(GameObject item, bool left)
    {
        //remove the objects from the player
        item.transform.SetParent(null);
        Transform tr = item.transform;
        item.transform.position = new Vector3(tr.position.x, tr.position.y, tr.position.z);
        //give it back its BoxCollider and Rigidbody to pick it back up and have gravity
        item.GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody rb = item.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.detectCollisions = true;

        if(left)
        {
            LeftpickableItem = null;
            isHoldingLeft = false;
        }
        else
        {
            isHoldingRight = false;
            RightpickableItem = null;
        }
    }
    public void PickUpRight(Collider item, Rigidbody rb)
    {
        item.GetComponent<BoxCollider>().isTrigger = false;
        RightpickableItem = item.gameObject;
        isHoldingRight = true;

        //put the item in the hand of the player
        RightpickableItem.transform.SetParent(playerRightHand.transform);
        RightpickableItem.transform.localPosition = Vector3.zero;


        rb.isKinematic = true;
        rb.detectCollisions = false;
    }

    public void PickUpLeft(Collider item, Rigidbody rb)
    {
        item.GetComponent<BoxCollider>().isTrigger = false;
        LeftpickableItem = item.gameObject;
        isHoldingLeft = true;

        //put the item in the hand of the player
        LeftpickableItem.transform.SetParent(playerLeftHand.transform);
        LeftpickableItem.transform.localPosition = Vector3.zero;


        rb.isKinematic = true;
        rb.detectCollisions = false;
    }
    public void PickUpObject(Collider item)
    {
        Rigidbody rb = item.GetComponent<Rigidbody>();

        if (!isHoldingRight)
        {           
            StartCoroutine(WaitRight(item, rb));

        }
        else if (!isHoldingLeft)
        {
            StartCoroutine(WaitLeft(item, rb));

        }


    }

    private IEnumerator WaitRight(Collider item, Rigidbody rb)
    {
        isGathering = true;
        animator.SetTrigger("isGathering");
        yield return new WaitForSeconds(0.3f);
        if (!isHoldingRight)
        {
            PickUpRight(item, rb);
        }
        animator.SetTrigger("endGathering");
        isGathering = false;



    }
    private IEnumerator WaitLeft(Collider item, Rigidbody rb)
    {
        isGathering = true;
        animator.SetTrigger("isGathering");
        yield return new WaitForSeconds(0.3f);
        if (!isHoldingLeft)
        {

            PickUpLeft(item, rb);
        }
        animator.SetTrigger("endGathering");
        isGathering = false;

    }
    public GameObject GetRightpickableItem()
    {
        return RightpickableItem;
    }
    public GameObject GetLeftpickableItem()
    {
        return LeftpickableItem;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickable")) //Only Pickable items can be picked by the player
        {
            WhatToPickup(other);            
        }
    }

    //Used only to display text on what could be picked
    private void WhatToPickup(Collider other)
    {
        MeshCollider mesh = other.GetComponent<MeshCollider>();

        if(mesh.sharedMesh == tomato_mesh_lod0)
        {
            StartCoroutine(DisplayText("Thoses tomatoes seems nice, I should bring them home"));
        }
        else if (mesh.sharedMesh == log_mesh)
        {
            StartCoroutine(DisplayText("This winter is going to be cold, I should stock on wood"));

        }
        else if(mesh.sharedMesh == tree_mesh)
        {
            StartCoroutine(DisplayText("This cut tree is convenient, It would be perfect for next Christmas"));

        }else if (mesh.sharedMesh == teddybear_mesh)
        {
            StartCoroutine(DisplayText("Lovely, someone else must love it as much as I do"));

        }
    }
    private void OnTriggerStay(Collider other)
    {
        Renderer rend = other.GetComponent<Renderer>();
        
        if (other.CompareTag("Pickable") )
        {
            if (isHoldingLeft && isHoldingRight)
                pickupText.SetActive(false);
            else
                pickupText.SetActive(true);

            //Change the material to red to see what is pickable
            if (rend.material.color != UnityEngine.Color.red)
                if (!originalColor.ContainsKey(other))
                    originalColor.Add(other, rend.material.color); //Each encourted items have their materiel kept in a dictionnary
            rend.material.color = UnityEngine.Color.red;


            if (Input.GetKeyDown(KeyCode.E) && !isGathering)
            {
                PickUpObject(other);
                pickupText.SetActive(false);
            }

        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        Renderer rend = other.GetComponent<Renderer>();

        if (other.CompareTag("Pickable"))
        {
            if(originalColor.ContainsKey(other))
                rend.material.color = originalColor[other]; // their color is set back once it's BoxCollider is lefts
            pickupText.SetActive(false);
        }
    }
}
