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
using UnityEngine;

public enum LightColor
{
    Red = 0,
    Yellow = 1,
    Green = 2
}

public class ValveAndLeverController : MonoBehaviour
{
    [SerializeField] private int taskId;

    [SerializeField] private Quaternion openRotation;
    [SerializeField] private Quaternion closedRotation;

    [SerializeField] private GameObject redLight;
    [SerializeField] private GameObject yellowLight;
    [SerializeField] private GameObject greenLight;

    private float angleEpsilon = 5.0f;

    private void FixedUpdate()
    {
        if (Quaternion.Angle(transform.localRotation, closedRotation) <= angleEpsilon)
        {
            ChangeIndicatorLight(LightColor.Red);
        }
        else if (Quaternion.Angle(transform.localRotation, openRotation) <= angleEpsilon)
        {
            ChangeIndicatorLight(LightColor.Green);

            UIManager.Instance.TaskCompleted(taskId);
        }
        else
        {
            ChangeIndicatorLight(LightColor.Yellow);
        }
    }

    private void ChangeIndicatorLight(LightColor color)
    {
        if (color.Equals(LightColor.Red))
        {
            redLight.SetActive(true);
            yellowLight.SetActive(false);
            greenLight.SetActive(false);
        }
        else if (color.Equals(LightColor.Green))
        {
            redLight.SetActive(false);
            yellowLight.SetActive(false);
            greenLight.SetActive(true);
        }
        else
        {
            redLight.SetActive(false);
            yellowLight.SetActive(true);
            greenLight.SetActive(false);
        }
    }
}
