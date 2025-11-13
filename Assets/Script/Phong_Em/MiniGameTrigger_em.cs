using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniGameTrigger_em : MonoBehaviour
{
    [SerializeField] private GameObject annoucedText;
    [SerializeField] private GameObject miniGame;

    public GameObject player;
    private PlayerInput playerInput;
    private StarterAssetsInputs starterInput;
    public bool inMiniGame;
    public bool hasEntered = false;
    private bool uiShown = false;
    private Animator anim;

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
                    anim.SetTrigger("open");
                    if (!hasEntered && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1)
                    {
                        inMiniGame = true;
                        EnterMiniGame();
                    }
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
            ExitMiniGame();
         
        }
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
        StartCoroutine(LoadUI());
    }
    // có sử dụng trong invoke kìa cha ơi quên quài
    IEnumerator LoadUI()
    {
        yield return new WaitForSeconds(2f);
        if (!uiShown)
        {
            miniGame.SetActive(true);
            //Debug.Log("mini game phong em");
            uiShown = true;
        }
    }

    public void ExitMiniGame()
    {
        if (!hasEntered) return;
        hasEntered = false;
        inMiniGame = false;


        playerInput.enabled = true;

        starterInput.cursorInputForLook = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("vào exit game r ");
        GetComponent<BoxCollider>().enabled = false;
        StartCoroutine(DisableUI());
        anim.SetTrigger("close");
    }
    IEnumerator DisableUI()
    {
        yield return new WaitForSeconds(1);

        if (uiShown)
        {
            miniGame.SetActive(false);
            uiShown = false;
        }
    }
}

