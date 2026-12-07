using System.Collections.Generic;
using UnityEngine;
using GridCoords = UnityEngine.Vector2Int;

public class TerrainInstantiator : MonoBehaviour {
    [SerializeField] private Terrain originalTerrainPrefab;
    internal Terrain terrainPrefabCopy;
    [SerializeField] internal Follow followScript;
    internal int terrainSize;
    private const int viewDistance = 1;
    private Dictionary<GridCoords, Terrain> activeTerrains = new Dictionary<GridCoords, Terrain>();
    private GridCoords currTerrainCoords;

    void Awake() {
        terrainPrefabCopy = Instantiate(originalTerrainPrefab);
        TerrainData clonedData = Instantiate(originalTerrainPrefab.terrainData);
        terrainPrefabCopy.terrainData = clonedData;
        TerrainCollider tCollider = terrainPrefabCopy.GetComponent<TerrainCollider>();
        tCollider.terrainData = clonedData;
        terrainPrefabCopy.materialTemplate = originalTerrainPrefab.materialTemplate;
        terrainSize = (int)clonedData.size.x;
        makeSelfTiling(clonedData);   
        clonedData.SyncHeightmap();   
        terrainPrefabCopy.Flush();
    }

    void Start() {
        currTerrainCoords = getTerrainCoordsFromWorld(followScript.avgCenter);
        updateVisibleChunks();
    }

    void Update() {
        GridCoords centerCoords = getTerrainCoordsFromWorld(followScript.avgCenter);
        if(centerCoords != currTerrainCoords || activeTerrains.Count == 0) {
            currTerrainCoords = centerCoords;
            updateVisibleChunks();
        }
    }
    
    void makeSelfTiling(TerrainData td) { 
        int res = td.heightmapResolution; 
        float[,] heights = td.GetHeights(0, 0, res, res); 
        for(int y = 0; y < res; y++) heights[y, res - 1] = heights[y, 0];
        for(int x = 0; x < res; x++) heights[res - 1, x] = heights[0, x]; 
        td.SetHeights(0, 0, heights); 
    } 

    void updateVisibleChunks() {
        HashSet<GridCoords> requiredCoords = new HashSet<GridCoords>();
        for(int x = -viewDistance; x <= viewDistance; x++) {
            for(int y = -viewDistance; y <= viewDistance; y++) {
                GridCoords coords = new GridCoords(currTerrainCoords.x + x, currTerrainCoords.y + y);
                requiredCoords.Add(coords);
                if(!activeTerrains.ContainsKey(coords)) {
                    Vector3 wPos = new Vector3(coords.x * terrainSize, terrainPrefabCopy.transform.position.y, coords.y * terrainSize);
                    Terrain newTerrain = Instantiate(terrainPrefabCopy, wPos, Quaternion.identity);
                    activeTerrains.Add(coords, newTerrain);
                }
            }
        }
        List<GridCoords> terrainsToRemove = new List<GridCoords>();
        foreach(var entry in activeTerrains) if(!requiredCoords.Contains(entry.Key)) terrainsToRemove.Add(entry.Key);
        foreach(var coords in terrainsToRemove) {
            if(activeTerrains[coords] != null) Destroy(activeTerrains[coords].gameObject);
            activeTerrains.Remove(coords);
        }
        UpdateTerrainNeighbors();
    }

    private void UpdateTerrainNeighbors() {
        foreach(var kvp in activeTerrains) {
            GridCoords coords = kvp.Key;
            Terrain terrain = kvp.Value;
            if(terrain == null) continue;
            activeTerrains.TryGetValue(new GridCoords(coords.x - 1, coords.y), out Terrain left);
            activeTerrains.TryGetValue(new GridCoords(coords.x, coords.y + 1), out Terrain top);
            activeTerrains.TryGetValue(new GridCoords(coords.x + 1, coords.y), out Terrain right);
            activeTerrains.TryGetValue(new GridCoords(coords.x, coords.y - 1), out Terrain bottom);
            terrain.SetNeighbors(left, top, right, bottom);
        }
    }

    public GridCoords getTerrainCoordsFromWorld(Vector3 wPos) {
        int x = Mathf.FloorToInt(wPos.x / terrainSize);
        int z = Mathf.FloorToInt(wPos.z / terrainSize);
        return new GridCoords(x, z);
    }

    public Terrain getCurrTerrain(Vector3 callerPos) {
        GridCoords coords = getTerrainCoordsFromWorld(callerPos);
        if(activeTerrains.TryGetValue(coords, out Terrain newCurrTerrain)) return newCurrTerrain;
        return null;
    }
}
