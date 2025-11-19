using System.Collections;

using UnityEngine;
using UnityEngine.UI;


public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;
    public QuizLevel[] Quiz;
    public GameObject[] options;
    public int currQuiz=0;
    public int currQues;



    public Text QuestionTxt;
    public Text QuizNameTxt;
    public GameObject QuizPannel;
    public GameObject GoPannel;

    private int totalQuiz = 0;
    private int score = 0; // dùng để đếm số câu hỏi trong bài tập đã làm, dell bt đặt tên j phù hợp
    public Text QuizTxt; // này để hiển thị số câu hỏi đã làm ( đặt xong quên não cá vàng) 
    private int d = 0;

    public static int manualCount = 0;
    public static bool isCLick = false;

    public static bool canPlay = false;

    [SerializeField] private MiniGameTrigger_em miniGameTrigger;

    public static bool isExisting = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        totalQuiz = Quiz.Length;
        manualCount = 0;
        canPlay = false;
        isExisting = false;
        isCLick = false;


        generateQuestion();
        GoPannel.SetActive(false);

    }

    private void Update()
    {
        //  Debug.Log("is Click "+isCLick);
        if (manualCount >= 4)
        {
            AllowPlayOnce(); // tránh lặp lại liên tục mỗi fame
        }

        //if (currQuiz >= Quiz.Length)
        //{
        //    currQuiz = Quiz.Length;
        //    if (d == 0)
        //    {
        //        GameOver();
        //        d++;
        //    }
        //    else return;
        //}

        // khóa nút khi đã chọn rồi không cho khóa nữa nha cha
        if (isCLick)
        {
            for (int i = 0; i < options.Length; i++)
                options[i].GetComponent<Button>().interactable = false;
        }
        else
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
        canPlay = false;
        isExisting=true;
        yield return new WaitForSeconds(2f);
        Debug.Log("co chay delay over ");
        GoPannel.SetActive(false);
        miniGameTrigger.ExitMiniGame();

    }
    public void correct()
    {
        isCLick = true;

        StartCoroutine(LoadNext(2f));
    }
    IEnumerator LoadNext(float time)
    {
        yield return new WaitForSeconds(time);
        score++;
        //Debug.Log("score: "+score);
        NextQues();
    }

    public void wrong()
    {
        isCLick = true;
        StartCoroutine(LoadGameWrong());
    }

    IEnumerator LoadGameWrong()
    {
        yield return new WaitForSeconds(1.2f);

        QuizPannel.SetActive(false);
        GoPannel.SetActive(true);

        QuizTxt.text = "Số bài tập đã làm " + currQuiz + "/" + totalQuiz;
        yield return new WaitForSeconds(1.2f);
        GoPannel.SetActive(false);
        miniGameTrigger.AnimCloseBook();

        yield return new WaitForSeconds(3f);
        generateQuestion();
        miniGameTrigger.AnimOpenBook();


        //QuizPannel.SetActive(true);
    }
    void GameOver()
    {
        QuizPannel.SetActive(false);
        QuizTxt.text = "Đã hoàn thành " + totalQuiz + "/" + totalQuiz;
        GoPannel.SetActive(true);
        StartCoroutine(ExitMiniGame());

    }
    void SetAns()
    {
        isCLick = false;
        for (int i = 0; i < Quiz.Length; i++)
        {
            if (currQuiz == Quiz[i].id) // tìm bài tập hiện tại
            {
                foreach (var item in Quiz[i].quesAndans) // tìm câu hỏi của bài tập hiện tại
                {
                    if (currQues == item.idQues)
                    {
                        for (int j = 0; j < options.Length; j++)
                        {

                            options[j].GetComponent<AnswerScript>().isCorrect = false;
                            // options[j].GetComponent<Image>().color = new Color32(60, 60, 60, 0);
                            options[j].GetComponentInChildren<Text>().color = new Color32(255, 255, 255, 255);

                            options[j].transform.GetComponentInChildren<Text>().text = Quiz[currQuiz].quesAndans[currQues].Ans[j];

                            if (Quiz[currQuiz].quesAndans[currQues].corrAns == j + 1)
                            {
                                options[j].GetComponent<AnswerScript>().isCorrect = true;
                            }
                        }

                    }

                }
            }
        }
    }


    void NextQues()
    {
        if (currQuiz < Quiz.Length)
        {
            NextQuiz();



            if (score <= Quiz[currQuiz].quesAndans.Length)
            {
                currQues = score;
            }
            QuestionTxt.text = Quiz[currQuiz].quesAndans[currQues].Question;
            QuizNameTxt.text = Quiz[currQuiz].nameAssignment;
            SetAns();
        }


    }

    void NextQuiz()
    {
        if (score >= 4)
        {
            score = 0;
            currQuiz++;
            StartCoroutine(AnimLoadNextQuiz(3f));
        }
        else return;

    }

    IEnumerator AnimLoadNextQuiz(float delay)
    {
        if (currQuiz >= Quiz.Length)
        {
            GameOver();
        }
        else
        {
            QuizPannel.SetActive(false);
            miniGameTrigger.AnimCloseBook();
            yield return new WaitForSeconds(delay);
            miniGameTrigger.AnimOpenBook();
        }
    }

    void generateQuestion()
    {

        currQuiz = 0;
        score = 0;
        currQues = 0;
        QuestionTxt.text = Quiz[currQuiz].quesAndans[currQues].Question;
        QuizNameTxt.text = Quiz[currQuiz].nameAssignment;
        SetAns();

    }
}
