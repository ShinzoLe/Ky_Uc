using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InvetoryIcons : MonoBehaviour
{
    public Image[] emptyItems;

    public Sprite[] mainSlots;
    public Sprite[] miniSlots;
    public Sprite emptyIcon;

    public GameObject theCanvas;
    public GameObject inventoryObject;
   
    private int max;
    private int max2;
    public static bool iconUpdate;
    public static int newIcon = 0;
    
    public GameObject player;
    private MiniGameTrigger triggerMiniGame;
    private MiniGameTrigger_em triggerMiniGameBro;
    public bool roomMother;
    public bool roomBro;
    public bool roomSister;
    public bool roomDad;
    void Start()
    {
        inventoryObject.SetActive(false);
        max = emptyItems.Length;
        triggerMiniGame = FindObjectOfType<MiniGameTrigger>();
        triggerMiniGameBro = FindObjectOfType<MiniGameTrigger_em>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (inventoryObject.activeSelf) // mở visible con trỏ và ko cho xoay
        {
            // cam.SetActive(false);
            LockVisual();
        }
        else if (!MiniGameManager.canPlay && !inventoryObject.activeSelf && !QuizManager.canPlay)
        {
            // cam.SetActive(true);
           //Debug.Log("co vao phong me r");
            UnlockVisual();
        }

        //  kiểm tra mini game phòng mẹ
        else if (triggerMiniGame != null)
        {

            if (triggerMiniGame.inMiniGame)
            {
                LockVisual();
            }
            else
            {
                UnlockVisual();
            }
        }

        //  kiểm tra mini game phòng em 
        else if (triggerMiniGameBro != null)
        {

            if (triggerMiniGameBro.inMiniGame)
            {
                LockVisual();
            }
            else
            {
                UnlockVisual();
            }
        }
        else if(!inventoryObject.activeSelf) 
        {
            UnlockVisual();
        }
        if (iconUpdate)
        {
            for (int i = 0; i < max; i++)
            {
                if (emptyItems[i].sprite == emptyIcon && ((newIcon == 0) || (newIcon == 1) || (newIcon == 2) || (newIcon == 3))
                    && i <= 3)
                {
                    max = i;
                    emptyItems[i].sprite = mainSlots[newIcon];
                }

                if (emptyItems[i].sprite == emptyIcon && ((newIcon == 4) || (newIcon == 5) || (newIcon == 6) || (newIcon == 7))
                    && i >= 4)
                {
                    max = i;
                    emptyItems[i].sprite = miniSlots[newIcon - 4];
                    if (roomMother)
                        MiniGameManager.manualCount++;
                    if (roomBro)
                    {
                        QuizManager.manualCount++;
                        //Debug.Log(QuizManager.manualCount);
                    }
                }
            }
            StartCoroutine(Reset());
        }

        // reset mini Item phòng mẹ
        if (roomMother)
        {

        if (MiniGameManager.instance.isExisting)
        {
            for (int i = 0; i < max; i++)
            {

                if (i >= 4)    
                {

                    emptyItems[i].sprite = emptyIcon ;
                    
                        MiniGameManager.manualCount=0;
                }
            }
            
        }

        }

        // reset mini Item phòng em
        if (roomBro)
        {

            if (QuizManager.isExisting)
            {
                for (int i = 0; i < max; i++)
                {

                    if (i >= 4)
                    {

                        emptyItems[i].sprite = emptyIcon;
                        QuizManager.manualCount = 0;
                    }
                }

            }

        }





        if (Input.GetKeyUp(KeyCode.M))
        {

            if (inventoryObject.activeSelf)
            {
                inventoryObject.SetActive(false);
                Cursor.visible = false;
              //  Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                inventoryObject.SetActive(true);
                Cursor.visible = true;
               // Cursor.lockState = CursorLockMode.None;

            }
        }
    }

    private void UnlockVisual()
    {
        player.GetComponent<PlayerInput>().enabled = true;
        player.GetComponent<StarterAssetsInputs>().cursorInputForLook = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void LockVisual()
    {
        player.GetComponent<PlayerInput>().enabled = false;
        player.GetComponent<StarterAssetsInputs>().cursorInputForLook = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    IEnumerator Reset()
    {
        yield return new WaitForSeconds(.1f);
        iconUpdate = false;
        max = emptyItems.Length;
    }



}
