/*
* Copyright (c) 2026 Danilo Bulatović. All rights reserved.
*
 * Project: Unity XR Demo
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
* This file is original code written by the author as teaching
* material for the course above.
*
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
* Republishing or redistributing this code, in original or modified
* form, as standalone educational material, tutorials or teaching
* resources is not permitted without prior explicit written
* permission from the author. Presenting the original implementation
* as one's own work is not permitted.
*
 * Third-party components (e.g. OpenXR, XR Interaction Toolkit, etc.) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 *
* For permission requests or to report misuse, contact:
* danilo.bulatovic@uns.ac.rs
*/
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DemoUIManager : Singleton<DemoUIManager>
{
    [SerializeField] private TMP_Text counterValue;

    [SerializeField] private TMP_Text sliderText;
    [SerializeField] private Slider slider;

    [SerializeField] private TMP_Text toggleText;
    [SerializeField] private Toggle toggle;

    private int counter = 0;

    private void Start()
    {
        counterValue.text = counter.ToString();
    }

    public void OnCounterClick()
    {
        counter++;
        counterValue.text = counter.ToString();
    }

    public void OnSliderChange()
    {
        int sliderValue = (int)(Math.Round(slider.value, 2) * 100);
        sliderText.text = "Demo Slider Value: " + sliderValue + " %";
    }

    public void OnToggleChange()
    {
        string toggleState = toggle.isOn ? "on" : "off";
        Color textColor = toggle.isOn ? Color.green : Color.red;
        toggleText.text = "Demo Toggle (" + toggleState + ")";
        toggleText.color = textColor;
    }

    public void OnRestartClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
