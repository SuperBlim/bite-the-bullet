using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMaterialColor : MonoBehaviour
{
    public Color[] colors = new Color[4]
    {
        new Color32(189, 189, 189, 255),
        new Color32(35, 18, 189, 255),
        new Color32(189, 18, 18, 255),
        new Color32(189, 160, 18, 255)
    };
    public Color[] bgcolors = new Color[4]
    {
        new Color32(189, 189, 189, 255),
        new Color32(35, 18, 189, 255),
        new Color32(189, 18, 18, 255),
        new Color32(189, 160, 18, 255)
    };
    public Color[] watercolors = new Color[4]
    {
        new Color32(189, 189, 189, 255),
        new Color32(35, 18, 189, 255),
        new Color32(189, 18, 18, 255),
        new Color32(189, 160, 18, 255)
    };
    private float speed = 5.0f;
    
    private int index = 0;
    public Material material;
    public Material water1;
    public Material water2;
    public Camera cam;
    // Start is called before the first frame update
    void Start()
    {
        // if (colors.Length > 0)
        // {
        //     SetColorInstant(0);
        // }
    }

    // Update is called once per frame
    void Update()
    {
		
        if (colors.Length > 0)
        {
            Color targetColor = colors[index];
            Color water1color = watercolors[index];
            Color water2color = watercolors[index+4];
            Color CameraColor = bgcolors[index];
            if (material != null)
            {
                material.color = Color.Lerp(material.color, targetColor, Time.deltaTime * speed);
                water1.color = Color.Lerp(water1.color, water1color, Time.deltaTime * speed);
                water2.color = Color.Lerp(water2.color, water2color, Time.deltaTime * speed);
            }
            if (cam != null)
            {
                cam.backgroundColor = Color.Lerp(cam.backgroundColor, CameraColor, Time.deltaTime * speed);
            }
        }
    }

    // Use this when the material colour should change
    public void SetMaterialColor(int value)
    {
        if (value >= 0 && value < colors.Length)
        {
            index = value;
        }
    }

    public void SetColorInstant(int numb)
    {
        if (material != null)
        {
            material.color = colors[numb];
            water1.color = watercolors[numb];
            cam.backgroundColor = bgcolors[numb];
            water2.color = watercolors[numb + 4];
        }
    }
}
