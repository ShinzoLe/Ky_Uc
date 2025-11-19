using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Quiz",menuName ="Quiz/Quiz Object")]

public class QuizLevel : ScriptableObject
{
    public  int id;
    public string nameAssignment;
    public QuesAndAns[] quesAndans;
}
