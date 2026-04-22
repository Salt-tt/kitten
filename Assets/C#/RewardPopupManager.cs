using UnityEngine;
using TMPro;

public class RewardPopupManager : MonoBehaviour
{
    public static RewardPopupManager Instance;

    public GameObject rewardPopupRoot;
    public TextMeshProUGUI rewardText;

    private TaskItem currentTask;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        rewardPopupRoot.SetActive(false);
    }

    public void Show(TaskItem task, string text)
    {
        currentTask = task;
        rewardText.text = text;

        // 强制激活 自身 + 父物体
        rewardPopupRoot.SetActive(true);
        rewardPopupRoot.transform.parent.gameObject.SetActive(true);

    }

    public void OnCloseButtonClicked()
    {
        if (currentTask != null)
        {
            currentTask.OnRewardClaimed();
            currentTask = null;
        }
        rewardPopupRoot.SetActive(false);
    }
}