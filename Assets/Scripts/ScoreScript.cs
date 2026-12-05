using TMPro;
using UnityEngine;

public class ScoreScript : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI scoreText;
   private int score = 0;

   public void AddScore()
   {
      score++;
      scoreText.text = score.ToString();
   }
}
