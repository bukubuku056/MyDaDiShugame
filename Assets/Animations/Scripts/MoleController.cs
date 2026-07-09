using UnityEngine;
public class MoleController : MonoBehaviour
{

    private Animator anim;                    // 播放MoleShow/MoleHide动画
    private SpriteRenderer spriteRenderer;    // 控制显示/隐藏
    private bool isUp = false;                // 判断地鼠是否冒出来
    private float showTimer = 0f;             // 冒出来多久了

    void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // enabled = false → 地鼠完全看不见（不渲染）
        spriteRenderer.enabled = false;
    }

    void Update()
    {
        if (isUp)
        {
            showTimer += Time.deltaTime;     // Time.deltaTime = 这一帧花了多少秒
                                              // 每帧累加，1秒后 showTimer≈1.0

            // 冒出来超过1.5秒  自动缩回去
            if (showTimer > 1.5f)
            {
                Hide();
            }
        }
    }

  
    public void Show()
    {
     
        if (isUp) return;
        isUp = true;
        showTimer = 0f;  // 重置计时器

        // 地鼠显示在屏幕上
        spriteRenderer.enabled = true;

        // 播放MoleShow动画
        anim.SetTrigger("Show");
    }

   
    void Hide()
    {
        if (!isUp) return;
        isUp = false;

        // 播放MoleHide动画
        anim.SetTrigger("Hide");

        // 3. Invoke("方法名", 延迟秒数) = 定时炸弹
        // 0.3秒后自动调用 DisableRenderer()，等动画播完再彻底隐藏
        Invoke("DisableRenderer", 0.3f);
    }

    /// <summary>
    /// 彻底关掉地鼠的显示（由Invoke在0.3秒后自动调用）
    /// </summary>
    void DisableRenderer()
    {
        spriteRenderer.enabled = false;
    }

    void OnMouseDown()
    {
        if (!isUp) return;
        GetComponent<AudioSource>().Play();
        Hide();
        GameManager.Instance.AddScore(1);
    }
}
