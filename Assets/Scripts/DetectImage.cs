 using System;
 using System.Collections;
 using System.Collections.Generic;
 using UnityEngine;
 using UnityEngine.XR.ARFoundation; 
 
 
 
 [RequireComponent(typeof(ARTrackedImageManager))]
public class DetectImage : MonoBehaviour
{
    private ARTrackedImageManager _arTrackedImageManager;
    
    private void Awake()
       {
           //_arTrackedImageManager = FindObjectOfType();
       }
   
       private void OnEnable()
       {
           _arTrackedImageManager.trackedImagesChanged += OnImageChanged;
       }
   
       private void OnDisable()
       {
           _arTrackedImageManager.trackedImagesChanged -= OnImageChanged;
       }
   
       private void OnImageChanged(ARTrackedImagesChangedEventArgs obj)
       {
           foreach (var trackedImage in obj.added)
           {
               //do something
           }
       }
   
}
