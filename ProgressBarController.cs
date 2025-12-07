using UnityEngine;
using UnityEngine.UI;

public class ProgressBarController : MonoBehaviour
{
    public Slider slider;          // For slider progress bar
    public Image fillImage;        // For image fill based progress bar

    int totalSlides = 6;
    int currentSlide = 1;          // starting slide

    void Start()
    {
        UpdateProgress();
    }

    public void NextSlide()
    {
        if (currentSlide < totalSlides)
        {
            currentSlide++;
            UpdateProgress();
        }
    }

    public void PreviousSlide()
    {
        if (currentSlide > 1)
        {
            currentSlide--;
            UpdateProgress();
        }
    }

    void UpdateProgress()
    {
        float progress = (float)currentSlide / totalSlides;  // gives 0.166, 0.33, 1.0 etc

        if (slider != null)
            slider.value = progress;

        if (fillImage != null)
            fillImage.fillAmount = progress;
    }
}
