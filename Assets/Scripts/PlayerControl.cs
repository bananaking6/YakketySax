using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerControl : MonoBehaviour
{
    [Header ("Movement")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float maxWalk;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float probeLen;
    [SerializeField] private LayerMask whatIsGround;
    [Header ("GUI")]
    [SerializeField] private TextMeshProUGUI displayKeys;
    [SerializeField] private TextMeshProUGUI displayTime;
    [SerializeField] private GameObject restartBtn;
    [SerializeField] private TextMeshProUGUI displayAmmo;
    [Header ("Attack")]
    [SerializeField] private GameObject projectile;
    [SerializeField] private float spawnDist;
    [SerializeField] private float fireRate = 0.2f; // Time between shots when holding

    private bool grounded;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private Rigidbody rigi;
    private InputSystem_Actions ctrl;
    private int keyCount;
    private int totalKeyCount;
    private float timer;
    private bool alive;
    [SerializeField] private int ammoAmount = 30;
    private float nextFireTime = 0f;

    // Jump Method
    void jump(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (grounded && alive)
        {
            rigi.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void fire(UnityEngine.InputSystem.InputAction.CallbackContext context = default)
    {
        if (alive && ammoAmount > 0 && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            ammoAmount = ammoAmount - 1;
            updateAmmo();
            Instantiate(projectile, this.transform.position + this.transform.forward * spawnDist, this.transform.rotation);
        }
    }

    void UpdateKeys()
    {
        displayKeys.text = keyCount.ToString("00") + "/" + totalKeyCount + " Keys";
    }

    void updateAmmo()
    {
        displayAmmo.text = "Ammo: " + new string('|', ammoAmount);
    }

    void UpdateTimer()
    {
        displayTime.text = "Timer: " + timer.ToString("000.00");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigi = GetComponent<Rigidbody>();
        ctrl = new InputSystem_Actions();
        ctrl.Enable();
        ctrl.Player.Jump.started += jump;
        ctrl.Player.Attack.started += fire;
        keyCount = 0;
        totalKeyCount = GameObject.FindGameObjectsWithTag("Key").Length;
        UpdateKeys();
        timer = 0f;
        UpdateTimer();
        updateAmmo();
        alive = true;
        restartBtn.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        ctrl.Player.Jump.started -= jump;
        ctrl.Player.Attack.started -= fire;
        ctrl.Disable();
    }

    void Update()
    {
        // Handles holding down the attack button
        if (alive && ctrl.Player.Attack.IsPressed())
        {
            fire();
        }
    }

    // FixedUpdate is called 50 times per second
    void FixedUpdate()
    {
        if (alive)
        {
            grounded = Physics.Raycast(this.transform.position,
                                        Vector3.down,
                                        probeLen,
                                        whatIsGround);

            //read input from user
            moveInput = ctrl.Player.Move.ReadValue<Vector2>();
            lookInput = ctrl.Player.Look.ReadValue<Vector2>();

            if (moveInput.magnitude > 0.1f)
            {
                Vector3 moveForward = moveInput.y * this.transform.forward;
                Vector3 moveRight = moveInput.x * this.transform.right;
                Vector3 moveVector = moveForward + moveRight;
                rigi.AddForce(moveVector * walkSpeed);
            }

            if (lookInput.magnitude > 0.1f)
            {
                Vector3 angleVelocity = new Vector3(0f, lookInput.x * turnSpeed, 0f);
                Quaternion deltaRot = Quaternion.Euler(angleVelocity * Time.deltaTime);
                rigi.MoveRotation(rigi.rotation * deltaRot);
            }

            Vector3 horizontalVelocity = new Vector3(rigi.linearVelocity.x, 0f, rigi.linearVelocity.z);
            if (horizontalVelocity.magnitude > maxWalk)
            {
                Vector3 clampedHorizontal = horizontalVelocity.normalized * maxWalk;
                rigi.linearVelocity = new Vector3(clampedHorizontal.x, rigi.linearVelocity.y, clampedHorizontal.z);
            }

            timer += Time.deltaTime;
            UpdateTimer();
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.transform.tag == "Enemy")
        {
            alive = false;
            restartBtn.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            rigi.constraints = RigidbodyConstraints.None;
            rigi.AddForce(Random.insideUnitSphere.normalized * 30f, ForceMode.Impulse);
            rigi.AddForce(Random.insideUnitSphere.normalized * 30f, ForceMode.Impulse);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Key") {
            keyCount++;
            UpdateKeys();
            Destroy(other.gameObject);
        }
        else if (other.transform.tag == "Ammo")
        {
            ammoAmount += other.GetComponent<AmmoCollect>().GetAmount();
            Destroy(other.gameObject);
            updateAmmo();
        }
        else if (other.transform.tag == "Finish")
        {
            if (keyCount >= totalKeyCount) {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
        if (other.CompareTag("Respawn")) 
        {
            rigi.position = new Vector3(0, 30, 0);
            rigi.linearVelocity = Vector3.zero; 
            rigi.angularVelocity = Vector3.zero;
            Physics.SyncTransforms();
        }
    }
}
