using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LoaderText : MonoBehaviour
{
    TMP_Text textMesh;
    Mesh mesh;

    Vector3[] vertices;
    private void Start()
    {
        textMesh = GetComponent<TMP_Text>();
       
    }

    private void Update()
    {
        textMesh.ForceMeshUpdate();
        mesh = textMesh.mesh;
        vertices = mesh.vertices;

        for (int i =0; i<textMesh.textInfo.characterCount; i++)
        {
            TMP_CharacterInfo c = textMesh.textInfo.characterInfo[i];

            int index = c.vertexIndex;
            Vector3 offset = Wobble(Time.time + i);
            vertices[index] += offset;
            vertices[index + 1] += offset;
            vertices[index + 2] += offset;
            vertices[index + 3] += offset;
        }

        mesh.vertices = vertices;
        textMesh.canvasRenderer.SetMesh(mesh);
    }

    Vector2 Wobble(float time )
    {
        
        return new Vector2(Mathf.Cos(time * 10f) * 10, Mathf.Sin(time * 5f) * 10);
    }
}
