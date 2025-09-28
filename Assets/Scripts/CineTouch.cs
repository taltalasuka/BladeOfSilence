using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CineTouch : MonoBehaviour
{
    public CinemachineFreeLook cineCam;
    public FloatingJoystick joystick;
    public float xSen;
    public float ySen;
    public GraphicRaycaster rayCaster;
    private PointerEventData _pointerEventData;
    public EventSystem eventSystem;

    private void Update()
    {
        if (Input.touchCount > 0)
        {
            _pointerEventData = new PointerEventData(eventSystem);
            _pointerEventData.position = Input.mousePosition;
            List<RaycastResult> results = new List<RaycastResult>();
            rayCaster.Raycast(_pointerEventData, results);
            bool t = true;
            foreach (RaycastResult result in results)
            {
                if (result.gameObject.CompareTag("Button"))
                {
                    t = false;
                }
            }
            Debug.Log(t);
            if (t)
            {
                cineCam.m_XAxis.Value += xSen * 200 * Time.deltaTime * joystick.Horizontal;
                cineCam.m_YAxis.Value += ySen * Time.deltaTime * joystick.Vertical;
            }
        }
    }
}
