using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackSpawner : MonoBehaviour
{
    public GameObject trackPrefab;
    public GameObject obstaclePrefab;
    public GameObject gasPrefab;
    public int initialPieces = 5;
    public float pieceLength = 4f;
    public float gasLenght = 1f;
    public float speed = -1000f;
    public float obstacleChance = 0.8f;
    public float gasChance = 0.5f;
    private Queue<GameObject> gasQueue = new Queue<GameObject>();
    private Queue<GameObject> trackQueue = new Queue<GameObject>();
    private float spawnZ = 0f;
    public GameObject ruedaDelDer;
    public GameObject ruedaDelIzq;
    public GameObject ruedaTrasDer;
    public GameObject ruedaTrasIzq;
    private int x = 0;
    
    private Vector3 lastObstaclePosition;
    void Start()
    {
        
        for (int i = 0; i < initialPieces; i++)
        {
            SpawnPiece();
        }
        StartCoroutine(rotarRuedas());
    }

    void SpawnPiece()
    {
        GameObject piece = Instantiate(trackPrefab);
        piece.transform.position = new Vector3(0, 0, spawnZ);

        if (Random.value < obstacleChance)
        {
            SpawnObstacle(piece.transform);
        }

        if (Random.value < gasChance)
        {
            SpawnGas(piece.transform);
        }

        if (spawnZ < 20f)
        {
            spawnZ += pieceLength;  
        }
       
        trackQueue.Enqueue(piece);
    }

    void SpawnObstacle(Transform parent)
    {
        float[] lanes = { -0.3f, 0f , 0.3f }; 
        float x = lanes[Random.Range(0, lanes.Length)];
       GameObject obstacle = Instantiate(obstaclePrefab);
       obstacle.transform.SetParent(parent);
       obstacle.transform.localPosition = new Vector3(x,0,0);
       lastObstaclePosition = obstacle.transform.position;
       
    }
    
    void SpawnGas(Transform parent)
    {
        float[] lanes = { -0.3f, 0f , 0.3f }; 
        float x = lanes[Random.Range(0, lanes.Length)];
        if (lastObstaclePosition.x != x)
        {
            GameObject gas = Instantiate(gasPrefab);
            gas.transform.SetParent(parent);
            gas.transform.localPosition = new Vector3(x,0,0);  
        }
        
        
       
    }
    void RemovePiece()
    {
        GameObject oldPiece = trackQueue.Dequeue();
        Destroy(oldPiece);
    }

    IEnumerator rotarRuedas()
    {
        while (true)
        {
            x+=50;
            ruedaDelDer.transform.Rotate(new Vector3(x,0,0)); 
            ruedaDelIzq.transform.Rotate(new Vector3(x,0,0));
            ruedaTrasDer.transform.Rotate(new Vector3(x,0,0));
            ruedaTrasIzq.transform.Rotate(new Vector3(x,0,0));
            yield return new WaitForSeconds(0.001f);
        }
        
    }
    void Update()
    {
        
        foreach (GameObject piece in trackQueue)
        {
            piece.transform.Translate(Vector3.back  * speed * Time.deltaTime);
        }

        if (trackQueue.Peek().transform.position.z < -pieceLength)
        {
            RemovePiece();
            SpawnPiece();
        }
    }
}
