using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIModeSwitch : MonoBehaviour
{
    [Header("主界面")]
    public GameObject normalUI;

    [Header("互动界面（初始禁用）")]
    public GameObject interactiveUI;

    [Header("黑色全屏遮罩")]
    public Image fadeImage;

    [Header("渐变速度")]
    public float fadeSpeed = 1.2f;

    private bool isInteractive = false;

    void Start()
    {
        // 初始透明
        Color c = fadeImage.color;
        c.a = 0;
        fadeImage.color = c;
    }

    // 点击猫咪 → 进入互动模式
    public void OnClickCat()
    {
        if (isInteractive) return;
        StartCoroutine(EnterInteractive());
    }

    // 点击互动界面返回按钮 → 回到主界面
    public void OnClickBackToMain()
    {
        if (!isInteractive) return;
        StartCoroutine(ExitToNormal());
    }

    IEnumerator EnterInteractive()
    {
        // 渐黑
        Color c = fadeImage.color;
        while (c.a < 1)
        {
            c.a += Time.deltaTime * fadeSpeed;
            fadeImage.color = c;
            yield return null;
        }

        // 切换界面
        normalUI.SetActive(false);
        interactiveUI.SetActive(true);

        // 渐显
        while (c.a > 0)
        {
            c.a -= Time.deltaTime * fadeSpeed;
            fadeImage.color = c;
            yield return null;
        }

        isInteractive = true;
    }

    IEnumerator ExitToNormal()
    {
        // 渐黑
        Color c = fadeImage.color;
        while (c.a < 1)
        {
            c.a += Time.deltaTime * fadeSpeed;
            fadeImage.color = c;
            yield return null;
        }

        // 切回主界面
        interactiveUI.SetActive(false);
        normalUI.SetActive(true);

        // 渐显
        while (c.a > 0)
        {
            c.a -= Time.deltaTime * fadeSpeed;
            fadeImage.color = c;
            yield return null;
        }

        isInteractive = false;
    }
}