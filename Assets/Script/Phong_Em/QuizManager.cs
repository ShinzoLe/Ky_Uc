using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class QuizManager : MonoBehaviour
{
    public List<QuesAndAns> QnA;
    public GameObject[] options;
    public int currQues;

    public Text QuestionTxt;
    public GameObject QuizPannel;
    public GameObject GoPannel;

    private int totalQues = 0;
    private int score=0;
    public Text ScoreTxt;
   
    public static int manualCount = 0;
    public static bool isCLick = false;

    public static bool canPlay=false;

    [SerializeField] private MiniGameTrigger_em miniGameTrigger;

    public static bool isExisting = false;
    private void Start()
    {
        totalQues = QnA.Count;
        manualCount = 0;    
        canPlay = false;
        isExisting= false;
        isCLick = false;
        GoPannel.SetActive(false);
        generateQuestion();
    }

    private void Update()
    {
        if (manualCount >= 4)
        {
            AllowPlayOnce(); // tránh lặp lại liên tục mỗi fame
        }
        if (score >= 4 )
        {
            score = 4;
            StartCoroutine(ExitMiniGame());
        }

        if (isCLick)
        {
            for (int i = 0; i<options.Length; i++) 
             options[i].GetComponent<Button>().interactable = false;
        }else
        {
            for (int i = 0; i < options.Length; i++)
                options[i].GetComponent<Button>().interactable = true;
        }
    }

    public void AllowPlayOnce()
    {
        if (!canPlay && !isExisting)
            canPlay = true;
    }

    IEnumerator ExitMiniGame()
    {
        yield return new WaitForSeconds(1f);
        canPlay = false;
        miniGameTrigger.ExitMiniGame();
        
    }
    public void correct()
    {
        isCLick=true;
        StartCoroutine(LoadNext(1.5f));
    }
    IEnumerator LoadNext(float time)
    {
        yield return new WaitForSeconds(time);
        score ++;
        NextQues();
    }

    public void wrong()
    {
        isCLick = true;
        StartCoroutine(LoadGameWrong());
    }

    IEnumerator LoadGameWrong()
    {
        yield return new WaitForSeconds(2f);

        QuizPannel.SetActive(false);
        GoPannel.SetActive(true);

        ScoreTxt.text = score + "/" + totalQues;
        yield return new WaitForSeconds(2f);
        generateQuestion();
        QuizPannel.SetActive(true);
        GoPannel.SetActive(false);
    }
     void GameOver()
    {
        QuizPannel.SetActive(false);
        GoPannel.SetActive(true);
        ScoreTxt.text = score + "/" + totalQues;
        
    }
    void SetAns()
    {
        isCLick = false;
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().isCorrect = false;
            options[i].GetComponent<Image>().color = new Color32(60,60,60,255);
            
            options[i].transform.GetComponentInChildren<Text>().text = QnA[currQues].Ans[i];
            
            if (QnA[currQues].corrAns == i + 1)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;
            }
        }
    }


    void NextQues()
    {
        if (currQues < 4)
        {
            currQues++;
            if(currQues >= 4) return;
            QuestionTxt.text = QnA[currQues].Question;

            SetAns();
        }
        else
        {
            GameOver();
        }
    }

    void generateQuestion()
    {
        currQues = 0;
        score = 0;
        QuestionTxt.text = QnA[currQues].Question;

        SetAns();

        // QnA.RemoveAt(currQues);
    }
}
