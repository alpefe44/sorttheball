using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<Transform> TubeSpawnTransforms;
    public GameObject TubePrefab;
    public List<BallType> AllBalls = new List<BallType>();
    public List<GameObject> Tubes = new List<GameObject>();

    [HideInInspector] public Tube InitialTube = null;
    [HideInInspector] public Tube FinalTube = null;

    public float BallMoveSpeed = 5;
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnClickTube(Tube t)
    {
        if (t.isMatched)
        {
            return;
        }
        // 1. DURUM: Henüz seçim yoksa seç
        if (InitialTube == null)
        {
            InitialTube = t;
            t.HighlightTube();
            return;
        }

        // 2. DURUM: Aynı tüpe tekrar tıkladıysan iptal et
        if (InitialTube == t)
        {
            t.UnhighlightTube();
            InitialTube = null;
            return; // Buraya return koymayı unutma demiştik
        }

        // 3. DURUM: Farklı bir tüpe tıkladıysan (HEDEF)
        if (InitialTube != t)
        {
            FinalTube = t;

            // --- İSTEDİĞİN KISIM BURASI ---
            InitialTube.UnhighlightTube(); // Önceki tüpün ışığını kapat
                                           // -----------------------------

            MoveTheBallsIfPossible(); // Topları taşı (veya taşıyamazsa hata ver)
        }
    }
    void MoveTheBallsIfPossible()
    {
        if (FinalTube.Balls.Count >= 5 || InitialTube.GetTopSimilarBalls().Count == 0 ||
        (FinalTube.Balls.Count > 0 && FinalTube.GetTopSimilarBalls()[0].currentBallType != InitialTube.GetTopSimilarBalls()[0].currentBallType))
        {
            Debug.Log("Movement not possible");
            InitialTube = null;
            FinalTube = null; // Burayı da sıfırlamak iyi olur
            return;
        }

        int ballsToMoveCount = Mathf.Min(5 - FinalTube.Balls.Count, InitialTube.GetTopSimilarBalls().Count);

        // Top listesini alıyoruz
        var balls = InitialTube.GetTopSimilarBalls().Take(ballsToMoveCount).ToList();

        // DÜZELTME BURADA:
        // Fonksiyona o anki 'InitialTube' ve 'FinalTube'u kopyalayıp gönderiyoruz.
        StartCoroutine(MoveBallsCoroutine(InitialTube, FinalTube, balls));
    }
    // Parametreleri ekledik: (Tube sourceTube, Tube targetTube)
    IEnumerator MoveBallsCoroutine(Tube sourceTube, Tube targetTube, List<Ball> ballsToMove)
    {
        foreach (Ball ball in ballsToMove)
        {
            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            // ARTIK InitialTube DEĞİL, sourceTube KULLANIYORUZ
            yield return MoveToPosition(ball.transform, sourceTube.transform.position + new Vector3(0, 2f, 0));

            // ARTIK FinalTube DEĞİL, targetTube KULLANIYORUZ
            yield return MoveToPosition(ball.transform, targetTube.transform.position + new Vector3(0, 2, 0));

            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
            }

            // Listeden silme/ekleme işlemlerini de bu değişkenlerle yapıyoruz
            sourceTube.Balls.Remove(ball);
            targetTube.Balls.Add(ball);
        }

        // İŞLEM TAMAMEN BİTTİĞİNDE hafızayı burada sıfırlıyoruz
        InitialTube = null;
        if (FinalTube.GetTopSimilarBalls().Count == 5)
        {
            FinalTube.isMatched = true;
        }
    }
    IEnumerator MoveToPosition(Transform ballTransform, Vector3 targetPosition)
    {
        while (Vector3.Distance(ballTransform.position, targetPosition) > 0.01f)
        {
            ballTransform.position = Vector3.MoveTowards(ballTransform.position, targetPosition, BallMoveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    void Start()
    {
        for (int i = 0; i < TubeSpawnTransforms.Count; i++)
        {
            if (i < TubeSpawnTransforms.Count - 1)
            {
                if (i == 0)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        AllBalls.Add(BallType.Blue);
                    }
                }
                if (i == 1)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        AllBalls.Add(BallType.Green);
                    }
                }
            }

            GameObject tube = Instantiate(TubePrefab);
            tube.transform.position = TubeSpawnTransforms[i].position;
            Tubes.Add(tube);
        }

        AllBalls = AllBalls.OrderBy(item => Random.value).ToList();

        for (int i = 0; i < Tubes.Count - 1; i++)
        {
            List<BallType> balls = new List<BallType>();
            for (int j = 0; j < 5; j++)
            {
                balls.Add(AllBalls[0]);
                AllBalls.RemoveAt(0);
            }
            Tubes[i].GetComponent<Tube>().InitTube(balls);
        }

    }


}
