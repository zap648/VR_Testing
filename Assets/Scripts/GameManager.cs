using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int frameRate = 90;

    void Awake()
    {
        Application.targetFrameRate = frameRate;
        OVRManager.display.displayFrequency = frameRate;
    }

}
