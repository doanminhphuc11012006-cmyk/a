using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    [Header("Vật phẩm cần spawn (gói hàng, tia sét, ghim vị trí...)")]
    public GameObject[] prefabs;

    [Header("Vùng xuất hiện")]
    public BoxCollider2D area;

    [Header("Cài đặt")]
    public int countPerPrefab = 1;      // mỗi loại luôn có tối đa mấy cái trên map
    public float respawnDelay = 3f;     // sau khi bị nhặt/biến mất, đợi bao lâu thì xuất hiện lại
    public float minDistance = 1.5f;    // khoảng cách tối thiểu giữa các vật phẩm

    // Mỗi prefab có một danh sách các bản đang tồn tại trên map
    readonly Dictionary<GameObject, List<GameObject>> alive = new Dictionary<GameObject, List<GameObject>>();
    // Số bản đang chờ xuất hiện lại của từng prefab
    readonly Dictionary<GameObject, int> pending = new Dictionary<GameObject, int>();

    void Start()
    {
        if (area == null) area = GetComponent<BoxCollider2D>();

        foreach (GameObject prefab in prefabs)
        {
            alive[prefab] = new List<GameObject>();
            pending[prefab] = 0;
            for (int i = 0; i < countPerPrefab; i++)
                SpawnOne(prefab);
        }
    }

    void Update()
    {
        foreach (GameObject prefab in prefabs)
        {
            List<GameObject> list = alive[prefab];

            // Vật phẩm bị Destroy sẽ thành null -> loại khỏi danh sách và lên lịch spawn lại
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == null)
                {
                    list.RemoveAt(i);
                    pending[prefab]++;
                    StartCoroutine(RespawnAfterDelay(prefab));
                }
            }
        }
    }

    IEnumerator RespawnAfterDelay(GameObject prefab)
    {
        yield return new WaitForSeconds(respawnDelay);
        pending[prefab]--;
        SpawnOne(prefab);
    }

    void SpawnOne(GameObject prefab)
    {
        Vector2 pos = GetRandomPosition();
        GameObject go = Instantiate(prefab, pos, Quaternion.identity);
        alive[prefab].Add(go);
    }

    Vector2 GetRandomPosition()
    {
        Bounds b = area.bounds;
        Vector2 pos = b.center;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            pos = new Vector2(
                Random.Range(b.min.x, b.max.x),
                Random.Range(b.min.y, b.max.y));

            bool tooClose = false;
            foreach (var list in alive.Values)
            {
                foreach (GameObject go in list)
                {
                    if (go != null && Vector2.Distance(go.transform.position, pos) < minDistance)
                    {
                        tooClose = true;
                        break;
                    }
                }
                if (tooClose) break;
            }
            if (!tooClose) break;
        }
        return pos;
    }
}