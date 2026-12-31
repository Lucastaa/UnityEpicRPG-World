using UnityEngine;

// Cho mỗi con vật bắt đầu animation ở một thời điểm và tốc độ khác nhau, để cả đàn không bay đều tăm tắp.
[RequireComponent(typeof(Animator))]
public class RandomAnimationStart : MonoBehaviour
{
    [SerializeField] private float minSpeed = 0.8f;
    [SerializeField] private float maxSpeed = 1.15f;

    private void Start()
    {
        Animator animator = GetComponent<Animator>();
        animator.speed = Random.Range(minSpeed, maxSpeed);
        animator.Play(0, 0, Random.value);
    }
}
