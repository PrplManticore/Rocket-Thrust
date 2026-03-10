using UnityEngine;
using UnityEngine.InputSystem;

public class ThrusterScript : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;
    InputAction rocketMove;
    InputAction rocketSteer;
    Rigidbody rb;
    [SerializeField] float verticalThrust = 1000.0f;
    [SerializeField] float steerThrust = 10.0f;

    private void Awake()
    {
        rocketMove = inputActions.FindAction("Thruster");
        rocketSteer = inputActions.FindAction("SteerThrust");
        rb = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.angularDamping = 2f;
    }

    // Update is called once per frame
    void Update()
    {
        float thrustInput = rocketMove.ReadValue<float>();
        if (Mathf.Abs(thrustInput) > 0.01f)
        {
            rb.AddRelativeForce(Vector3.up * thrustInput * Time.deltaTime * verticalThrust);
        }

        float steerInput = rocketSteer.ReadValue<float>();
        if (Mathf.Abs(steerInput) > 0.01f)
        {
            rb.AddRelativeTorque(Vector3.forward * steerInput * Time.deltaTime * steerThrust);
        }
    }

    private void OnEnable()
    {
        inputActions.FindActionMap("Rocket").Enable();
    }

    private void OnDisable()
    {
        inputActions.FindActionMap("Rocket").Disable();
    }
}
