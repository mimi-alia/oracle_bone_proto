using UnityEngine;

public class OpenDrawingOnClick : MonoBehaviour
{
    public GameObject tracingPanel; // assign your 2D panel in Inspector

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform)
                {
                    if (!(tracingPanel.activeSelf))
                    {
                        tracingPanel.SetActive(true);
                        Time.timeScale = 0f; // optional: pause 3D scene
                    }
                    else
                    {
                        tracingPanel.SetActive(false);
                        Time.timeScale = 1f; // optional: resume 3D scene
                    }
                    
                }
            }
        }
    }
}