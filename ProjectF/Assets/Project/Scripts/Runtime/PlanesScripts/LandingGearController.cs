using UnityEngine;
using UnityEngine.Windows;
using static AircraftGroundMovement;

public class LandingGearController : MonoBehaviour
{
    private const float WakeMotorTorque = 0.0001f;
    private AircraftInput Ainput;
    private AircraftGroundMovement groundmove;
    private AircraftStats stats;
    private float currentSteerAngle;
    [HideInInspector]
    public Rigidbody rb;

    public WheelCollider FrontGear;
    public WheelCollider BackLeftGear;
    public WheelCollider BackRightGear;

    public AnimationCurve steerAngleCurve = new AnimationCurve(
        new Keyframe(0f, 52f),
        new Keyframe(7f, 38f),
        new Keyframe(18f, 15f),
        new Keyframe(45f, 4f));
    public float steerSpeed = 60f;
    public float deadzone = 0.05f;
    public float motorTorque;


    private void Awake()
    {
        stats = GetComponent<AircraftStats>();
        Ainput = GetComponent<AircraftInput>();
        groundmove = GetComponent<AircraftGroundMovement>();
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        bool IsTaxiActive = IsTaxiEnabled();
        float targetSteer = IsTaxiActive ? CalcultargetSteer() : 0f;
        BrakesAndTorque(IsTaxiActive);
        ApplySmoothSteering(targetSteer);
    }

    //Метод на перевірку чи Літак на землі
    private bool IsTaxiEnabled()
    {
        return groundmove != null && groundmove.CurrentState == AircraftState.Taxi && !groundmove.IsTransitioning;
    }

    //Метод на вирахування руху літака по X&Z Щоб не вираховувати швидкість по Y. В минулих розрухунках ця помилка була
    public float GHorizontSpeed()
    {
        if (rb == null) return 0f;

        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        return flatVelocity.magnitude;

    }

    //Обмеження швидкості повороту шасі по кривій

    private float CalcultargetSteer()
    {
        if (Ainput == null) return 0f;

        float rawInput = Mathf.Abs(Ainput.Taxi) < deadzone ? 0f : Ainput.Taxi;
        float allowSteer = steerAngleCurve.Evaluate(GHorizontSpeed());
        return rawInput * allowSteer;
    }

    //Робота з шасі та гальмами
    private void BrakesAndTorque(bool isTaxiActive)
    {
        bool isBrake = isTaxiActive && Ainput != null && Ainput.Brake;
        float brakeForce = (isBrake && stats != null) ? stats.GroundBrakePower : 0f;
        motorTorque = isBrake ? 0f : WakeMotorTorque;

        FrontGear.brakeTorque = 0f;
        FrontGear.motorTorque = motorTorque;

        BackLeftGear.brakeTorque = brakeForce;
        BackRightGear.brakeTorque = brakeForce;

        BackLeftGear.motorTorque = motorTorque;
        BackRightGear.motorTorque = motorTorque;
    }

    private void ApplySmoothSteering(float targetSteer)
    {
        currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, targetSteer, steerSpeed * Time.fixedDeltaTime);
        FrontGear.steerAngle = currentSteerAngle;
    }
}