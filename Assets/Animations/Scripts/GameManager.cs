using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;       // 屏幕左上角 "Score: 0"
    public TextMeshProUGUI timerText;       // 屏幕正上方倒计时 "30"
    public MoleController[] moles;          // 9只地鼠的名单

 
    private int score = 0;                  // 当前得分
    private float gameTime = 35f;           // 剩余时间
    private bool isGameOver = false;        // 游戏结束了吗
    private float spawnTimer = 0f;          // 出地鼠的倒计时器（1秒出一只）

    void Awake()
    {
        // Awake比Start更早执行，适合初始化单例
        // this = 自己（当前GameManager）
        Instance = this;
    }

    void Start()
    {
        UpdateScoreUI(); 
        UpdateTimerUI();  
    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }

   
        if (isGameOver) return;

        //倒计时 
        gameTime -= Time.deltaTime;     // 每帧减少一丁点时间
        UpdateTimerUI();                // 更新屏幕上的数字
        if (gameTime <= 0)
        {
            gameTime = 0;
            isGameOver = true;           // 标记游戏结束
            timerText.text = "Time's Up!";     // 屏幕中间显示 "时间到！"
            scoreText.text = "Final Score: " + score;  // 左上角显示最终分数
            return;  // 结束，后面的代码不执行了
        }

        // 出地鼠 
        spawnTimer -= Time.deltaTime; 
        if (spawnTimer <= 0)
        {
            SpawnRandomMole();   // 随机抽一只地鼠冒出来
            spawnTimer = 1f;     // 重置：1秒后再出一只
        }
    }

    void SpawnRandomMole()
    {
        if (moles == null || moles.Length == 0) return;
        int randomIndex = Random.Range(0, moles.Length);
        moles[randomIndex].Show();
    }
    public void AddScore(int points)
    {
        // 游戏结束后不加分
        if (isGameOver) return;

        score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }
    void UpdateTimerUI()
    {
        // Mathf.CeilToInt() = 向上取整
        // 29.8 → 30, 0.3 → 1, 0.0 → 0
        timerText.text = Mathf.CeilToInt(gameTime).ToString();
    }
}
