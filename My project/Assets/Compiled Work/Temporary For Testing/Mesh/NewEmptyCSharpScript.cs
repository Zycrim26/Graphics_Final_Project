//using System.Collections.Generic;
//using UnityEngine;

//public class NewEmptyCSharpScript
//{

//}

//using NUnit.Framework;
//using System;
//using System.Collections.Generic;
//using UnityEngine;
//using static UnityEngine.Rendering.HableCurve;


////Followed This Tutorial For Hex Setup, Though an altered version of the create cylinder class code does suffice
////https://www.youtube.com/watch?v=EPaSmQ2vtek

//public struct Face
//{
//    public List<Vector3> verticies;
//    public List<int> indicies;
//    public List<Vector2> uvs;

//    //public List<Vector3> normals;

//    public Face(List<Vector3> verticies, List<int> indicies, List<Vector2> uvs)
//    {
//        this.verticies = verticies;
//        this.indicies = indicies;
//        this.uvs = uvs;
//    }

//}

//public class Broken : MonoBehaviour
//{
//    private Mesh _mesh;
//    private MeshFilter _meshFilter;
//    private MeshRenderer _meshRenderer;

//    private List<Face> _faces;
//    // Start is called once before the first execution of Update after the MonoBehaviour is created

//    public Material material;

//    public static Mesh GenHexMesh(float radius, float height)
//    {
//        Mesh mesh = new Mesh();

//        return mesh;
//    }

//    // Update is called once per frame
//    public void DrawMesh()
//    {
//        DrawFaces();
//        CombineFaces();
//    }

//    private void DrawFaces()
//    {
//        _faces = new List<Face>();


//    }

//    private Face CreateFace(float innerRad, float outerRad, float heightA, float heightB, int point, bool reverse = false)
//    {
//        Vector3 pointA = GetPoint(innerRad, heightB, point);
//        Vector3 pointB = GetPoint(innerRad, heightB, (point < 5) ? point + 1 : 0);
//        Vector3 pointC = GetPoint(outerRad, heightA, (point < 5) ? point + 1 : 0);
//        Vector3 pointD = GetPoint(outerRad, heightA, point);

//        List<Vector3> verticies = new List<Vector3>() { pointA, pointB, pointC, pointD };
//        List<int> indicies = new List<int>() { 0, 1, 2, 2, 3, 0 };
//        List<Vector2> uvs = new List<Vector2>() { new Vector2(0, 0) };

//        return new Face();
//    }

//    public Vector3 GetPoint(float size, float height, int index)
//    {
//        float angle_deg = 60 * index;
//        float angle_rad = Mathf.PI / 180f * angle_deg;

//        return new Vector3(size * Mathf.Cos(angle_rad), height, size * Mathf.Sin(angle_rad));
//    }
//    private void CombineFaces()
//    {
//        List<Vector3> verticies = new List<Vector3>();
//        List<int> indicies = new List<int>();
//        List<Vector2> uvs = new List<Vector2>();

//        int i;
//        for (i = 0; i < _faces.Count; i++)
//        {
//            verticies.AddRange(_faces[i].verticies);
//            uvs.AddRange(_faces[i].uvs);

//            int offset = 4 * i;

//            foreach (int triangle in _faces[i].indicies)
//            {
//                indicies.Add(triangle + offset);
//            }
//        }

//        _mesh.vertices = verticies.ToArray();
//        _mesh.triangles = indicies.ToArray();
//        _mesh.uv = uvs.ToArray();
//        _mesh.RecalculateNormals();
//    }

//    public void OnValidate()
//    {
//        DrawMesh();
//    }
//}
