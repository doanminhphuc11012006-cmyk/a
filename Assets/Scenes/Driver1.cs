using System.Collections;
using UnityEngine;

public class Driver1 : MonoBehaviour
{
    [SerializeField] float steerSpeed = 0.9f;
    [SerializeField] float normalSpeed = 0.09f;
    [SerializeField] float boostSpeed = 0.15f;
    [SerializeField] float boostDuration = 3f;

    [Header("Giao hàng")]
    [SerializeField] string packageTag = "package";
    [SerializeField] string locationTag = "location";

    // GuideArrow đọc biến này để biết chỉ tới gói hàng hay tới điểm giao
    public bool HasPackage { get; private set; }

    float moveSpeed;
    Coroutine boostRoutine;

    void Start()
    {
        moveSpeed = normalSpeed;
    }

    void Update()
    {
        float changeSteer = Input.GetAxis("Horizontal") * steerSpeed * Time.deltaTime;
        float changeMove = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        transform.Translate(changeMove, 0, 0);
        transform.Rotate(0, 0, -changeSteer);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("boster"))
        {
            if (boostRoutine != null) StopCoroutine(boostRoutine);
            boostRoutine = StartCoroutine(BoostCoroutine());
        }
        else if (other.CompareTag(packageTag) && !HasPackage)
        {
            HasPackage = true;
            Destroy(other.gameObject);   // gói hàng biến mất khi nhặt
        }
        else if (other.CompareTag(locationTag) && HasPackage)
        {
            HasPackage = false;          // giao hàng xong
            Debug.Log("Giao hàng thành công!");
        }
    }

    IEnumerator BoostCoroutine()
    {
        moveSpeed = boostSpeed;
        yield return new WaitForSeconds(boostDuration);
        moveSpeed = normalSpeed;
        boostRoutine = null;
    }
}
