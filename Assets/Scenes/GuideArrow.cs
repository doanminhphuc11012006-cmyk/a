using UnityEngine;

public class GuideArrow : MonoBehaviour
{
    [SerializeField] Driver1 driver;                 // kéo xe vào đây
    [SerializeField] string packageTag = "package";
    [SerializeField] string locationTag = "location";
    [SerializeField] float distanceFromCar = 1.5f;   // mũi tên cách xe bao xa
    [SerializeField] float rotationOffset = 0f;      // chỉnh nếu hình mũi tên không hướng sang phải

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (driver == null) driver = FindFirstObjectByType<Driver1>();
    }

    void LateUpdate()
    {
        if (driver == null) return;

        // Chưa có hàng -> chỉ tới gói hàng gần nhất. Có hàng -> chỉ tới điểm giao.
        Transform target = driver.HasPackage
            ? FindNearest(locationTag)
            : FindNearest(packageTag);

        if (target == null)
        {
            sr.enabled = false;   // không còn mục tiêu thì ẩn mũi tên
            return;
        }
        sr.enabled = true;

        Vector2 carPos = driver.transform.position;
        Vector2 dir = (Vector2)target.position - carPos;
        if (dir.sqrMagnitude < 0.01f) return;
        dir.Normalize();

        Vector2 pos = carPos + dir * distanceFromCar;
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotationOffset);
    }

    Transform FindNearest(string tag)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        Transform best = null;
        float bestDist = float.MaxValue;
        foreach (GameObject go in objs)
        {
            float d = ((Vector2)go.transform.position - (Vector2)driver.transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = go.transform; }
        }
        return best;
    }
}
