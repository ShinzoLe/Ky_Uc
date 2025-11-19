using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnswerScript : MonoBehaviour
{
    public bool isCorrect =false;
    public QuizManager quizManager;

   

   
    public void Answer()
    {
       
      //  Debug.Log("da vao");
        if (isCorrect)
        {

            // hiện màu xanh
            GetComponentInChildren<Text>().color = new Color32(0, 255, 0, 255);

              // Debug.Log("Đúng r");

            quizManager.correct();
         
        }
        else
        {
            // hiện màu đỏ
            GetComponentInChildren<Text>().color = new Color32(255, 0, 0, 255);
           // Debug.Log("Sai r");

            quizManager.wrong();
        }
    }

   

}
