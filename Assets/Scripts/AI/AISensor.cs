using System.Collections.Generic;
using UnityEngine;

public class AISensor : MonoBehaviour
{
    public Transform sensorOrigin;
    [Min(0)]
    public float distance = 10;
    [Range(0f, 180f)]
    public float angle;
    
    [Min(0)]
    public float height = 1;
    public float scanFrequency = 30;
    public LayerMask detectionLayers;
    public LayerMask occlusionLayers;
    public Color meshColor = Color.red;
    public bool senseHead = false;

    private Mesh mesh;
    private Collider[] colliders = new Collider[50];
    private List<GameObject> detectedObjects = new List<GameObject>();
    private int count;
    private float scanInterval;
    private float scanTimer;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        scanInterval = 1.0f / scanFrequency;
    }

    private void Update()
    {
        scanTimer -= Time.deltaTime;
        if (scanTimer < 0)
        {
            scanTimer += scanInterval;
            Scan();
        }
    }

    public bool CanSeePlayer(ref Vector3 playerPos, ref Vector3 dirToPlayer)
    {
        foreach (GameObject go in detectedObjects)
        {
            if (go.TryGetComponent(out Player player))
            {
                if (senseHead)
                {
                    playerPos = player.head.position;
                    dirToPlayer = player.head.position - transform.position;
                }
                else
                {
                    playerPos = player.hips.position;
                    dirToPlayer = player.hips.position - transform.position;
                }
                return true;
            }
        }
        return false;
    }

    private Mesh CreateWedgeMesh()
    {
        Mesh mesh = new Mesh();

        int segments = 10;
        int numTris = (segments * 4) + 2 + 2;
        int numVerts = numTris * 3;

        Vector3[] verts = new Vector3[numVerts];
        int[] tris = new int[numVerts];

        Vector3 bottomCenter = Vector3.zero;
        Vector3 bottomLeft = Quaternion.Euler(0, -angle, 0) * Vector3.forward * distance;
        Vector3 bottomRight = Quaternion.Euler(0, angle, 0) * Vector3.forward * distance;

        Vector3 topCenter = bottomCenter + Vector3.up * height;
        Vector3 topRight = bottomRight + Vector3.up * height;
        Vector3 topLeft = bottomLeft + Vector3.up * height;

        int vert = 0;

        // left side
        verts[vert++] = bottomCenter;
        verts[vert++] = bottomLeft;
        verts[vert++] = topLeft;

        verts[vert++] = topLeft;
        verts[vert++] = topCenter;
        verts[vert++] = bottomCenter;

        // right side
        verts[vert++] = bottomCenter;
        verts[vert++] = topCenter;
        verts[vert++] = topRight;

        verts[vert++] = topRight;
        verts[vert++] = bottomRight;
        verts[vert++] = bottomCenter;

        float currAngle = -angle;
        float deltaAngle = (angle * 2) / segments;
        for (int i = 0; i < segments; ++i)
        {
            bottomLeft = Quaternion.Euler(0, currAngle, 0) * Vector3.forward * distance;
            bottomRight = Quaternion.Euler(0, currAngle + deltaAngle, 0) * Vector3.forward * distance;

            topRight = bottomRight + Vector3.up * height;
            topLeft = bottomLeft + Vector3.up * height;

            // far side
            verts[vert++] = bottomLeft;
            verts[vert++] = bottomRight;
            verts[vert++] = topRight;

            verts[vert++] = topRight;
            verts[vert++] = topLeft;
            verts[vert++] = bottomLeft;

            // top
            verts[vert++] = topCenter;
            verts[vert++] = topLeft;
            verts[vert++] = topRight;

            // bottom
            verts[vert++] = bottomCenter;
            verts[vert++] = bottomRight;
            verts[vert++] = bottomLeft;

            currAngle += deltaAngle;
        }



        for (int i = 0; i < numVerts; i++)
        {
            tris[i] = i;
        }

        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();

        return mesh;
    }

    private void Scan()
    {
        count = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, detectionLayers);

        detectedObjects.Clear();
        for (int i = 0; i < count; i++)
        {
            if (IsInSight(colliders[i]))
            {
                detectedObjects.Add(colliders[i].gameObject);
            }
        }
    }

    private bool IsInSight(Collider targetCollider)
    {
        Vector3 origin = sensorOrigin.position;
        Vector3 dest = targetCollider.bounds.center;
        Vector3 direction = dest - origin;

        direction.y = 0;
        float deltaAngle = Vector3.Angle(direction, transform.forward);
        if (deltaAngle > angle)
        {
            return false;
        }

        if (Physics.Linecast(origin, dest, out RaycastHit hit, occlusionLayers))
        {
            Debug.DrawLine(origin, dest, Color.red);
            return false;
        }
        
        Debug.DrawLine(origin, dest, Color.green);
        return true;
    }

    private void OnValidate()
    {
        mesh = CreateWedgeMesh();
    }

    private void OnDrawGizmos()
    {
        if (mesh)
        {
            Gizmos.color = meshColor;
            Gizmos.DrawMesh(mesh, transform.position, transform.rotation);
        }

        Gizmos.DrawWireSphere(transform.position, distance);
        for (int i = 0; i < count; i++)
        {
            Gizmos.DrawSphere(colliders[i].transform.position, 0.2f);
        }

        Gizmos.color = Color.green;
        foreach (GameObject obj in detectedObjects)
        {
            Gizmos.DrawSphere(obj.transform.position, 0.2f);
        }
    }
}