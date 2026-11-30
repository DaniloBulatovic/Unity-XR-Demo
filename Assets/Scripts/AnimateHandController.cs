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
using UnityEngine.InputSystem;

public class AnimateHandController : MonoBehaviour
{
    [SerializeField] private InputActionReference triggerInput;
    [SerializeField] private InputActionReference gripInput;

    private Animator handAnimator;
    private float triggerValue;
    private float gripValue;

    private void Awake()
    {
        handAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        AnimateTrigger();
        AnimateGrip();
    }

    private void AnimateTrigger()
    {
        triggerValue = triggerInput.action.ReadValue<float>();
        handAnimator.SetFloat("Trigger", triggerValue);
    }

    private void AnimateGrip()
    {
        gripValue = gripInput.action.ReadValue<float>();
        handAnimator.SetFloat("Grip", gripValue);
    }
}
