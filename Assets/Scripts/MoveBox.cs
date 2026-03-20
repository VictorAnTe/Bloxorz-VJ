using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBox : MonoBehaviour
{
    public LayerMask tileLayer;

    InputAction moveAction; 		
    
    public bool bMoving = false;            // Estat de moviment
    public bool bFalling = false;           // Estat de caiguda

    public float rotSpeed = 300f;

    // Parametros de caída
    public float fallGravity = 10f;         // Aceleracio de caiguda
    public float fallRotSpeed = 1f;         // Velocitat de rotacio a la caiguda

    Vector3 rotPoint, rotAxis; 		
	float rotRemainder; 			
    float rotDir; 					

    public AudioClip[] sounds;

    // Control per no moure's seguit
    private bool inputReleased = true;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        tileLayer = LayerMask.GetMask("Ground");
    }

    void Update()
    {
        // Si estem en pausa no hi ha input
        if (GameManager.Instance != null && GameManager.Instance.isPaused)
        {
            return; // No fer res
        }

        if (bMoving)
        {
            float amount = rotSpeed * Time.deltaTime;
            if(amount > rotRemainder)
            {
                transform.RotateAround(rotPoint, rotAxis, rotRemainder * rotDir);
                bMoving = false;
                // Al final del moviment, ens assegurem que estem quadrats a la graella
                SnapToGrid();
                
                // +1 al contador de passos
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddStep();
                }
            }
            else
            {
                transform.RotateAround(rotPoint, rotAxis, amount * rotDir);
                rotRemainder -= amount;
            }
        }
        else
        {
            if (bFalling) return; // No fer res si esta caient

            Vector3 fallDir = FindFallDirection();

            if (fallDir != Vector3.zero) // Si hi ha direccio de caiguda, no esta recolzat
            {
                StartCoroutine(FallSingleBlock());

                return;
            }

            if (moveAction == null) return;
            
            Vector2 dir = moveAction.ReadValue<Vector2>();
            
            if (dir.magnitude < 0.1f)
            {
                inputReleased = true;
            }

            // Nomes ens movem si detectem direccio i hem deixat anar la tecla abans
            if((Math.Abs(dir.x) > 0.99 || Math.Abs(dir.y) > 0.99) && inputReleased)
            {
                bMoving = true;
                inputReleased = false; // Bloquegem

                AudioManager.Instance.PlayMoveSound(transform.position);

                if (dir.x > 0.99)
                {
                    rotDir = -1.0f;
                    rotRemainder = 90.0f;
                    rotAxis = new Vector3(0.0f, 0.0f, 1.0f);
                    rotPoint = transform.position + new Vector3(0.5f, -0.5f, 0.0f);
                }
                else if (dir.x < -0.99)
                {
                    rotDir = 1.0f;
                    rotRemainder = 90.0f;
                    rotAxis = new Vector3(0.0f, 0.0f, 1.0f);
                    rotPoint = transform.position + new Vector3(-0.5f, -0.5f, 0.0f);
                }
                else if (dir.y > 0.99)
                {
                    rotDir = 1.0f;
                    rotRemainder = 90.0f;
                    rotAxis = new Vector3(1.0f, 0.0f, 0.0f);
                    rotPoint = transform.position + new Vector3(0.0f, -0.5f, 0.5f);
                }
                else if (dir.y < -0.99)
                {
                    rotDir = -1.0f;
                    rotRemainder = 90.0f;
                    rotAxis = new Vector3(1.0f, 0.0f, 0.0f);
                    rotPoint = transform.position + new Vector3(0.0f, -0.5f, -0.5f);
                }
            }
        }
    }

    public Vector3 FindFallDirection()
    {
        Vector3 offset = Vector3.zero;

        // Altura del cub 1x1 es 0.5f
        float yOffset = 0.5f;

        Vector3 origin = transform.position + offset + Vector3.down * yOffset * 0.01f;
        float rayLength = 1.0f;


        // Comprobacio de Raycast
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, tileLayer))
        {
            // Nomes tenim en compte tiles normals, taronjes i goal
            TileInfo tile = hit.collider.GetComponent<TileInfo>();

            if (tile != null && (tile.type == TileType.Normal || tile.type == TileType.Orange || tile.type == TileType.Goal))
            {
                // El bloc esta totalmente recolzat
                return Vector3.zero;
            }
        }

        return Vector3.down;
    }

    public IEnumerator FallSingleBlock()
    {
        bFalling = true;
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.freezeRotation = true;

            if (!rb.isKinematic)
            {
                rb.angularVelocity = Vector3.zero;
            }
        }

        AudioManager.Instance?.PlayFallingSound(transform.position);

        float currentFallSpeed = 0f;
        float timeout = 1f;
        float timer = 0f;

        // Eix de rotacio
        Vector3 rotationAxis = (Vector3.right + Vector3.forward).normalized;

        while (timer < timeout)
        {
            timer += Time.deltaTime;

            // Rotacio continua
            transform.Rotate(rotationAxis, fallRotSpeed * Time.deltaTime, Space.World);

            // Acceleracio vertical
            currentFallSpeed += fallGravity * Time.deltaTime;
            float step = currentFallSpeed * Time.deltaTime;

            // Apliquem el movimient
            transform.position += Vector3.down * step;

            yield return null;
        }

        bFalling = false;
        gameObject.SetActive(false);
        if (LevelManager.Instance != null) LevelManager.Instance.GameOver();
    }

    public void ResetState()
    {
        bMoving = false;
        bFalling = false;
        inputReleased = true; // Assegurem que pugui moure's
        rotRemainder = 0f;
        transform.rotation = Quaternion.identity;
        SnapToGrid();
    }

    void SnapToGrid()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Round(pos.x); 
        pos.z = Mathf.Round(pos.z);
        pos.y = 0.5f; 
        transform.position = pos;
        transform.rotation = Quaternion.identity;
    }
}