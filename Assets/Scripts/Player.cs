using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public TMP_Text messageText;

    private ScoreManager score = new ScoreManager();
    private GameStateManager state = new GameStateManager(3);
    private LivesSystem lives = new LivesSystem(3);
    private bool gameOver = false;

    void Update()
    {
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(0))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        transform.Translate(new Vector3(x, y, 0) * speed * Time.deltaTime);

        if (Input.GetMouseButton(0))
        {
            Vector3 target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            target.z = 0;
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }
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
                messageText.text = "You Win \nPress R Or Tap The Screen To Restart";
                gameOver = true;
            }
        }
        else if (other.GetComponent<Hazard>() != null)
        {
            lives.LoseLife();
            Debug.Log("Lives: " + lives.Lives);

            if (lives.Lives == 0)
            {
                messageText.text = "Game Over \nPress R OR Tap The Screen To Restart";
                gameOver = true;
            }
        }
    }
}
