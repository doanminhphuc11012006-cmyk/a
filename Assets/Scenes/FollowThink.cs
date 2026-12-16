using UnityEngine;

public class FollowThink : MonoBehaviour
{
    [SerializeField] GameObject followThink;

    void LateUpdate()
    {
        transform.position =  followThink.transform.position + new Vector3(0, 0, -10);
    }
}
