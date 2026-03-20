using UnityEngine;

public enum ButtonType { Soft, Hard, Split }

public class ButtonLogic : MonoBehaviour
{
    [Header("Configuració")]
    public string bridgeId;     
    public ButtonType type;     

    private bool isPressed = false; // Evita activar en bucle quan som a sobre

    // Es crida mentres algu estigui a sobre
    private void OnTriggerStay(Collider other)
    {
        // Si ja esta apretat i som a sobre no es tora a fer trigger
        if (isPressed) return;

        // PRISMA GRAN
        MovePrism prism = other.GetComponent<MovePrism>();
        if (prism != null)
        {
            // Nomes detectem quan el prisma esta quiet per evitar bugs
            if (prism.isMoving) return;

            if (type == ButtonType.Split)
            {
                if (prism.currentOrientation == MovePrism.PrismOrientation.Standing)
                {
                    AudioManager.Instance.PlaySplitSound(transform.position);
                    ActivateSplit(other.gameObject);
                    isPressed = true;
                    // Despres de moure i que pasi una mica de temps per que no es reactivi, l'activem
                    Invoke(nameof(ResetButton), 0.1f);
                }
            }
            else if (type == ButtonType.Hard)
            {
                if (prism.currentOrientation == MovePrism.PrismOrientation.Standing)
                {
                    AudioManager.Instance.PlayButtonSound(transform.position);
                    ToggleMyBridge();
                    isPressed = true;
                }
            }
            else if (type == ButtonType.Soft)
            {
                AudioManager.Instance.PlayButtonSound(transform.position);
                // Soft (Rodo) s'activa sempre que estiguis quiet
                ToggleMyBridge();
                isPressed = true;
            }
            return;
        }

        // CUBS PETITS
        MoveBox smallCube = other.GetComponent<MoveBox>();
        if (smallCube != null)
        {
            // Els cubs petits només activen botons SOFT
            if (type == ButtonType.Soft)
            {
                AudioManager.Instance.PlayButtonSound(transform.position);
                ToggleMyBridge();
                isPressed = true;
            }
        }
    }

    // Quan sortim del botó, es reseteja el estat de no pressed
    private void OnTriggerExit(Collider other)
    {
        // El que surt es el que ha activat el boto
        if (other.GetComponent<MovePrism>() != null || other.GetComponent<MoveBox>() != null)
        {
            isPressed = false;
        }
    }

    // Reseteja el botó (Si no el boto de split com que no detectava que sortiem quan el tornavem a apretar no s'activava)
    void ResetButton()
    {
        isPressed = false;
        Debug.Log("Botó Split resetejat");
    }

    void ToggleMyBridge()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.mapCreator != null)
        {
            Debug.Log($"Botó {type} activat. Activats ponts amb ID: {bridgeId}");
            LevelManager.Instance.mapCreator.ToggleBridge(bridgeId);
        }
    }

    void ActivateSplit(GameObject playerObj)
    {
        var controller = playerObj.GetComponentInParent<BlockControl>();
        if (controller != null)
        {
            controller.ForceSplitMode();
        }
    }
}