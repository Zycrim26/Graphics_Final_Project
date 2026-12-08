using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.HableCurve;

public class Tile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static Mesh GenHexMesh(float radius, float height)
    {
        Mesh mesh = new Mesh();

        const int VERTEX_COUNT = 30;

        Vector3[] positions = new Vector3[VERTEX_COUNT];
        Vector2[] uvs = new Vector2[VERTEX_COUNT];
        Vector3[] normals = new Vector3[VERTEX_COUNT];

        List<int> indicies = new List<int>();
        int i;

        float pi = 3.14f;
        float thetaStep = 2 * pi / 6;
        float theta;
        //Top Face

        int segments = 6;
        Vector3 center = new Vector3(0, height / 2, 0);

        positions[0] = center;
        uvs[0] = new Vector2((positions[0].x / radius) / 2 + 0.5f, (positions[0].z / radius) / 2 + 0.5f);
        normals[0] = Vector3.up;

        int vert_length = 1;

        //Top Face Verticies
        i = 1;

        //1

        for (i = 0; i <= segments; i++)
        {
            theta = i * thetaStep;
            positions[vert_length] = new Vector3(Mathf.Cos(theta) * radius, center.y, Mathf.Sin(theta) * radius);
            uvs[vert_length] = new Vector2((positions[vert_length].x / radius) / 2 + 0.5f, (positions[vert_length].z / radius) / 2 + 0.5f);
            normals[vert_length] = Vector3.up;
            vert_length++;
        }

        //7

        int bottom_center = vert_length;
        positions[bottom_center] = -center;
        uvs[bottom_center] = new Vector2((positions[vert_length].x / radius) / 2 + 0.5f, (positions[vert_length].z / radius) / 2 + 0.5f);
        normals[bottom_center] = Vector3.down;
        vert_length++;

        //8

        //Bottom Face Verticies
        for (i = 0; i <= segments; i++)
        {
            theta = i * thetaStep;
            positions[vert_length] = new Vector3(Mathf.Cos(theta) * radius, -center.y, Mathf.Sin(theta) * radius);
            uvs[vert_length] = new Vector2((positions[vert_length].x / radius) / 2 + 0.5f, (positions[vert_length].z / radius) / 2 + 0.5f);
            normals[vert_length] = Vector3.down;
            vert_length++;
        }

        //8 + 7 = 15




        int sidestart = vert_length;

        //Top Side Verticies
        for (i = 0; i <= segments; i++)
        {
            theta = i * thetaStep;
            positions[vert_length] = new Vector3(Mathf.Cos(theta) * radius, center.y, Mathf.Sin(theta) * radius);
            uvs[vert_length] = new Vector2((positions[vert_length].x / radius) / segments, 1);
            normals[vert_length] = Vector3.Normalize(positions[vert_length] - center); //Hard Edges
            vert_length++;
        }

        //15 + 7 = 22

        //Bottom Side Verticies
        for (i = 0; i <= segments; i++)
        {
            theta = i * thetaStep;
            positions[vert_length] = new Vector3(Mathf.Cos(theta) * radius, -center.y, Mathf.Sin(theta) * radius);
            uvs[vert_length] = new Vector2((positions[vert_length].x / radius) / segments, 0);
            normals[vert_length] = Vector3.Normalize(positions[vert_length] - center); //Hard Edges
            vert_length++;
        }


        //22 + 7 = 29

        //Top Ring Indicies
        int start = 1; int center_index = 0;
        i = 0;

        for (i = 0; i <= segments; i++)
        {
            indicies.Add(start + i);
            indicies.Add(center_index);
            indicies.Add(start + i + 1);
        }

        //Bottom Ring Indicies'
        start = bottom_center + 1;
        center_index = bottom_center;

        for (i = 0; i <= segments; i++)
        {
            indicies.Add(center_index);
            indicies.Add(start + i);
            indicies.Add(start + i + 1);
        }

        //Side Indicies
        int columns = segments + 1;

        for (i = 0; i <= segments; i++)
        {
            start = sidestart + i - 1;

            //Triangle 1
            indicies.Add(start);
            indicies.Add(start + 1);
            indicies.Add(start + columns);

            //Triangle 2
            indicies.Add(start + 1);
            indicies.Add(start + columns + 1);
            indicies.Add(start + columns);
        }

        mesh.name = "Hexagon";
        mesh.vertices = positions;
        mesh.uv = uvs;
        mesh.normals = normals;
        mesh.triangles = indicies.ToArray();

        return mesh;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
