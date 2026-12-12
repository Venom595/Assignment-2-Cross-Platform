using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;

    private ScoreManager score = new ScoreManager();
    private GameStateManager state = new GameStateManager(3);
    private LivesSystem lives = new LivesSystem(3);
    private bool gameOver = false;

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        transform.Translate(new Vector3(x, y, 0) * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (gameOver)
        {
            return;
        }

        if (other.GetComponent<Coin>() != null)
        {
            score.AddCoin();
            state.CoinCollected();
            Destroy(other.gameObject);
            Debug.Log("Score:" + score.Score);

            if (state.IsWon)
            {
                Debug.Log("You Win!");
                gameOver = true;
            }
        }
        else if (other.GetComponent<Hazard>() != null)
        {
            lives.LoseLife();
            Debug.Log("Lives: " + lives.Lives);

            if (lives.Lives == 0)
            {
                Debug.Log("Game Over!");
                gameOver = true;
            }
        }
    }
}
