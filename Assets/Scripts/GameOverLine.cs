using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverLine : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Fruit 以外は無視
        var fruit = other.GetComponent<Fruit>();
        if (fruit == null) return;

        var rb = other.attachedRigidbody;
        if (rb == null) return;

        // 下向きに落ちてトリガーに入ったときだけゲームオーバー
        if (rb.linearVelocity.y < -0.01f)
        {
            Debug.Log("Game Over! （箱からこぼれた）");

            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.name);
        }
    }
}
