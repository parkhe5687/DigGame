using UnityEngine;

public class CeilingTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // 플레이어와 닿았을 때만 게임오버
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GameOver(); // 게임매니저의 GameOver 함수 호출
        }
    }
}