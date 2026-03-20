using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class BlockControl : MonoBehaviour
{
    [Header("Objectes Fills")]
    public GameObject cubDoble;  
    public GameObject cub1;      
    public GameObject cub2;      
    
    [Header("Spawn de Particions")]
    public Vector3 spawnPos1; 
    public Vector3 spawnPos2;

    [Header("Materials")]
    public Material activeMaterial;
    public Material inactiveMaterial;

    private bool isSplit = false;
    
    void Start() 
    {
        SetPrismMode(true);

    }

    void Update() 
    {
        if (isSplit) 
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame) 
            {
                if (!IsActiveCubeMoving()) 
                {
                    SwitchActiveCube();
                }
            }
            CheckMerge(); //Funcio reunir
        }
    }

    // Funcio saber si el cub s'esta movent
    bool IsActiveCubeMoving()
    {
        var m1 = cub1.GetComponent<MoveBox>();
        var m2 = cub2.GetComponent<MoveBox>();

        // Si controlem el Cub 1 i es mou -> True
        if (m1.enabled && m1.bMoving) return true;
        
        // Si controlem el Cub 2 i es mou -> True
        if (m2.enabled && m2.bMoving) return true;

        return false;
    }

    void CheckMerge() 
    {
        float dist = Vector3.Distance(cub1.transform.position, cub2.transform.position);
        if (Mathf.Abs(dist - 1.0f) < 0.1f) 
        {
            MergeCubes();
        }
    }

    void MergeCubes() 
    {
        AudioManager.Instance.PlaySplitSound(transform.position);

        // Canvi centre i posar-lo en la posicio correcta
        Vector3 midPoint = (cub1.transform.position + cub2.transform.position) / 2.0f;
        float deltaX = Mathf.Abs(cub1.transform.position.x - cub2.transform.position.x);
        
        MovePrism prismScript = cubDoble.GetComponent<MovePrism>();
        cubDoble.transform.rotation = Quaternion.identity; 
        
        if (deltaX > 0.5f) 
        {
            prismScript.currentOrientation = MovePrism.PrismOrientation.LayingX;
            cubDoble.transform.Rotate(0, 0, 90); 
        }
        else 
        {
            prismScript.currentOrientation = MovePrism.PrismOrientation.LayingZ;
            cubDoble.transform.Rotate(90, 0, 0);
        }

        cubDoble.transform.position = midPoint;

        // Desactivar petits
        cub1.SetActive(false);
        cub2.SetActive(false);

        cubDoble.SetActive(true);
        isSplit = false;

        prismScript.ResetToStart();
        prismScript.currentOrientation = (deltaX > 0.5f) ? MovePrism.PrismOrientation.LayingX : MovePrism.PrismOrientation.LayingZ;
        prismScript.SnapTransform();
    }

    // Forca el mode de divisio del prisma
    public void ForceSplitMode() 
    {
        if (!isSplit) 
        {
            isSplit = true;
            SplitPrism(); 
            
            cubDoble.SetActive(false);
            cub1.SetActive(true);
            cub2.SetActive(true);

            var m1 = cub1.GetComponent<MoveBox>();
            var m2 = cub2.GetComponent<MoveBox>();
            
            if (m1) { m1.ResetState(); m1.enabled = true; }
            if (m2) { m2.ResetState(); m2.enabled = false; }


            ApplyMaterials(m1.enabled);
        }
    }

    // Canvia el cub actiu entre cub1 i cub2
    void SwitchActiveCube() 
    {
        var m1 = cub1.GetComponent<MoveBox>();
        var m2 = cub2.GetComponent<MoveBox>();
        if (m1 != null && m2 != null) 
        {
            bool is1Active = m1.enabled;
            m1.enabled = !is1Active;
            m2.enabled = is1Active;

            ApplyMaterials(m1.enabled);
        }
    }

    void ApplyMaterials(bool cub1IsActive) 
    {
        StopAllCoroutines();

        if (cub1IsActive) 
        {
            // Cub 1 activat 2 gris
            SetCubeMaterial(cub1, activeMaterial);
            SetCubeMaterial(cub2, inactiveMaterial);

            StartCoroutine(FlashColor(cub1, inactiveMaterial, activeMaterial, 0.5f, 3));
        }
        else 
        {
            // Cub 2 activat 1 gris
            SetCubeMaterial(cub1, inactiveMaterial);
            SetCubeMaterial(cub2, activeMaterial);

            StartCoroutine(FlashColor(cub2, inactiveMaterial, activeMaterial, 0.5f, 3));
        }
    }

    IEnumerator FlashColor(GameObject cube, Material colorA, Material colorB, float duration, int count)
    {
        MeshRenderer renderer = cube.GetComponent<MeshRenderer>();
        if (renderer == null) renderer = cube.GetComponentInChildren<MeshRenderer>();

        if (renderer == null || colorA == null || colorB == null) yield break;

        float flashDuration = duration / (float)(count * 2); // Duracio de cada canvi animacio/canvis

        // Es fa parpallegar de color count vegades
        for (int i = 0; i < count; i++) 
        {
            // 1. Cambiar a Color A (Blanc)
            renderer.material = colorA;
            yield return new WaitForSeconds(flashDuration);

            // 2. Cambiar a Color B (Taronja)
            renderer.material = colorB;
            yield return new WaitForSeconds(flashDuration);
        }

        // Color final ha de ser taronja
        renderer.material = colorB;
    }

    // Assigna el material al cub passat per parametre
    void SetCubeMaterial(GameObject cube, Material material) 
    {
        MeshRenderer renderer = cube.GetComponent<MeshRenderer>();
        if (renderer == null)
        {
            renderer = cube.GetComponentInChildren<MeshRenderer>();
        }

        if (renderer != null && material != null)
        {
            renderer.material = material;
        }
    }

    // Configura el mode prisma o mode divisio
    void SetPrismMode(bool prismMode)
    {
        if (prismMode)
        {
            cubDoble.SetActive(true);
            cub1.SetActive(false);
            cub2.SetActive(false);
            isSplit = false;
        }
        else ForceSplitMode();
    }

    // Divide el prisma en dos cubs
    void SplitPrism()
    {
        if (spawnPos1 == Vector3.zero && spawnPos2 == Vector3.zero)
        {
            spawnPos1 = cubDoble.transform.position;
            spawnPos2 = cubDoble.transform.position;
        }
        cub1.transform.position = spawnPos1;
        cub2.transform.position = spawnPos2;
        cub1.transform.rotation = Quaternion.identity;
        cub2.transform.rotation = Quaternion.identity;
    }
}