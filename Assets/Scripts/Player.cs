using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;

    private ScoreManager score = new ScoreManager();
    private GameStateManager state = new GameStateManager(3);

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        transform.Translate(new Vector3(x, y, 0) * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Coin>() != null)
        {
            score.AddCoin();
            state.CoinCollected();
            Destroy(other.gameObject);
            Debug.Log("Score:" + score.Score);

            if (state.IsWon)
            {
                Debug.Log("You Win");
            }
        }
    }
}
