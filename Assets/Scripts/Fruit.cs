using UnityEngine;

public class Fruit : MonoBehaviour
{
    // このフルーツの数字（画像に書いてある数）
    // 例）Fruit_2 → 2, Fruit_4 → 4, ..., Fruit_4096 → 4096
    public int value = 2;

    // 合体したときに生成する「次のフルーツ」のプレハブ
    // 例）Fruit_2 の nextFruitPrefab に Fruit_4 をセットしておく
    public Fruit nextFruitPrefab;

    // 同じ衝突で二重に合体しないようにするフラグ
    bool merged = false;

    // どこかで数字が欲しい時用のヘルパー
    public int GetNumber()
    {
        return value;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 相手が Fruit を持っているか調べる
        Fruit other = collision.gameObject.GetComponent<Fruit>();

        // 相手も Fruit で、数字が同じ、しかもどちらもまだ合体していないときだけ
        if (other != null &&
            other.value == value &&
            !merged && !other.merged)
        {
            // これから合体処理をするのでロック
            merged = true;
            other.merged = true;

            // 2つの真ん中の位置
            Vector3 newPos = (transform.position + other.transform.position) / 2f;

            Fruit newFruit = null;

            // 次のフルーツのプレハブが設定されていれば生成
            if (nextFruitPrefab != null)
            {
                newFruit = Instantiate(nextFruitPrefab, newPos, Quaternion.identity);

                // ★ スコア加算（2048っぽく「新しい数字」をそのまま加点）
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(newFruit.value);
                }
            }

            // 古い2つを消す
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
