using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI; // UI 요소를 사용하기 위해 필요

public class GameManager : MonoBehaviour
{
    // 싱글톤 패턴: 어디서든 GameManager에 쉽게 접근
    public static GameManager Instance { get; private set; }

    public Tilemap tilemap; // 파괴할 타일맵 (유니티 에디터에서 연결)

    // --- 게임 상태 변수 ---
    public int score = 0;
    public int digCount = 50; // 요청하신 50번

    // --- UI 요소 (유니티 에디터에서 연결) ---
    public Text scoreText;
    public Text digCountText;
    // public Slider digBar; // 슬라이더 (게이지 바)

    public bool isGameOver = false;
    public GameObject gameOverPanel; // UI 패널 연결

    void Awake()
    {
        // 싱글톤 설정
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateUI();
    }

    // 블록 파괴 시 호출될 함수
    public void OnBlockDug()
    {
        score += 1;
        digCount -= 1;
        UpdateUI();
    }

    // 채굴이 가능한지 확인
    public bool CanDig()
    {
        return digCount > 0;
    }

    // UI 업데이트
    void UpdateUI()
    {
        scoreText.text = score.ToString();
        digCountText.text = $"{digCount}/50";

        // 슬라이더 업데이트 (최대값 50 기준)
        // if(digBar != null)
        // {
        //     digBar.value = (float)digCount / 50.0f;
        // }
    }
    

    public void GameOver()
    {
        isGameOver = true;
        Debug.Log("게임 오버!");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        // 시간을 멈추고 싶다면:
        // Time.timeScale = 0; 
    }
}