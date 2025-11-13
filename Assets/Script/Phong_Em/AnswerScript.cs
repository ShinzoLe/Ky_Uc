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
       
        Debug.Log("da vao");
        if (isCorrect)
        {
            
            GetComponent<Image>().color= new Color32(0,255,0,255);
            Debug.Log("Đúng r");
     
            quizManager.correct();
        }
        else
        {
            
            GetComponent<Image>().color = new Color32(255, 0, 0, 255);
            Debug.Log("Sai r");

            quizManager.wrong();
        }
    }

    IEnumerator Delay(float time)
    {
        yield return new WaitForSeconds(time);  
    }

}
