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


/// <summary>
/// A static instance is similar to a singleton, but instead of destroying any new instances, it overrides the current instance 
/// with a new instance.
/// This is handy for resetting the state, instead of doing it manually.
/// </summary>
public abstract class StaticInstance<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        Instance = this as T;
    }

    protected virtual void OnApplicationQuit()
    {
        Instance = null;
        Destroy(gameObject);
    }
}

/// <summary>
/// This class transforms the static instance into a basic singleton. 
/// This will destroy any new versions (instances) created, leaving the original instance intact.
/// </summary>
public abstract class Singleton<T> : StaticInstance<T> where T : MonoBehaviour
{
    protected override void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        base.Awake();
    }
}

/// <summary>
/// This is a persistent version of the singleton.
/// This will survive through scene loads (and reloads of the current scene).
/// It is perfect for system classes which require stateful, persistent data. Example: AudioManager with Audio Sources where music plays through loading screens (loading scenes), etc.
/// </summary>
public abstract class PersistentSingleton<T> : Singleton<T> where T : MonoBehaviour
{
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
}