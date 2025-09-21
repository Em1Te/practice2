using UnityEngine;

public class CubeOrbit : MonoBehaviour
{
    public GameObject cubePrefab;
    public int cubeCount = 5;
    public float radius = 3f;
    public float speed = 50f;
    public bool clockwise = false;

    private GameObject[] cubes;
    private float[] angles;

    void Awake()
    {
        cubes = new GameObject[cubeCount];
        angles = new float[cubeCount];

        for (int i = 0; i < cubeCount; i++)
        {
            cubes[i] = Instantiate(cubePrefab, transform);
            
            angles[i] = i * 360f / cubeCount;
            
            SetPos(cubes[i], angles[i]);
        }
    }

    void Update()
    {
        float dir = clockwise ? -1f : 1f;
        float delta = speed * dir * Time.deltaTime;

        for (int i = 0; i < cubeCount; i++)
        {
            angles[i] += delta;
            SetPos(cubes[i], angles[i]);
        }
    }

    void SetPos(GameObject cube, float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        float x = Mathf.Cos(rad) * radius;
        float z = Mathf.Sin(rad) * radius;
        cube.transform.localPosition = new Vector3(x, 0f, z);
    }
}

