using UnityEngine;

public class SetFrameRate : MonoBehaviour
{
	[Space]
	[SerializeField] int targetFrameRate = 60;

    void Start()
    {
        Application.targetFrameRate = targetFrameRate;
    }
}
