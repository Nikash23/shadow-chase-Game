using UnityEngine;

public class QualityBootstrap : MonoBehaviour
{
    [SerializeField] private int targetFrameRate = 60;

    private void Start()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = 0;
    }
}
