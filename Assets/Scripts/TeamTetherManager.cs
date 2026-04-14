using UnityEngine;

public class TeamTetherManager : MonoBehaviour
{
    public static TeamTetherManager Instance { get; private set; }

    [Header("Tether Settings")]
    public float maxTetherRadius = 10f; 
    public float warningRadius = 7f;    

    [Header("Visuals")]
    public MeshRenderer areaRenderer;
    public Color safeColor = new Color(1f, 1f, 1f, 0.2f); 
    public Color dangerColor = new Color(1f, 0f, 0f, 0.6f); 

    private Vector3 currentCenter;
    private MaterialPropertyBlock propBlock;
    
    private float debugTimer = 0f;

    private void Awake()
    {
        Instance = this;
        if (areaRenderer == null) areaRenderer = GetComponent<MeshRenderer>();
        propBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        PlayerMovement[] allPlayers = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);

        if (allPlayers.Length == 0) return;

        Vector3 center = Vector3.zero;
        foreach (var p in allPlayers)
        {
            center += p.transform.position;
        }
        currentCenter = center / allPlayers.Length;
        
        transform.position = new Vector3(currentCenter.x, 0.01f, currentCenter.z);

        float maxDistance = 0f;
        foreach (var p in allPlayers)
        {
            float dist = Vector2.Distance(new Vector2(p.transform.position.x, p.transform.position.z), new Vector2(currentCenter.x, currentCenter.z));
            if (dist > maxDistance)
            {
                maxDistance = dist;
            }
        }
        
        if (areaRenderer != null)
        {
            Color targetColor = safeColor;

            if (maxDistance > warningRadius)
            {
                float dangerPercent = Mathf.InverseLerp(warningRadius, maxTetherRadius, maxDistance);
                targetColor = Color.Lerp(safeColor, dangerColor, dangerPercent);
            }

            areaRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor("_BaseColor", targetColor); 
            propBlock.SetColor("_Color", targetColor);     
            areaRenderer.SetPropertyBlock(propBlock);
        }
    }

    public Vector3 GetCenter()
    {
        return currentCenter;
    }
}