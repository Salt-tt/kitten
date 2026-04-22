using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CatStatus : MonoBehaviour
{
    public static CatStatus Instance;

    [Header("猫咪基础数值")]
    public int intimacy;
    public int coin;
    public int full;
    public int health;
    public int clean;

    [Header("亲密度等级")]
    public int level = 1;
    public int baseExp = 50;
    public float expMultiplier = 1.3f;

    [Header("数值衰减速度（秒/每次-1）")]
    public float fullDecaySec = 20f;
    public float cleanDecaySec = 25f;
    public float healthDecaySec = 10f;

    [Header("UI 进度条 (Max Value = 100)")]
    public Slider sliderFull;
    public Slider sliderHealth;
    public Slider sliderClean;

    [Header("数值文本（xx/100）")]
    public TextMeshProUGUI textFull;
    public TextMeshProUGUI textHealth;
    public TextMeshProUGUI textClean;
    public TextMeshProUGUI textIntimacy;

    [Header("其他文本")]
    public TextMeshProUGUI textCoin;
    public TextMeshProUGUI textLevel;

    [Header("健康警告面板")]
    public GameObject warningPanel;
    public TextMeshProUGUI warningText;

    // 三个预警标记：只弹一次
    private bool hasWarned_health;
    private bool hasWarned_full;
    private bool hasWarned_clean;

    private float fullTimer;
    private float cleanTimer;
    private float healthTimer;

    void Awake()
    {
        Instance = this;
        LoadData();
    }

    void Start()
    {
        UpdateAllUI();
        if (warningPanel != null) warningPanel.SetActive(false);
    }

    void Update()
    {
        // 饱腹衰减
        fullTimer += Time.deltaTime;
        if (fullTimer >= fullDecaySec && full > 0)
        {
            full = Mathf.Max(0, full - 1);
            fullTimer = 0;
            UpdateAllUI();
            SaveData();
        }

        // 清洁衰减
        cleanTimer += Time.deltaTime;
        if (cleanTimer >= cleanDecaySec && clean > 0)
        {
            clean = Mathf.Max(0, clean - 1);
            cleanTimer = 0;
            UpdateAllUI();
            SaveData();
        }

        // 健康衰减（饱腹0 或 清洁0 就掉）
        if (full <= 0 || clean <= 0)
        {
            healthTimer += Time.deltaTime;
            if (healthTimer >= healthDecaySec && health > 0)
            {
                health = Mathf.Max(0, health - 1);
                healthTimer = 0;
                UpdateAllUI();
                SaveData();
            }
        }

        // ==============================
        // 三项低数值预警（都只弹一次）
        // ==============================
        CheckWarning();
    }

    void CheckWarning()
    {
        // 如果面板已经打开，不重复弹
        if (warningPanel.activeSelf) return;

        // 1. 健康 < 20
        if (health < 20 && !hasWarned_health)
        {
            hasWarned_health = true;
            ShowWarning("猫咪健康危险！请尽快照顾！");
        }

        // 2. 饱腹 < 20
        else if (full < 20 && !hasWarned_full)
        {
            hasWarned_full = true;
            ShowWarning("猫咪饱腹值过低！请尽快投喂！");
        }

        // 3. 清洁 < 20
        else if (clean < 20 && !hasWarned_clean)
        {
            hasWarned_clean = true;
            ShowWarning("猫咪清洁度过低！请尽快清洁！");
        }
    }

    // 统一显示警告（字体不变）
    void ShowWarning(string text)
    {
        if (warningPanel != null && warningText != null)
        {
            warningPanel.SetActive(true);
            warningText.text = text;
            warningText.SetAllDirty();
        }
    }

    // 点击确定关闭警告
    public void CloseWarningPanel()
    {
        if (warningPanel != null)
            warningPanel.SetActive(false);
    }

    // ==============================
    // 数值恢复后，允许再次预警
    // ==============================
    public void AddFull(int value)
    {
        full = Mathf.Min(100, full + value);
        if (full >= 20) hasWarned_full = false;
        UpdateAllUI();
        SaveData();
    }

    public void AddClean(int value)
    {
        clean = Mathf.Min(100, clean + value);
        if (clean >= 20) hasWarned_clean = false;
        UpdateAllUI();
        SaveData();
    }

    public void AddHealth(int value)
    {
        health = Mathf.Min(100, health + value);
        if (health >= 20) hasWarned_health = false;
        UpdateAllUI();
        SaveData();
    }

    // ==============================
    // 下面是你原来的代码，完全不动
    // ==============================
    public int GetNeedExp()
    {
        return Mathf.RoundToInt(baseExp * Mathf.Pow(expMultiplier, level - 1));
    }

    public void AddIntimacy(int value)
    {
        intimacy += value;

        while (intimacy >= GetNeedExp() && level < 999)
        {
            intimacy -= GetNeedExp();
            level++;
        }

        UpdateAllUI();
        SaveData();
    }

    public void AddCoin(int value)
    {
        coin += value;
        UpdateAllUI();
        SaveData();
    }

    public void UpdateAllUI()
    {
        if (sliderFull != null) sliderFull.value = full;
        if (sliderHealth != null) sliderHealth.value = health;
        if (sliderClean != null) sliderClean.value = clean;

        if (textFull != null) textFull.text = $"{full}/100";
        if (textHealth != null) textHealth.text = $"{health}/100";
        if (textClean != null) textClean.text = $"{clean}/100";
        if (textIntimacy != null) textIntimacy.text = $"{intimacy}/{GetNeedExp()}";

        if (textCoin != null) textCoin.text = "金币: " + coin;
        if (textLevel != null) textLevel.text = "Lv." + level;
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("Cat_Intimacy", intimacy);
        PlayerPrefs.SetInt("Cat_Coin", coin);
        PlayerPrefs.SetInt("Cat_Full", full);
        PlayerPrefs.SetInt("Cat_Health", health);
        PlayerPrefs.SetInt("Cat_Clean", clean);
        PlayerPrefs.SetInt("Cat_Level", level);
    }

    void LoadData()
    {
        intimacy = PlayerPrefs.GetInt("Cat_Intimacy", 0);
        coin = PlayerPrefs.GetInt("Cat_Coin", 0);
        full = PlayerPrefs.GetInt("Cat_Full", 50);
        health = PlayerPrefs.GetInt("Cat_Health", 80);
        clean = PlayerPrefs.GetInt("Cat_Clean", 50);
        level = PlayerPrefs.GetInt("Cat_Level", 1);
    }

    public void ClearSave()
    {
        PlayerPrefs.DeleteAll();
        LoadData();
        UpdateAllUI();
    }
}