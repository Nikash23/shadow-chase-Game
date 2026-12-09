using System.Collections;
using UnityEngine;

public class HintText : MonoBehaviour
{
    [SerializeField] private float showSeconds = 6f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(showSeconds);
        gameObject.SetActive(false);
    }
}
