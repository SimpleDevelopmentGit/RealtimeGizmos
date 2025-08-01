using UnityEngine;
using System.Collections.Generic;

namespace RGizmosHelper
{
    public class RealtimeGizmosHelper
    {
        public static Material CreateLineMaterial(int order)
        {
            Material _lineMaterial;

            //Create a runtime shader that supports vertex colors
            Shader shader = Shader.Find("Hidden/Internal-Colored");
            if (!shader)
            {
                Debug.LogError("Missing built-in shader: Hidden/Internal-Colored");
                return null;
            }

            _lineMaterial = new Material(shader);
            _lineMaterial.hideFlags = HideFlags.HideAndDontSave;

            //Enable alpha blending and ZTest if needed
            _lineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            _lineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            _lineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
            _lineMaterial.SetInt("_ZWrite", 0);
            _lineMaterial.renderQueue = 2000 + order;

            return _lineMaterial;
        }

        public static bool IsHovering(Vector3 position, float radius, Camera camera)
        {
            if (camera == null) return false;

            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            Vector3 toCenter = position - ray.origin;
            float projection = Vector3.Dot(toCenter, ray.direction);

            if (projection < 0) return false; // Behind camera

            Vector3 closestPoint = ray.origin + ray.direction * projection;
            float distance = Vector3.Distance(closestPoint, position);

            return distance <= radius;
        }

        public static Vector3 ClosestPointOnAxisToMouse(Ray mouseRay, Vector3 axisOrigin, Vector3 axisDir)
        {
            Vector3 p1 = mouseRay.origin;
            Vector3 d1 = mouseRay.direction.normalized;

            Vector3 p2 = axisOrigin;
            Vector3 d2 = axisDir.normalized;

            Vector3 r = p2 - p1;
            Vector3 cross = Vector3.Cross(d1, d2);
            float denom = cross.sqrMagnitude;

            if (denom < 1e-6f)
                return axisOrigin; // Nearly parallel, fallback

            float t = Vector3.Dot(Vector3.Cross(r, d1), cross) / denom;
            return p2 + d2 * t;
        }

        public static Mesh GenerateConeMesh(int segments = 24)
        {
            Mesh mesh = new Mesh();
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();

            // Tip of the cone
            vertices.Add(Vector3.up); // index 0

            // Base circle
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                float x = Mathf.Cos(angle);
                float z = Mathf.Sin(angle);
                vertices.Add(new Vector3(x, 0, z));
            }

            // Side triangles
            for (int i = 1; i <= segments; i++)
            {
                triangles.Add(0);
                triangles.Add(i);
                triangles.Add(i + 1);
            }

            // Base center
            int baseCenterIndex = vertices.Count;
            vertices.Add(Vector3.zero);

            // Base triangles
            for (int i = 1; i <= segments; i++)
            {
                triangles.Add(baseCenterIndex);
                triangles.Add(i + 1);
                triangles.Add(i);
            }

            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        public static void ClosestPointsBetweenLines(Vector3 p1, Vector3 d1, Vector3 p2, Vector3 d2, out Vector3 point1, out Vector3 point2)
        {
            float a = Vector3.Dot(d1, d1);
            float b = Vector3.Dot(d1, d2);
            float e = Vector3.Dot(d2, d2);

            float d = a * e - b * b;

            Vector3 r = p1 - p2;
            float c = Vector3.Dot(d1, r);
            float f = Vector3.Dot(d2, r);

            float s = (b * f - c * e) / d;
            float t = (a * f - c * b) / d;

            point1 = p1 + d1 * s;
            point2 = p2 + d2 * t;
        }

        public static bool IsHoveringBox(Vector3 start, Vector3 direction, float shaftLength, float shaftWidth, Camera camera)
        {
            if (camera == null || direction == Vector3.zero) return false;

            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            Vector3 end = start + direction.normalized * shaftLength;

            // Compute closest points between ray and arrow line segment
            Vector3 closestOnRay, closestOnArrow;
            ClosestPointsBetweenLines(ray.origin, ray.direction, start, direction.normalized, out closestOnRay, out closestOnArrow);

            // Check if closest point on arrow is within the shaft segment
            float t = Vector3.Dot(closestOnArrow - start, direction.normalized);
            if (t < 0 || t > shaftLength) return false;

            // Check distance between ray and arrow shaft
            float distance = Vector3.Distance(closestOnRay, closestOnArrow);
            return distance <= shaftWidth; // hover tolerance
        }
    }
}
