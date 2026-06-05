using UnityEngine;

public class TextureAnimator : MonoBehaviour
{
    public float speed = 1.0f; // Speed of the texture movement
    private Renderer rend;
    private Terrain terrain;

    void Start()
    {
        // Get the Renderer component from the object
        rend = GetComponent<Renderer>();

        // If Renderer is not found, try to get the Terrain component
        if (rend == null)
        {
            terrain = GetComponent<Terrain>();
            if (terrain == null)
            {
                Debug.LogError("No Renderer or Terrain component found on " + gameObject.name);
            }
        }
    }

    void Update()
    {
        // Movement along the X axis based on time and speed
        float offsetX = Time.time * speed;

        if (rend != null)
        {
            // Apply the movement only on the X axis for standard Renderer
            rend.material.SetTextureOffset("_MainTex", new Vector2(offsetX, 0));
        }
        else if (terrain != null)
        {
            // Get the terrain material
            Material terrainMaterial = terrain.materialTemplate;
            if (terrainMaterial != null)
            {
                // Apply the movement only on the X axis for the terrain material
                terrainMaterial.SetTextureOffset("_MainTex", new Vector2(offsetX, 0));
            }
            else
            {
                Debug.LogError("No material found on Terrain " + gameObject.name);
            }
        }
    }
}
