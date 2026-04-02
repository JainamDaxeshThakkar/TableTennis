using UnityEngine;

public class Goal : MonoBehaviour
{
    public enum GoalSide { Left, Right }
    public GoalSide goalSide;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Ball"))
            return;

        Debug.Log("Triggered: " + goalSide);

        if (goalSide == GoalSide.Left)
        {
            
            GameManager.Instance.Player2Scored();
        }
        else
        {
            
            GameManager.Instance.Player1Scored();
        }
    }
}
