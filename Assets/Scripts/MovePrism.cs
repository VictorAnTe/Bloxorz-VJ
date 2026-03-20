using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovePrism : MonoBehaviour
{
    public LayerMask tileLayer;

    public enum PrismOrientation { LayingZ, LayingX, Standing }

    private float timerIniciNivell = 0f;

    InputAction moveAction;

    public bool isMoving = false;   // Indica si el bloc s'esta movent
    public bool isFalling = false;  // Indica si el bloc esta caient
    public bool isWinning = false;  // Indica si el bloc esta en estat de victoria

    public float rotSpeed = 300f;

    Vector3 rotPoint, rotAxis;
    float rotRemainder;
    float rotDir;
    Vector2 lastMoveDir;

    public PrismOrientation currentOrientation = PrismOrientation.Standing;

    public float fallSpeed = 2.0f;
    public float fallWinDuration = 1.0f;

    // Control per no moure's seguit
    private bool inputReleased = true;

    void Awake()
    {
        ResetToStart();
    }

    void Start() {
        moveAction = InputSystem.actions.FindAction("Move");
    }


    void Update()
    {
        // No input amb el joc pausat
        if (GameManager.Instance != null && GameManager.Instance.isPaused)
        {
            return; // Ignorar
        }

        if (timerIniciNivell > 0)
        {
            timerIniciNivell -= Time.deltaTime;
            return;
        }

        if (isMoving)
        {
            float amount = rotSpeed * Time.deltaTime;
            if (amount > rotRemainder)
            {
                transform.RotateAround(rotPoint, rotAxis, rotRemainder * rotDir);
                isMoving = false; 
                UpdateOrientation();
                SnapTransform();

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
        else if (isFalling)
        {
            // Ja estem en proces de caiguda
            return;
        }
        else if (isWinning)
        {
            // Ja estem en proces de victoria
            return;
        }
        else 
        {
            Vector3 fallDir = FindFallDirection();

            if (fallDir != Vector3.zero) // Si hi ha direccio de caiguda
            {
                StartCoroutine(FallLikeBloxorz(fallDir));
            }
            else
            {
                CheckGoal();

                CheckOrangeTile();

                if (moveAction == null) return;
                Vector2 dir = moveAction.ReadValue<Vector2>();

                if (dir.magnitude < 0.1f)
                {
                    inputReleased = true;
                }

                if ((Math.Abs(dir.x) > 0.99 || Math.Abs(dir.y) > 0.99) && inputReleased)
                {
                    isMoving = true;
                    inputReleased = false;

                    lastMoveDir = dir;
                    AudioManager.Instance.PlayMoveSound(transform.position);
                    SetupRotation(dir);
                }
            }
        }
    }

    void SetupRotation(Vector2 dir)
    {
        switch (currentOrientation)
        {
            case PrismOrientation.LayingZ: SetupRotationLayingZ(dir); break;
            case PrismOrientation.LayingX: SetupRotationLayingX(dir); break;
            case PrismOrientation.Standing: SetupRotationStanding(dir); break;
        }
    }

    void SetupRotationLayingZ(Vector2 dir)
    {
        float hW = 0.5f, hH = 0.5f, hD = 1.0f;
        if (dir.x > 0.99) { rotDir = -1f; rotRemainder = 90f; rotAxis = Vector3.forward; rotPoint = transform.position + new Vector3(hW, -hH, 0); }
        else if (dir.x < -0.99) { rotDir = 1f; rotRemainder = 90f; rotAxis = Vector3.forward; rotPoint = transform.position + new Vector3(-hW, -hH, 0); }
        else if (dir.y > 0.99) { rotDir = 1f; rotRemainder = 90f; rotAxis = Vector3.right; rotPoint = transform.position + new Vector3(0, -hH, hD); }
        else if (dir.y < -0.99) { rotDir = -1f; rotRemainder = 90f; rotAxis = Vector3.right; rotPoint = transform.position + new Vector3(0, -hH, -hD); }
    }
    void SetupRotationLayingX(Vector2 dir)
    {
        float hW = 1.0f, hH = 0.5f, hD = 0.5f;
        if (dir.x > 0.99) { rotDir = -1f; rotRemainder = 90f; rotAxis = Vector3.forward; rotPoint = transform.position + new Vector3(hW, -hH, 0); }
        else if (dir.x < -0.99) { rotDir = 1f; rotRemainder = 90f; rotAxis = Vector3.forward; rotPoint = transform.position + new Vector3(-hW, -hH, 0); }
        else if (dir.y > 0.99) { rotDir = 1f; rotRemainder = 90f; rotAxis = Vector3.right; rotPoint = transform.position + new Vector3(0, -hH, hD); }
        else if (dir.y < -0.99) { rotDir = -1f; rotRemainder = 90f; rotAxis = Vector3.right; rotPoint = transform.position + new Vector3(0, -hH, -hD); }
    }
    void SetupRotationStanding(Vector2 dir)
    {
        float hW = 0.5f, hH = 1.0f, hD = 0.5f;
        if (dir.x > 0.99) { rotDir = -1f; rotRemainder = 90f; rotAxis = Vector3.forward; rotPoint = transform.position + new Vector3(hW, -hH, 0); }
        else if (dir.x < -0.99) { rotDir = 1f; rotRemainder = 90f; rotAxis = Vector3.forward; rotPoint = transform.position + new Vector3(-hW, -hH, 0); }
        else if (dir.y > 0.99) { rotDir = 1f; rotRemainder = 90f; rotAxis = Vector3.right; rotPoint = transform.position + new Vector3(0, -hH, hD); }
        else if (dir.y < -0.99) { rotDir = -1f; rotRemainder = 90f; rotAxis = Vector3.right; rotPoint = transform.position + new Vector3(0, -hH, -hD); }
    }

    void UpdateOrientation()
    {
        if (Math.Abs(lastMoveDir.x) > 0.5f)
        {
            if (currentOrientation == PrismOrientation.Standing) currentOrientation = PrismOrientation.LayingX;
            else if (currentOrientation == PrismOrientation.LayingX) currentOrientation = PrismOrientation.Standing;
        }
        else if (Math.Abs(lastMoveDir.y) > 0.5f)
        {
            if (currentOrientation == PrismOrientation.Standing) currentOrientation = PrismOrientation.LayingZ;
            else if (currentOrientation == PrismOrientation.LayingZ) currentOrientation = PrismOrientation.Standing;
        }
    }

    public void SnapTransform()
    {
        Vector3 euler = transform.eulerAngles;
        euler.x = Mathf.Round(euler.x / 90f) * 90f;
        euler.y = Mathf.Round(euler.y / 90f) * 90f;
        euler.z = Mathf.Round(euler.z / 90f) * 90f;
        transform.eulerAngles = euler;

        Vector3 pos = transform.position;
        pos.x = Mathf.Round(pos.x * 2f) / 2f;
        pos.z = Mathf.Round(pos.z * 2f) / 2f;
        pos.y = (currentOrientation == PrismOrientation.Standing) ? 1.0f : 0.5f;
        transform.position = pos;
    }

    bool IsBlockSupported(bool duringFall = false)
    {
        Vector3[] offsets;

        if (currentOrientation == PrismOrientation.Standing)
            offsets = new Vector3[] { Vector3.zero };
        else if (currentOrientation == PrismOrientation.LayingX)
            offsets = new Vector3[] { new Vector3(-0.5f, 0, 0), new Vector3(0.5f, 0, 0) };
        else
            offsets = new Vector3[] { new Vector3(0, 0, -0.5f), new Vector3(0, 0, 0.5f) };

        int supportedCount = 0;

        foreach (var offset in offsets)
        {
            float yOffset = (currentOrientation == PrismOrientation.Standing) ? 1f : 0.5f;
            Vector3 origin = transform.position + offset + Vector3.down * yOffset * 0.01f; 

            float rayLength = duringFall ? 5f : 1.0f;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, tileLayer))
            {
                TileInfo tile = hit.collider.GetComponent<TileInfo>();
                if (tile != null && (tile.type == TileType.Normal || tile.type == TileType.Orange || tile.type == TileType.Goal))
                    supportedCount++;
            }
        }

        if (currentOrientation == PrismOrientation.Standing)
            return supportedCount > 0;
        else
            return supportedCount == offsets.Length;
    }

    void CheckGoal()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.5f, tileLayer))
        {
            TileInfo tile = hit.collider.GetComponent<TileInfo>();
            if (tile != null && tile.type == TileType.Goal && currentOrientation == PrismOrientation.Standing)
            {
                Debug.Log("Victoria!");
                isWinning = true;

                StartCoroutine(VerticalWinFall(gameObject));
            }
        }
    }

    public IEnumerator VerticalWinFall(GameObject cubeObj)
    {
        Rigidbody rb = cubeObj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.freezeRotation = true;
            
            if (!rb.isKinematic)
            {
                rb.angularVelocity = Vector3.zero;
            }
        }

        AudioManager.Instance.PlayWinSound(transform.position);

        cubeObj.transform.rotation = Quaternion.identity;

        MeshRenderer[] renderers = cubeObj.GetComponentsInChildren<MeshRenderer>();
        float timer = 0f;

        float startX = cubeObj.transform.position.x;
        float startZ = cubeObj.transform.position.z;

        bool allInvisible = false;

        while (timer < fallWinDuration && !allInvisible)
        {
            float step = fallSpeed * Time.deltaTime;

            cubeObj.transform.rotation = Quaternion.identity;
            cubeObj.transform.position += Vector3.down * step;

            Vector3 pos = cubeObj.transform.position;
            pos.x = startX;
            pos.z = startZ;
            cubeObj.transform.position = pos;

            Bounds combinedBounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                combinedBounds.Encapsulate(renderers[i].bounds);

            if (combinedBounds.max.y < 0f)
            {
                foreach (var rend in renderers)
                    rend.enabled = false;
                
                allInvisible = true;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        if (allInvisible)
        {
            LevelManager.Instance.LevelComplete();
        }
    }

    public IEnumerator FallLikeBloxorz(Vector3 fallDir)
    {
        isFalling = true;

        Collider col = GetComponent<Collider>();
        Vector3 ext = col.bounds.extents;

        // Determinar l'eix de gir inicial
        // Si la caiguda es vertical pura (fallDir == down)
        Vector3 rotationAxis = (fallDir == Vector3.down)
            ? (transform.right + transform.forward).normalized
            : Vector3.Cross(Vector3.up, fallDir).normalized;

        AudioManager.Instance.PlayFallingSound(transform.position);

        if (fallDir != Vector3.down)
        {
            Vector3 nextPos = transform.position + fallDir * 1.0f;
            nextPos.y = Mathf.Round(nextPos.y);

            Vector3 pivot = Vector3.Lerp(transform.position, nextPos, 0.5f);
            pivot.y = transform.position.y - ext.y;

            float rotated = 0f;
            float speed = 220f;

            while (rotated < 90f)
            {
                float step = speed * Time.deltaTime;
                if (rotated + step > 90f) step = 90f - rotated;

                transform.RotateAround(pivot, rotationAxis, step);
                rotated += step;

                yield return null;
            }
        }

        // Caiguda lliure continua
        float continuousSpeed = 500f;
        float fallSpeed = 0f;
        float gravity = 25f;
        float timeout = 1.5f; // Un poco más de tiempo para que se pierda de vista
        float timer = 0f;

        while (timer < timeout)
        {
            timer += Time.deltaTime;

            transform.Rotate(rotationAxis, continuousSpeed * Time.deltaTime, Space.World);

            fallSpeed += gravity * Time.deltaTime;
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;

            // Mirem si ja està recolzat
            if (IsBlockSupported(true))
            {
                SnapTransform();
                isFalling = false;
                yield break;
            }

            yield return null;
        }

        // Fi del joc
        gameObject.SetActive(false);
        LevelManager.Instance?.GameOver();
        isFalling = false;
    }

    // Determina la direcció de caiguda del prisma
    public Vector3 FindFallDirection()
    {
        // Obtenir els punts de recolzament
        Vector3[] offsets;

        if (currentOrientation == PrismOrientation.Standing)
            offsets = new Vector3[] { Vector3.zero };
        else if (currentOrientation == PrismOrientation.LayingX)
            offsets = new Vector3[] { new Vector3(-0.5f, 0, 0), new Vector3(0.5f, 0, 0) };
        else // PrismOrientation.LayingZ
            offsets = new Vector3[] { new Vector3(0, 0, -0.5f), new Vector3(0, 0, 0.5f) };

        int supportedCount = 0;
        Vector3 totalSupportedPos = Vector3.zero; // Usado para calcular el centro de apoyo

        
        // Mirar recolzament per cada punt
        foreach (var offset in offsets)
        {
            float yOffset = (currentOrientation == PrismOrientation.Standing) ? 1f : 0.5f;
            Vector3 origin = transform.position + offset + Vector3.down * yOffset * 0.01f;
            float rayLength = 1.0f;

            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, tileLayer))
            {
                // Només son valids els tiles normals, taronges i de meta
                TileInfo tile = hit.collider.GetComponent<TileInfo>();
                if (tile != null && (tile.type == TileType.Normal || tile.type == TileType.Orange || tile.type == TileType.Goal))
                {
                    supportedCount++;
                    totalSupportedPos += transform.position + offset;
                }
            }
        }


        // Determinem direccio de caiguda
        if (supportedCount == offsets.Length)
        {
            return Vector3.zero;
        }
        else if (supportedCount == 0)
        {
            // Cap recolzament
            return Vector3.down;
        }
        else 
        {
            // Només una part està recolzada

            // Mirem centre del bloc
            Vector3 currentCenter = transform.position;
            Vector3 averageSupportedCenter = totalSupportedPos / supportedCount;
            Vector3 fallDir = (currentCenter - averageSupportedCenter);
            fallDir.y = 0; // Només direcció horitzontal

            if (fallDir.magnitude > 0.01f)
            {
                fallDir = fallDir.normalized;

                // Forcem a que sigui en un sol eix (X o Z)
                if (Mathf.Abs(fallDir.x) > Mathf.Abs(fallDir.z))
                {
                    fallDir = new Vector3(Mathf.Sign(fallDir.x), 0, 0);
                }
                else
                {
                    fallDir = new Vector3(0, 0, Mathf.Sign(fallDir.z));
                }
                return fallDir;
            }

            return Vector3.down;
        }
    }

    // Comprova si hi ha una tile taronja sota el prisma i inicia la caiguda si es necesari
    public void CheckOrangeTile()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.5f, tileLayer))
        {
            TileInfo tile = hit.collider.GetComponent<TileInfo>();

            if (tile != null && tile.type == TileType.Orange && currentOrientation == PrismOrientation.Standing)
            {
                AudioManager.Instance.PlayBreakTileSound(transform.position);
                StartCoroutine(FallCubeAndTile(hit.collider.gameObject));
            }
        }
    }


    public IEnumerator FallCubeAndTile(GameObject tileObj)
    {
        isFalling = true;

        // Configuracio de la caiguda
        float tileFallSpeed = 0f;          // Velocitat de caiguda de la tile (s'accelera)
        float blockFallFactor = 0.5f;      // Prisma cau a la meitat de velocidad
        float tileRotSpeed = 300f;         // Velocitat de rotacio de la tile

        Vector3 tileRotAxis = Vector3.right;

        float gravity = 25f;
        float timeout = 1f;
        float timer = 0f;

        // Preparar la tile per la caiguda
        Rigidbody tileRb = null;
        if (tileObj != null)
        {
            tileRb = tileObj.GetComponent<Rigidbody>();
            if (tileRb == null)
            {
                tileRb = tileObj.AddComponent<Rigidbody>();
            }

            Collider tileCol = tileObj.GetComponent<Collider>();
            if (tileCol != null)
            {
                tileCol.enabled = false;
            }

            tileRb.isKinematic = true;
        }


        // Caiguda Prisma i Tile

        while (timer < timeout)
        {
            timer += Time.deltaTime;

            // Acceleració gravetat
            tileFallSpeed += gravity * Time.deltaTime;
            float tileStep = tileFallSpeed * Time.deltaTime;

            // Moure el Prisma
            transform.position += Vector3.down * tileStep * blockFallFactor;

            // Moure i Rotar la Tile
            if (tileObj != null)
            {
                tileObj.transform.position += Vector3.down * tileStep;
                tileObj.transform.Rotate(tileRotAxis, tileRotSpeed * Time.deltaTime, Space.World);
            }

            yield return null;
        }


        // Fi de caiguda - Game Over

        // Destruir la tile (no cal fer-ho perque al reiniciar el nivell es reinicia tot)
        //if (tileObj != null)
        //{
        //    Destroy(tileObj);
        //}

        isFalling = false;
        LevelManager.Instance.GameOver();
    }

    // Reinicia el nivell al estat inicial
    public void ResetToStart()
    {
        isMoving = false;
        isFalling = false;
        isWinning = false;
        rotRemainder = 0;
        currentOrientation = PrismOrientation.Standing;
        
        if (TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        
        inputReleased = true;
        timerIniciNivell = 1f;
    }
}