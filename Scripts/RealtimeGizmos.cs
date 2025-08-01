using UnityEngine;
using RGizmosHelper;
using System.Collections.Generic;

namespace RGizmos
{
    public class RealtimeGizmos : MonoBehaviour
    {
        //Line
        static Material _cachedLineMat;

        //Sphere
        static Mesh sphereMesh;
        static Material sphereMaterial;

        //Arrow
        static Mesh cylinderMesh;
        static Mesh coneMesh;
        static Material cylinderMaterial;
        static Material coneMaterial;

        public static void DrawLine(Vector3 start, Vector3 end, Color color)
        {
            if (_cachedLineMat == null)
                _cachedLineMat = RealtimeGizmosHelper.CreateLineMaterial(0);

            if (_cachedLineMat == null) return;

            //Initialization
            //*Material lineMat = RealtimeGizmosHelper.CreateLineMaterial();
            _cachedLineMat.SetPass(0);
            GL.PushMatrix();

            //Dont need matrix for now
            //*GL.MultMatrix(transform.localToWorldMatrix);

            //Draw Line
            GL.Begin(GL.LINES);
            GL.Color(color);
            GL.Vertex3(start.x, start.y, start.z);
            GL.Vertex3(end.x, end.y, end.z);
            GL.End();

            GL.PopMatrix();
        }

        public static void DrawWireCircle(Vector3 center, float radius, int segments, Vector3 normal, Color color)
        {
            Vector3[] points = new Vector3[segments];

            //Create a rotation matrix that aligns the circle with the given normal
            Vector3 forward = Vector3.Slerp(normal == Vector3.up ? Vector3.forward : Vector3.up, normal, 0.01f).normalized;
            Vector3 right = Vector3.Cross(normal, forward).normalized;
            Vector3 up = Vector3.Cross(right, normal).normalized;

            //Step 1: Calculate all points
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                Vector3 point = center + (right * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * radius;
                points[i] = point;
            }

            //Step 2: Draw lines between consecutive points
            for (int i = 0; i < segments; i++)
            {
                Vector3 current = points[i];
                Vector3 next = points[(i + 1) % segments]; //Wrap around to start
                DrawLine(current, next, color);
            }
        }

        public static void DrawPoint(Vector3 position, float radius, Color color)
        {
            // Initialize mesh only once
            if (sphereMesh == null)
            {
                GameObject tempSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphereMesh = tempSphere.GetComponent<MeshFilter>().sharedMesh;
                GameObject.Destroy(tempSphere);
            }

            // Initialize material only once
            if (sphereMaterial == null)
                sphereMaterial = RealtimeGizmosHelper.CreateLineMaterial(5000);

            if (sphereMaterial == null) return;

            // Set color
            sphereMaterial.color = color;

            // Draw sphere
            sphereMaterial.SetPass(0);
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one * radius * 2f);
            Graphics.DrawMeshNow(sphereMesh, matrix);
        }

        public static void DrawCylinder(Vector3 start, Vector3 direction, float length, Color color, float shaftRadius = 0.05f)
        {
            if (direction == Vector3.zero) return;
            Vector3 dir = direction.normalized;
            Quaternion rotation = Quaternion.LookRotation(dir);

            // Initialize meshes
            if (cylinderMesh == null)
            {
                GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cylinderMesh = temp.GetComponent<MeshFilter>().sharedMesh;
                GameObject.Destroy(temp);
            }

            // Initialize Materials
            if (cylinderMaterial == null)
                cylinderMaterial = RealtimeGizmosHelper.CreateLineMaterial(2);

            if (cylinderMaterial == null) return;

            cylinderMaterial.color = color;
            cylinderMaterial.SetPass(0);

            // Shaft
            float shaftLength = length;
            Vector3 shaftPos = start + dir * (shaftLength / 2f);
            Matrix4x4 shaftMatrix = Matrix4x4.TRS(shaftPos, rotation * Quaternion.Euler(90, 0, 0), new Vector3(shaftRadius * 2f, shaftLength / 2f, shaftRadius * 2f));
            Graphics.DrawMeshNow(cylinderMesh, shaftMatrix);
        }

        public static void DrawCone(Vector3 start, Vector3 direction, Color color, float headLength = 0.5f, float headRadius = 0.03f)
        {
            if (direction == Vector3.zero) return;
            Vector3 dir = direction.normalized;
            Quaternion rotation = Quaternion.LookRotation(dir);

            // Initialize meshes
            if (coneMesh == null)
                coneMesh = RealtimeGizmosHelper.GenerateConeMesh();

            // Initialize Materials
            if (cylinderMaterial == null)
                cylinderMaterial = RealtimeGizmosHelper.CreateLineMaterial(2);

            if (cylinderMaterial == null) return;

            cylinderMaterial.color = color;
            cylinderMaterial.SetPass(0);

            // Cone head
            Vector3 headPos = start;
            Matrix4x4 headMatrix = Matrix4x4.TRS(headPos, rotation * Quaternion.Euler(90, 0, 0), new Vector3(headRadius * 2f, headLength / 2f, headRadius * 2f));
            Graphics.DrawMeshNow(coneMesh, headMatrix);
        }
    }
}
