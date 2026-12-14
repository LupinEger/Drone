using UnityEngine;
using UnityEngine.UI;
using simulationcourse;

public class HudController : MonoBehaviour
{
    public GateCourse course;
    public Text hudText; 

    void Update()
    {
        if (course == null || hudText == null) return;
        hudText.text = $"Рамки: {course.Passed}/{course.Total}\nВремя: {course.Elapsed:F1} с";
    }
}