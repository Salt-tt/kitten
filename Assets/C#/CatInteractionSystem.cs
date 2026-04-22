using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Windows.Kinect;

public class CatInteractionSystem : MonoBehaviour
{
    // 修复正确单例
    public static CatInteractionSystem Instance;

    [Header("互动面板")]
    public GameObject panel;
    public Slider progressBar;
    public TextMeshProUGUI tipText;

    [Header("猫咪动画")]
    public Animator catAnim;

    [Header("需要持续时间")]
    public float needHoldTime = 3f;

    private KinectSensor sensor;
    private BodyFrameReader bodyReader;
    private Body[] bodies;

    private float currentHoldTime;
    private bool isComplete;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        sensor = KinectSensor.GetDefault();
        if (sensor != null)
        {
            bodyReader = sensor.BodyFrameSource.OpenReader();
            sensor.Open();
        }
    }

    public void StartGreeting()
    {
        currentHoldTime = 0;
        isComplete = false;
        panel.SetActive(true);
        progressBar.value = 0;
        tipText.text = "右手以膝盖为轴心左右摆动";
    }

    void Update()
    {
        if (!panel.activeSelf || isComplete) return;

        bool isActionCorrect = IsGreetingCorrect();

        if (isActionCorrect)
        {
            currentHoldTime += Time.deltaTime;
            progressBar.value = currentHoldTime / needHoldTime;

            if (currentHoldTime >= needHoldTime)
                CompleteGreeting();
        }
    }

    // ==============================
    // 测试专用：长按增加进度（不影响原版）
    // ==============================
    public void AddTestProgress()
    {
        if (isComplete || !panel.activeSelf) return;

        currentHoldTime += Time.deltaTime;
        progressBar.value = currentHoldTime / needHoldTime;

        if (currentHoldTime >= needHoldTime)
        {
            CompleteGreeting();
        }
    }

    bool IsGreetingCorrect()
    {
        if (bodyReader == null) return false;

        var frame = bodyReader.AcquireLatestFrame();
        if (frame == null) return false;

        if (bodies == null)
            bodies = new Body[sensor.BodyFrameSource.BodyCount];

        frame.GetAndRefreshBodyData(bodies);
        frame.Dispose();

        foreach (var body in bodies)
        {
            if (body == null || !body.IsTracked) continue;

            Windows.Kinect.Joint elbowR = body.Joints[JointType.ElbowRight];
            Windows.Kinect.Joint kneeR = body.Joints[JointType.KneeRight];

            if (elbowR.TrackingState == TrackingState.NotTracked || kneeR.TrackingState == TrackingState.NotTracked)
                continue;

            Vector3 elbow = GetVector(elbowR.Position);
            Vector3 knee = GetVector(kneeR.Position);

            if (elbow.y < knee.y + 0.1f)
                return false;

            float dx = Mathf.Abs(elbow.x - knee.x);
            return dx > 0.15f && dx < 0.6f;
        }
        return false;
    }

    Vector3 GetVector(CameraSpacePoint point)
    {
        return new Vector3(point.X, point.Y, point.Z);
    }

    void CompleteGreeting()
    {
        isComplete = true;
        panel.SetActive(false);
        catAnim.SetBool("IsGreeting", true);

        // 3秒后自动回到待机动画
        Invoke(nameof(ResetToIdle), 3f);
    }

    public void ResetToIdle()
    {
        catAnim.SetBool("IsGreeting", false);
        isComplete = false;
        currentHoldTime = 0;
        progressBar.value = 0;
    }

    // 无用旧方法清空，不报错
    public void UpdateTestProgress(float progress) { }
    public void CompleteGreetingByTest() { }
}