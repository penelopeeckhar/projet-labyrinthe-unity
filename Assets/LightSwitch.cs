using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light dirLight; 
    private bool isOn = true;

    void OnMouseDown()
    {
        if(dirLight != null)  
        {
            isOn = !isOn;
            dirLight.enabled = isOn;  
        }
    }
}
