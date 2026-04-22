using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TaskItem : MonoBehaviour
{
    public Button btn_go;
    public Button btn_get;
    public Button btn_done;

    [Header("--- 任务奖励 ---")]
    public int addIntimacy;
    public int addCoin;
    public int addFull;
    public int addHealth;
    public int addClean;

    void Start()
    {
        btn_go.gameObject.SetActive(true);
        btn_get.gameObject.SetActive(false);
        btn_done.gameObject.SetActive(false);
    }

    public void Test_FinishTask()
    {
        btn_go.gameObject.SetActive(false);
        btn_get.gameObject.SetActive(true);
        btn_done.gameObject.SetActive(false);
    }

    public void OnGetRewardClicked()
    {
        string content = GetRewardDescription();
        RewardPopupManager.Instance.Show(this, content);
    }

    public void OnRewardClaimed()
    {
        // 强制获取实例，防止为空
        if (CatStatus.Instance != null)
        {
            Debug.Log($"发放奖励：金币 +{addCoin}，当前金币应变为：" + (CatStatus.Instance.coin + addCoin));

            CatStatus.Instance.AddIntimacy(addIntimacy);
            CatStatus.Instance.AddCoin(addCoin);
            CatStatus.Instance.AddFull(addFull);
            CatStatus.Instance.AddHealth(addHealth);
            CatStatus.Instance.AddClean(addClean);

            // 强制刷新一次UI
            CatStatus.Instance.UpdateAllUI();
        }

        btn_go.gameObject.SetActive(false);
        btn_get.gameObject.SetActive(false);
        btn_done.gameObject.SetActive(true);
    }

    public string GetRewardDescription()
    {
        string s = "恭喜获得奖励！\n";
        if (addIntimacy > 0) s += $"亲密 +{addIntimacy}\n";
        if (addCoin > 0) s += $"金币 +{addCoin}\n";
        if (addFull > 0) s += $"饱腹 +{addFull}\n";
        if (addHealth > 0) s += $"健康 +{addHealth}\n";
        if (addClean > 0) s += $"清洁 +{addClean}\n";
        return s;
    }
}