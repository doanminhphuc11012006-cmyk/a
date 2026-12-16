using UnityEngine;

public class CollisionEnte : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other) {
        Debug.Log("HIt");
    }
    bool hasPakage = false;
    [SerializeField] float destroyDelay = 0.5f;
    [SerializeField] Color32 hasPackageColor = new Color32(1, 1, 1,1);
    [SerializeField] Color32 noPackageColor = new Color32(1,1,1,1);
    [SerializeField] SpriteRenderer spriteRenderer = null;
    private void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "package" && !hasPakage) {
            Debug.Log("Có hàng");
            hasPakage = true;
            Destroy(other.gameObject, destroyDelay);
            spriteRenderer.color = hasPackageColor;
    
        }
        if(other.tag == "location" && hasPakage) {
            Debug.Log("về đích");
            hasPakage = false;
            Destroy(other.gameObject, destroyDelay);
            spriteRenderer.color = noPackageColor;
            
        }
}
}
