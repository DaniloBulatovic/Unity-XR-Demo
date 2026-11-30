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
using TMPro;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private TMP_Text Task1Label;
    [SerializeField] private GameObject Task1Checkmark;

    [SerializeField] private TMP_Text Task2Label;
    [SerializeField] private GameObject Task2Checkmark;

    [SerializeField] private TMP_Text Task3Label;
    [SerializeField] private GameObject Task3Checkmark;

    [SerializeField] private TMP_Text Task4Label;
    [SerializeField] private GameObject Task4Checkmark;

    private void Start()
    {
        InitializeTaskUI();
    }

    private void InitializeTaskUI()
    {
        Task1Label.color = Color.red;
        Task1Checkmark.SetActive(false);

        Task2Label.color = Color.red;
        Task2Checkmark.SetActive(false);

        Task3Label.color = Color.red;
        Task3Checkmark.SetActive(false);

        Task4Label.color = Color.red;
        Task4Checkmark.SetActive(false);
    }

    public void TaskCompleted(int taskNumber)
    {
        switch (taskNumber)
        {
            case 1:
                Task1Label.color = Color.green;
                Task1Checkmark.SetActive(true);
                break;
            case 2:
                Task2Label.color = Color.green;
                Task2Checkmark.SetActive(true);
                break;
            case 3:
                Task3Label.color = Color.green;
                Task3Checkmark.SetActive(true);
                break;
            case 4:
                Task4Label.color = Color.green;
                Task4Checkmark.SetActive(true);
                break;
        }
    }
}
