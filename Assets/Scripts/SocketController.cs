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
using UnityEngine.XR.Interaction.Toolkit;

public class SocketController : MonoBehaviour
{
    [SerializeField] private int taskId;

    [Header("Socket")]
    [SerializeField] private GameObject socketSlot;
    private XRSocketInteractor socket;

    [Header("Item Material")]
    private MeshRenderer itemMeshRenderer;
    [SerializeField] private Material newItemMaterial;
    private Material oldItemMaterial;

    [Header("Tank Material")]
    [SerializeField] private GameObject tank;
    private MeshRenderer tankMeshRenderer;
    [SerializeField] private Material newTankMaterial;
    private Material oldTankMaterial;

    [Header("Audio")]
    private AudioSource audioSource;

    private void Start()
    {
        socket = socketSlot.GetComponent<XRSocketInteractor>();
        tankMeshRenderer = tank.GetComponent<MeshRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    public void OnSocketEnter()
    {
        IXRSelectInteractable interactable = socket.GetOldestInteractableSelected();

        if (interactable != null)
        {

            if (interactable.transform.gameObject.TryGetComponent(out itemMeshRenderer))
            {
                UpdateItemAndTankMaterial();
                audioSource.Play();

                UIManager.Instance.TaskCompleted(taskId);
            }
        }
    }

    public void OnSocketExit()
    {
        if (itemMeshRenderer != null)
        {
            ResetItemAndTankMaterial();
        }
    }

    private void UpdateItemAndTankMaterial()
    {
        oldItemMaterial = itemMeshRenderer.material;
        itemMeshRenderer.material = newItemMaterial;

        oldTankMaterial = tankMeshRenderer.material;
        tankMeshRenderer.material = newTankMaterial;
    }

    private void ResetItemAndTankMaterial()
    {
        itemMeshRenderer.material = oldItemMaterial;
        tankMeshRenderer.material = oldTankMaterial;
    }
}
