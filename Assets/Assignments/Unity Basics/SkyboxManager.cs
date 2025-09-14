using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyboxManager : MonoBehaviour
{
    public Texture panoramaTexture; // Assign in Inspector or via Resources.Load

    void Start()
    {
        if (panoramaTexture == null)
        {
            Debug.LogError("❌ Please assign a panoramic 360° texture in the inspector.");
            return;
        }

        // Create a new material with Skybox/Panoramic shader
        Material skyboxMat = new Material(Shader.Find("Skybox/Panoramic"));

        // Set the panoramic texture
        skyboxMat.SetTexture("_MainTex", panoramaTexture);

        // Set correct mapping and image type
        skyboxMat.SetFloat("_Mapping", 1); // 1 = Latitude-Longitude Layout
        skyboxMat.SetFloat("_ImageType", 0); // 0 = 360 Degree
        skyboxMat.SetFloat("_Exposure", 1.2f); // Slight brightness boost

        // Apply to scene skybox
        RenderSettings.skybox = skyboxMat;

        Debug.Log("✅ 360° Skybox applied successfully.");
    }
}
