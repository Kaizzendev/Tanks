using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UtilityDebug
{
    public class CanvasInfo : MonoBehaviour
    {
        [SerializeField] internal TextMeshProUGUI _actionText;
        [SerializeField] internal TextMeshProUGUI _actionScore;
        [SerializeField] internal Slider _scoreSlider;
    }
}
