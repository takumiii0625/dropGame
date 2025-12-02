using UnityEngine;
using System.Collections;
using TMPro; 

public class FruitSpawner : MonoBehaviour
{
    // 出したいフルーツのプレハブ（小・中・大 など）
    public Fruit[] fruitPrefabs;

    // X位置の制限（左端・右端）
    public float minX = -2.3f;
    public float maxX = 2.3f;

    public float spawnDelay = 1.0f;  // 次のフルーツを出すまでの待ち時間

    bool isWaitingNext = false;   // 次のフルーツ待ち中かどうか

    // 今、プレイヤーが操作中のフルーツ
    Fruit currentFruit;

    // ★ 次に出すフルーツのインデックス
    int nextIndex = 0;

    // ★ 画面に「次のフルーツ」を表示するための SpriteRenderer
    public SpriteRenderer nextFruitRenderer;
    public TextMeshProUGUI nextNumberText;

    void Start()
    {
        // ★ 最初に「次のフルーツ」を決めておく
        nextIndex = Random.Range(0, fruitPrefabs.Length);

        // ゲーム開始時に最初のフルーツを出す
        SpawnNewFruit();
    }

    void Update()
    {
        // 次のフルーツが出るまでの待ち時間なら一切操作させない
        if (isWaitingNext) return;

        // ===== 移動：指（マウス）を押している間、そのXに追従 =====
        if (Input.GetMouseButton(0))
        {
            // 画面上の座標 → ワールド座標に変換
            Vector3 screenPos = Input.mousePosition;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

            // Xだけ使う。左右の限界を超えないようClamp
            float clampedX = Mathf.Clamp(worldPos.x, minX, maxX);

            Vector3 pos = currentFruit.transform.position;
            pos.x = clampedX;
            currentFruit.transform.position = pos;
        }

        // （エディタ用のオマケ：キーボードでも少し動かせる）
        float key = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(key) > 0.01f)
        {
            Vector3 pos = currentFruit.transform.position;
            pos.x += key * 3f * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            currentFruit.transform.position = pos;
        }

        // ===== 落下：指（マウス）を離した瞬間に落とす =====
        if (Input.GetMouseButtonUp(0) || Input.GetKeyDown(KeyCode.Space))
        {
            DropCurrentFruit();
        }
    }

    // 今の nextIndex のフルーツを出す
    void SpawnNewFruit()
    {
        // ① 今の nextIndex のフルーツを実際に出す
        Fruit prefab = fruitPrefabs[nextIndex];

        Vector3 pos = transform.position;
        currentFruit = Instantiate(prefab, pos, Quaternion.identity);

        Rigidbody2D rb = currentFruit.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;

        // ② 次に出すフルーツを新しく抽選
        nextIndex = Random.Range(0, fruitPrefabs.Length);
        Fruit nextPrefab = fruitPrefabs[nextIndex];

        // ③ プレビュー用スプライト＆色を更新
        if (nextFruitRenderer != null)
        {
            var sr = fruitPrefabs[nextIndex].GetComponent<SpriteRenderer>();

            // 画像
            nextFruitRenderer.sprite = sr.sprite;
            // 色
            nextFruitRenderer.color = sr.color;
            // 大きさも合わせたいなら
            nextFruitRenderer.transform.localScale = sr.transform.localScale;
        }
        // ④ プレビュー用「数字」を更新 ★ここが追加ポイント
        if (nextNumberText != null)
        {
            var fruit = nextPrefab.GetComponent<Fruit>();
            if (fruit != null)
            {
                nextNumberText.text = fruit.value.ToString();
            }
        }

        Debug.Log($"Next index = {nextIndex}, sprite = {nextFruitRenderer.sprite}, color = {nextFruitRenderer.color}");
    }




    // 今操作中のフルーツを落とす
    void DropCurrentFruit()
    {
        if (currentFruit == null) return;

        Rigidbody2D rb = currentFruit.GetComponent<Rigidbody2D>();
        if (rb == null) return;   // 念のため
        rb.bodyType = RigidbodyType2D.Dynamic;   // 重力ONにして落とす

        // もう操作対象ではないので null
        currentFruit = null;

        // 次のフルーツを出す準備（待ち時間付き）
        StartCoroutine(SpawnAfterDelay());
    }


    IEnumerator SpawnAfterDelay()
    {
        isWaitingNext = true;   

        yield return new WaitForSeconds(spawnDelay);

        SpawnNewFruit();

        isWaitingNext = false;  

    }
}