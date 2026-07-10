using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshData : MonoBehaviour
{
    private MeshFilter _meshFilter;
    private SkinnedMeshRenderer _skinnedMeshRenderer;
    private Mesh _mesh;
    private Mesh _bakedMesh;
    private bool _isNoneDeformMesh;
    private bool _isDeformMesh;
    public bool ShowTriangles;
    public bool ShowNormals;
    public bool ShowTangents;
    public Color EdgeColor;
    public Color NormalColor;
    public Color TangentColor;
    public float NormalLength = 0.1f;
    public float TangentLength = 0.1f;
    private void OnValidate()
    {
        _isNoneDeformMesh = TryGetComponent<MeshFilter>(out _meshFilter) ? true : false;
        _isDeformMesh = TryGetComponent<SkinnedMeshRenderer>(out _skinnedMeshRenderer) ? true : false;
        if (_isDeformMesh && _isNoneDeformMesh) Debug.LogWarning("Both Mesh Filter component and Skinned mesh renderer component in one game object!");
        if (!_isDeformMesh && !_isNoneDeformMesh) Debug.LogWarning("There is no Mesh Filter component or Skinned mesh renderer component in this game object!");
    }
    private void DrawTrianglesNoneDeformMesh()
    {
        if (!_isNoneDeformMesh) return;
        if (_meshFilter != null && _meshFilter.sharedMesh != null)
        {
            _mesh = _meshFilter.sharedMesh;
        }
        if (_mesh == null || !ShowTriangles) return;
        Gizmos.color = EdgeColor;
        var vertices = _mesh.vertices;
        var triangles = _mesh.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v0 = transform.TransformPoint(vertices[triangles[i]]);
            Vector3 v1 = transform.TransformPoint(vertices[triangles[i + 1]]);
            Vector3 v2 = transform.TransformPoint(vertices[triangles[i + 2]]);
            Gizmos.DrawLine(v0, v1);
            Gizmos.DrawLine(v1, v2);
            Gizmos.DrawLine(v2, v0);
        }
        //Matrix4x4 localToWorld = transform.localToWorldMatrix;
        //for (int i = 0; i < triangles.Length; i += 3)
        //{
        //    Vector3 v0 = localToWorld.MultiplyPoint3x4(vertices[triangles[i]]);
        //    Vector3 v1 = localToWorld.MultiplyPoint3x4(vertices[triangles[i + 1]]);
        //    Vector3 v2 = localToWorld.MultiplyPoint3x4(vertices[triangles[i + 2]]);
        //    Gizmos.DrawLine(v0, v1);
        //    Gizmos.DrawLine(v1, v2);
        //    Gizmos.DrawLine(v2, v0);
        //}
    }
    private void DrawTrianglesDeformMesh()
    {
        if (!_isDeformMesh) return;
        if (_skinnedMeshRenderer == null || _skinnedMeshRenderer.sharedMesh == null || !ShowTriangles) return;
        Gizmos.color = EdgeColor;
        _bakedMesh = new Mesh();
        _skinnedMeshRenderer.BakeMesh(_bakedMesh);
        Vector3[] vertices = _bakedMesh.vertices;
        int[] triangles = _bakedMesh.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v0 = transform.TransformPoint(vertices[triangles[i]]);
            Vector3 v1 = transform.TransformPoint(vertices[triangles[i + 1]]);
            Vector3 v2 = transform.TransformPoint(vertices[triangles[i + 2]]);

            Gizmos.DrawLine(v0, v1);
            Gizmos.DrawLine(v1, v2);
            Gizmos.DrawLine(v2, v0);
        }
    }
    private void DrawNormalsNoneDeformMesh()
    {
        if (!_isNoneDeformMesh) return;
        if (_meshFilter != null && _meshFilter.sharedMesh != null)
        {
            _mesh = _meshFilter.sharedMesh;
        }
        if (_mesh == null || !ShowNormals) return;
        Gizmos.color = NormalColor;
        var vertices = _mesh.vertices;
        var normals = _mesh.normals;
        if (vertices.Length != normals.Length)return;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPos = transform.TransformPoint(vertices[i]);
            Vector3 worldNormal = transform.TransformDirection(normals[i]);
            Gizmos.DrawLine(worldPos, worldPos + worldNormal * NormalLength);
        }
    }
    private void DrawNormalsDeformMesh()
    {
        if (!_isDeformMesh) return;
        if (_skinnedMeshRenderer == null || _skinnedMeshRenderer.sharedMesh == null || !ShowNormals) return;
        Gizmos.color = NormalColor;
        _bakedMesh = new Mesh();
        _skinnedMeshRenderer.BakeMesh(_bakedMesh);
        Vector3[] vertices = _bakedMesh.vertices;
        var normals = _bakedMesh.normals;
        if (vertices.Length != normals.Length) return;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPos = transform.TransformPoint(vertices[i]);
            Vector3 worldNormal = transform.TransformDirection(normals[i]);
            Gizmos.DrawLine(worldPos, worldPos + worldNormal * NormalLength);
        }
    }
    private void DrawTangentsNoneDeformMesh()
    {
        if (!_isNoneDeformMesh) return;
        if (_meshFilter != null && _meshFilter.sharedMesh != null)
        {
            _mesh = _meshFilter.sharedMesh;
        }
        if (_mesh == null || !ShowTangents) return;
        Gizmos.color = TangentColor;
        var vertices = _mesh.vertices;
        var tangents = _mesh.tangents;
        if (tangents == null || tangents.Length == 0) return;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPos = transform.TransformPoint(vertices[i]);
            Vector3 worldTangent = transform.TransformDirection(new Vector3(tangents[i].x, tangents[i].y, tangents[i].z));
            Gizmos.DrawLine(worldPos, worldPos + worldTangent * TangentLength);
        }
    }
    private void DrawTagentsDeformMesh()
    {
        if (!_isDeformMesh) return;
        if (_skinnedMeshRenderer == null || _skinnedMeshRenderer.sharedMesh == null || !ShowTangents) return;
        Gizmos.color = TangentColor;
        _bakedMesh = new Mesh();
        _skinnedMeshRenderer.BakeMesh(_bakedMesh);
        Vector3[] vertices = _bakedMesh.vertices;
        var tangents = _bakedMesh.tangents;
        if (tangents == null || tangents.Length == 0) return;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPos = transform.TransformPoint(vertices[i]);
            Vector3 worldTangent = transform.TransformDirection(new Vector3(tangents[i].x, tangents[i].y, tangents[i].z));
            Gizmos.DrawLine(worldPos, worldPos + worldTangent * TangentLength);
        }
    }
    private void OnDrawGizmos()
    {
        DrawTrianglesNoneDeformMesh();
        DrawTrianglesDeformMesh();
        DrawNormalsNoneDeformMesh();
        DrawNormalsDeformMesh();
        DrawTangentsNoneDeformMesh();
        DrawTagentsDeformMesh();
    }

}
