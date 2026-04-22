using UnityEngine;

public class TestTaskFinish : MonoBehaviour
{
    public TaskItem task1;
    public TaskItem task2;
    public TaskItem task3;
    public TaskItem task4;

    public void FinishTask1()
    {
        task1.Test_FinishTask(); 
    }

    public void FinishTask2()
    {
        task2.Test_FinishTask();
    }

    public void FinishTask3()
    {
        task3.Test_FinishTask();
    }

    public void FinishTask4()
    {
        task4.Test_FinishTask();
    }
}