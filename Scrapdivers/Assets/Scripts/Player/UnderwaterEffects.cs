using UnityEngine;

public class UnderwaterEffects : MonoBehaviour
{
    private LayerMask waterLayerMask;
    private Camera playerCamera;
    public float cameraRadius = 0.01f;
    [SerializeField] private float underwaterFogDensity = 0.12f;

    private bool previousState;

    private void Awake()
    {
        playerCamera = GetComponent<Camera>();
        waterLayerMask = LayerMask.GetMask("Water");
    }

    void Start()
    {
        previousState = HandleWaterDetection();

        if (previousState)
        {
            ChangeRenderToUnderWater();
        } 
        else
        {
            ChangeRenderToAboveWater();
        }
    }

    void Update()
    {
        bool currentState = HandleWaterDetection();

        if (currentState != previousState)
        {
            if (currentState)
            {
                ChangeRenderToUnderWater();
                Debug.Log("Under Water");

            }
            else
            {
                Debug.Log("Above Water");
                ChangeRenderToAboveWater();
            }

            previousState = currentState;
        }
    }

    private bool HandleWaterDetection()
    {
        return Physics.CheckSphere(
            this.transform.position,
            cameraRadius,
            waterLayerMask,
            QueryTriggerInteraction.Collide
        );
    }

    private void ChangeRenderToAboveWater()
    {
        playerCamera.clearFlags = CameraClearFlags.Skybox;
        RenderSettings.fog = false;
        RenderSettings.fogDensity = 0;
    }

    private void ChangeRenderToUnderWater()
    {
        playerCamera.clearFlags = CameraClearFlags.SolidColor;
        RenderSettings.fog = true;
        RenderSettings.fogDensity = underwaterFogDensity;
    }
}
