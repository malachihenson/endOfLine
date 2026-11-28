using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
public class SliderValue : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private Slider slider;
    void Start()
    {
        UpdateValue();
    }
    public void UpdateValue()
    {
        //Debug.Log(slider.value);
        valueText.text = Math.Round(slider.value * 100).ToString();
    }
    
}
