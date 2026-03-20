using System.Collections;
using UnityEngine;

// Animacions pont
public class BridgeTile : MonoBehaviour
{
    [Header("Configuració d'Animació")]
    public float flashDuration = 0.05f;
    
    [Header("Textures")]
    public Texture greenTileTexture;
    public Texture redTileTexture;
    
    private MeshRenderer meshRenderer;
    private Collider bridgeCollider;
    private Material bridgeMaterial;
    private Texture originalTexture;
    private bool isAnimating = false;
    private bool isVisible = false;

    void Awake()
    {
        // Obtenir components del pont
        meshRenderer = GetComponent<MeshRenderer>();
        bridgeCollider = GetComponent<Collider>();
        
        if (meshRenderer != null)
        {
            // Crear una copia material
            bridgeMaterial = meshRenderer.material;
            originalTexture = bridgeMaterial.mainTexture;
        }
    }

    // Activar i desactivar animacio
    public void Toggle()
    {
        if (isAnimating) return;
        
        if (isVisible)
        {
            // Mostrar tile vermell i apagar
            StartCoroutine(HideBridge());
        }
        else
        {
            // Mostrar tile verd i apareixer
            StartCoroutine(ShowBridge());
        }
    }

    // Funcio mostrar pont
    private IEnumerator ShowBridge()
    {
        isAnimating = true;
        
        // Activem i mostrem textura verda
        if (meshRenderer != null)
        {
            meshRenderer.enabled = true;
            if (greenTileTexture != null)
            {
                bridgeMaterial.mainTexture = greenTileTexture;
            }
        }
        yield return new WaitForSeconds(flashDuration);
        
        // Tornar a textura pont
        if (meshRenderer != null)
        {
            bridgeMaterial.mainTexture = originalTexture;
        }
        if (bridgeCollider != null)
        {
            bridgeCollider.enabled = true;
        }
        
        isVisible = true;
        isAnimating = false;
    }

    // Funcio treure pont
    private IEnumerator HideBridge()
    {
        isAnimating = true;
        
        // Desactivem colisio
        if (bridgeCollider != null)
        {
            bridgeCollider.enabled = false;
        }
        
        // Mostrem la textura vermella
        if (meshRenderer != null && redTileTexture != null)
        {
            bridgeMaterial.mainTexture = redTileTexture;
        }
        yield return new WaitForSeconds(flashDuration);
        
        // Desactivem l'objecte
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
            // Restaurem la textura perque quan s'activi no aparegui la vermella
            bridgeMaterial.mainTexture = originalTexture;
        }
        
        isVisible = false;
        isAnimating = false;
    }

    // Tornar al pont original
    public void ResetBridge()
    {
        StopAllCoroutines();
        isAnimating = false;
        isVisible = false;
        
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
            bridgeMaterial.mainTexture = originalTexture;
        }
        
        if (bridgeCollider != null)
        {
            bridgeCollider.enabled = false;
        }
    }
    
    // Inicialitza ponts
    public void SetInitialState(bool visible)
    {
        isVisible = visible;
        
        if (meshRenderer != null)
        {
            meshRenderer.enabled = visible;
        }
        
        if (bridgeCollider != null)
        {
            bridgeCollider.enabled = visible;
        }
    }

    void OnDestroy()
    {
        // Netegem el material creat
        if (bridgeMaterial != null)
        {
            Destroy(bridgeMaterial);
        }
    }
}
