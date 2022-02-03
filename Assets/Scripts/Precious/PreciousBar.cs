using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PreciousBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void setMaxHealth(float maxHealth) {
        slider.maxValue = maxHealth;
    }

    public void setHealth(float health) {
        slider.value = health;
    }
}
