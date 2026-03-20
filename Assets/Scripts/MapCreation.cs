using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapCreation : MonoBehaviour
{
    [Header("Configuració")]
    public GameObject playerPrefab;
    public float alturaInicial = 1.0f, tileRiseDuration = 0.6f, maxRandomDelay = 0.4f, startDelay = 2.0f;

    [Header("Prefabs Tiles")]
    public GameObject tileNormal;
    public GameObject tileTaronja;
    public GameObject tilePont;
    
    [Header("Textures per Ponts")]
    public Texture greenTileTexture;
    public Texture redTileTexture;

    [Header("Textura Tile Final")]
    public Texture goalTileTexture;

    [Header("Prefabs Botons")]
    public GameObject cercleButton;
    public GameObject creuButton;
    public GameObject splitButton;

    private Dictionary<string, List<BridgeTile>> bridges = new Dictionary<string, List<BridgeTile>>();
    private int tilesAnimating = 0; 
    private Vector3 mapCenter;
    private GameObject currentPlayer;

    // Guardem les posicions dels cubs petits
    private Vector3 splitSpawn1 = Vector3.zero;
    private Vector3 splitSpawn2 = Vector3.zero;

    private int tileMapLayerIndex = -1;
    private int buttonLayerIndex = -1;

    void Awake()
    {
        tileMapLayerIndex = LayerMask.NameToLayer("Ground");
        buttonLayerIndex = LayerMask.NameToLayer("ButtonLayer");

        if (tileMapLayerIndex == -1)
        {
            Debug.LogError("No existeix la tile Ground");
        }
        if (buttonLayerIndex == -1)
        {
            Debug.LogWarning("No existeix la tile ButtonLayer");
        }
    }

    public void GenerateLevel(TextAsset mapFile, bool isRestart = false)
    {
        StopAllCoroutines();
        if (currentPlayer != null) Destroy(currentPlayer);
        bridges.Clear();
        foreach (Transform child in transform) Destroy(child.gameObject);
        if (mapFile == null) return;

        string[] snums = mapFile.text.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        if (snums.Length < 2) return;

        int sizeX = int.Parse(snums[0]), sizeZ = int.Parse(snums[1]);
        mapCenter = new Vector3(sizeX / 2.0f, 0, sizeZ / 2.0f);
        
        // Resetegem els spawns per si el mapa no en té
        splitSpawn1 = Vector3.zero;
        splitSpawn2 = Vector3.zero;

        StartCoroutine(BuildLevelRoutine(snums, sizeX, sizeZ, isRestart));
    }

    // Tornar al Menu
    public void ClearLevel()
    {
        StopAllCoroutines();
        
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
            currentPlayer = null;
        }
        
        bridges.Clear();
        
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    // Animacions
    public void AnimateLevelWin() => StartCoroutine(EndRoutine(true));
    public void AnimateLevelLose() => StartCoroutine(EndRoutine(false));

    IEnumerator EndRoutine(bool isWin)
    {
        if (currentPlayer != null) currentPlayer.SetActive(false);
        List<Transform> tiles = new List<Transform>();
        foreach (Transform child in transform) tiles.Add(child);

        foreach (Transform t in tiles)
            StartCoroutine(isWin ? AnimateTileWin(t, UnityEngine.Random.Range(0f, 0.5f)) 
                                 : AnimateTileLose(t, UnityEngine.Random.Range(0f, 0.6f)));
        yield return new WaitForSeconds(2.0f);
    }

    IEnumerator AnimateTileWin(Transform t, float delay)
    {
        yield return new WaitForSeconds(delay);
        float elapsed = 0f;
        while ((elapsed += Time.deltaTime) < 1.5f) {
            t.position += Vector3.up * 15f * Time.deltaTime;
            t.RotateAround(mapCenter, Vector3.up, 180f * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator AnimateTileLose(Transform t, float delay)
    {
        yield return new WaitForSeconds(delay);
        float elapsed = 0f;
        while ((elapsed += Time.deltaTime) < 2.0f) {
            t.position += Vector3.down * (5f + elapsed * 15f) * Time.deltaTime;
            t.Rotate(Vector3.right * 50f * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator BuildLevelRoutine(string[] snums, int sizeX, int sizeZ, bool isRestart)
    {
        List<Transform> allTiles = new List<Transform>();
        Vector3 playerStart = Vector3.zero;
        bool hasPlayer = false;
        float startY = -20f, targetY = -0.05f;

        for (int z = 0; z < sizeZ; z++) {
            for (int x = 0; x < sizeX; x++) {
                int idx = z * sizeX + x + 2;
                if (idx >= snums.Length) continue;
                
                int vZ = sizeZ - 1 - z;
                GameObject obj = ProcessCell(snums[idx], x, vZ, startY);
                if (obj != null) {
                    allTiles.Add(obj.transform);
                    if (snums[idx] == "7") { playerStart = new Vector3(x, 15f, vZ); hasPlayer = true; }
                }
            }
        }

        yield return new WaitForSeconds(isRestart ? 0.5f : startDelay);

        foreach (Transform t in allTiles) {
            tilesAnimating++;
            StartCoroutine(AnimateTileUp(t, startY, targetY, tileRiseDuration, UnityEngine.Random.Range(0f, maxRandomDelay)));
        }
        while (tilesAnimating > 0) yield return null;

        // Iniciar Jugador
        if (hasPlayer && playerPrefab != null) {
            currentPlayer = Instantiate(playerPrefab, playerStart, Quaternion.identity);
            currentPlayer.transform.SetParent(null, false);
            
            // Configurar al player punts spawn cubs petits
            var blockCtrl = currentPlayer.GetComponent<BlockControl>();
            if (blockCtrl != null)
            {
                if (splitSpawn1 != Vector3.zero) blockCtrl.spawnPos1 = splitSpawn1;
                if (splitSpawn2 != Vector3.zero) blockCtrl.spawnPos2 = splitSpawn2;
                blockCtrl.activeMaterial = Resources.Load<Material>("Materials/Cube");
                blockCtrl.inactiveMaterial = Resources.Load<Material>("Materials/Gris");
            }

            var ms = currentPlayer.GetComponentInChildren<MovePrism>();
            if (ms)
            {
                ms.enabled = false;

                if (tileMapLayerIndex != -1)
                {
                    ms.tileLayer = 1 << tileMapLayerIndex;
                }
            }

            float elapsed = 0f;
            float dur = 0.5f;
            Vector3 sPos = currentPlayer.transform.position;
            Vector3 ePos = new Vector3(sPos.x, alturaInicial, sPos.z);
            while (elapsed < dur) {
                elapsed += Time.deltaTime;
                currentPlayer.transform.position = Vector3.Lerp(sPos, ePos, (elapsed/dur) * (elapsed/dur));
                yield return null;
            }
            currentPlayer.transform.position = ePos;
            if (ms) { 
                ms.enabled = true; 
                ms.ResetToStart(); 
            }
        }
    }

    IEnumerator AnimateTileUp(Transform t, float sY, float eY, float dur, float del)
    {
        yield return new WaitForSeconds(del);
        float el = 0f;
        Vector3 sP = new Vector3(t.position.x, sY, t.position.z), eP = new Vector3(t.position.x, eY, t.position.z);
        t.position = sP;
        while (el < dur) {
            el += Time.deltaTime;
            t.position = Vector3.Lerp(sP, eP, Mathf.Sin((el/dur) * Mathf.PI * 0.5f));
            yield return null;
        }
        t.position = eP; tilesAnimating--;
    }

    GameObject ProcessCell(string data, int x, int z, float y)
    {
        string[] p = data.Split(':');
        string type = p[0], id = p.Length > 1 ? p[1] : "";
        Vector3 pos = new Vector3(x, y, z);
        GameObject obj = null;

        switch (type) {
            // Buit
            case "1": return null;
            
            // Terra Normal i Spawn
            case "2": case "7": 
                obj = Instantiate(tileNormal, pos, transform.rotation); 
                obj.AddComponent<TileInfo>().type = TileType.Normal;
                break;

            // Llocs on apareixen els cubs petits
            case "01": 
                obj = Instantiate(tileNormal, pos, transform.rotation);
                obj.AddComponent<TileInfo>().type = TileType.Normal;
                splitSpawn1 = new Vector3(x, 0.5f, z); 
                break;
            case "02": 
                obj = Instantiate(tileNormal, pos, transform.rotation);
                obj.AddComponent<TileInfo>().type = TileType.Normal;
                splitSpawn2 = new Vector3(x, 0.5f, z);
                break;

            // Terra fragil
            case "3": 
                obj = Instantiate(tileTaronja, pos, transform.rotation);
                obj.AddComponent<TileInfo>().type = TileType.Orange; 
                break;

            // Boto partir
            case "4": obj = SetupButton(pos, splitButton, ButtonType.Split, ""); break;
            // Boto rodo
            case "5": obj = SetupButton(pos, cercleButton, ButtonType.Soft, id); break;
            // Boto X
            case "6": obj = SetupButton(pos, creuButton, ButtonType.Hard, id); break;
            // Final
            case "8": 
                obj = Instantiate(tileNormal, pos, transform.rotation);
                
                // Aplicar la textura del goal
                if (goalTileTexture != null)
                {
                    var meshRenderer = obj.GetComponent<MeshRenderer>();
                    if (meshRenderer != null)
                    {
                        meshRenderer.enabled = true;
                        Material mat = new Material(meshRenderer.material);
                        mat.mainTexture = goalTileTexture;
                        meshRenderer.material = mat;
                    }
                }
                else
                {
                    if(obj.GetComponent<MeshRenderer>()) obj.GetComponent<MeshRenderer>().enabled = false;
                }
                
                obj.AddComponent<TileInfo>().type = TileType.Goal; 
                break;
            // Ponts   
            case "9": 
                obj = Instantiate(tilePont, pos, transform.rotation);
                var b = obj.AddComponent<BridgeTile>();
                
                // Configurar les textures del pont
                b.greenTileTexture = greenTileTexture;
                b.redTileTexture = redTileTexture;
                
                // Configurar estat inicial (invisible)
                b.SetInitialState(false);
                
                if(obj.GetComponent<TileInfo>() == null) obj.AddComponent<TileInfo>().type = TileType.Normal;
                
                if (!bridges.ContainsKey(id)) bridges[id] = new List<BridgeTile>();
                bridges[id].Add(b);
                break;
        }

        if (obj)
        {
            obj.transform.parent = transform;

            if (tileMapLayerIndex != -1)
            {
                bool isButton = type == "4" || type == "5" || type == "6";

                if (isButton)
                {
                    obj.layer = tileMapLayerIndex;
                }
                else
                {
                    SetLayerRecursively(obj, tileMapLayerIndex);
                }
            }
        }
        return obj;
    }

    GameObject SetupButton(Vector3 pos, GameObject prefab, ButtonType bType, string id)
    {
        GameObject baseT = Instantiate(tileNormal, pos, transform.rotation);
        
        // Afegir un tile normal sota del boto
        baseT.AddComponent<TileInfo>().type = TileType.Normal;

        GameObject btn = Instantiate(prefab, pos + new Vector3(0, 0.1f, 0), transform.rotation);
        btn.transform.parent = baseT.transform;

        if (buttonLayerIndex != -1) SetLayerRecursively(btn, buttonLayerIndex);

        var logic = btn.AddComponent<ButtonLogic>();
        logic.type = bType; logic.bridgeId = id;

        var col = btn.GetComponent<BoxCollider>() ?? btn.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = Vector3.one * 0.5f; col.center = new Vector3(0, 0.25f, 0);
        return baseT;
    }

    public void ToggleBridge(string id) { if (bridges.ContainsKey(id)) foreach (var b in bridges[id]) b.Toggle(); }

    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;
        foreach (Transform child in obj.transform) SetLayerRecursively(child.gameObject, newLayer);
    }
}

// CLASSES EXTRA
public enum TileType { Normal, Orange, Goal, Void, Splitter }
public class TileInfo : MonoBehaviour { public TileType type; }