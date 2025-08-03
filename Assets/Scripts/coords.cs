using System.IO.Compression;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class coords : MonoBehaviour
{
    float x, y, z;
    static public GameObject line;

    public coords(float _x, float _y)
    {
        x = _x;
        y = _y;
        z = 0;
    }

    static public void DrawLine(coords startPos, coords endPos, float width, Color colour)
    {
        width = 0.1f;

        line = new GameObject("Guideline");

        LineRenderer lineRenderer = line.AddComponent<LineRenderer>();
        lineRenderer.material = new Material(Shader.Find("Unlit/Color"));
        lineRenderer.material.color = colour;
        lineRenderer.positionCount = 2;
        lineRenderer.sortingOrder = 1;

        lineRenderer.SetPosition(0, new Vector3(startPos.x, startPos.y, startPos.z));

        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;
    }

    static public void UpdateLine(coords startPos, coords endPos)
    {
        LineRenderer lineRenderer = line.GetComponent<LineRenderer>();

        Vector3[] positions =
        {
            new Vector3 (startPos.x, startPos.y, startPos.z),
            new Vector3 (endPos.x, endPos.y, endPos.z)
        };

        lineRenderer.SetPositions(positions);
    }
}
