using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniGameTrigger_em : MonoBehaviour
{
    [SerializeField] private GameObject annoucedText;
    [SerializeField] private GameObject miniGame;
    //  [SerializeField] private GameObject GoPanel;

    public GameObject player;
    private PlayerInput playerInput;
    private StarterAssetsInputs starterInput;
    public bool inMiniGame;
    public bool hasEntered = false;
    private bool uiShown = false;
    public Animator anim;

    public GameObject virtualCam;
    public GameObject fpsCam;

 
    private void Awake()
    {
        player = GameObject.Find("Player");
        playerInput = player.GetComponent<PlayerInput>();
        starterInput = player.GetComponent<StarterAssetsInputs>();
        anim = GetComponent<Animator>();
    }
    void Start()
    {
        annoucedText.SetActive(false);
        fpsCam.SetActive(true);
        virtualCam.SetActive(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (!QuizManager.canPlay)
            {
                // Debug.Log(QuizManager.canPlay);
                annoucedText.SetActive(true);
            }
            else if (QuizManager.canPlay)
            {
                {
                    player.GetComponent<raycheck>().enabled = false;
             
                   
                        inMiniGame = true;
                        EnterMiniGame();
                }
            }

        }
    }
    private void OnTriggerExit(Collider other)
    {
        annoucedText.SetActive(false);
        if (hasEntered)
        {
            inMiniGame = false;
           

        }
    }

    public void AnimOpenBook()
    {
        anim.SetTrigger("open");
    }
    public void AnimCloseBook()
    {
        anim.SetTrigger("close");
    }

    public void EnterMiniGame()
    {
        if (hasEntered) return;
        hasEntered = true;

        // Tắt toàn bộ input nhân vật
        playerInput.enabled = false;

        // Không cho chuột điều khiển nhìn + NGĂN StarterAssets tự khoá chuột lại
        starterInput.cursorInputForLook = false;
        Cursor.visible = true;
        //  Debug.Log("có vào game r ");
        Cursor.lockState = CursorLockMode.None;
        AnimOpenBook();
        //StartCoroutine(LoadUI());
    }

    

    public void VirtualCamera()
    {
         fpsCam.SetActive(false);
         virtualCam.SetActive(true);
    }
    public void FpsCamera()
    {
         virtualCam.SetActive(false);
         fpsCam.SetActive(true);
    }

    public void UIEnable()
    {
        if (!uiShown)
        {
            miniGame.SetActive(true);
            //Debug.Log("mini game phong em");
            uiShown = true;
        }
    }

    public void UIDisable()
    {
        if (uiShown)
        {
            miniGame.SetActive(false);
            // GoPanel.SetActive(false);
            uiShown = false;
        }
    }
    //IEnumerator LoadUI()
    //{
    //       anim.SetTrigger("open");
      
    //        fpsCam.SetActive(false);
    //        virtualCam.SetActive(true);
        
    //    yield return new WaitForSeconds(2.5f);
    //    if (!uiShown)
    //    {
    //        miniGame.SetActive(true);
    //        //Debug.Log("mini game phong em");
    //        uiShown = true;
    //    }
        
    //}

    public void ExitMiniGame()
    {
        if (!hasEntered) return;
        hasEntered = false;
        inMiniGame = false;


        playerInput.enabled = true;

        starterInput.cursorInputForLook = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        //Debug.Log("vào exit game r ");
        GetComponent<BoxCollider>().enabled = false;

        AnimCloseBook();
        
    }

    
    //IEnumerator DisableUI()
    //{
    //    yield return new WaitForSeconds(1);

    //    if (uiShown)
    //    {
    //        miniGame.SetActive(false);
    //        // GoPanel.SetActive(false);
    //        uiShown = false;
    //    }


    //    virtualCam.SetActive(false);
    //    fpsCam.SetActive(true);

    //    yield return new WaitForSeconds(1);
    //    anim.SetTrigger("close");
    //}
}

