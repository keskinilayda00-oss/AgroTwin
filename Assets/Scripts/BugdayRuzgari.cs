using UnityEngine;

public class BugdayRuzgari : MonoBehaviour
{
    public float ruzgarHizi = 1f;
    public float sallanmaMiktari = 1.5f;

    private Quaternion baslangicRotasyonu;

    void Start()
    {
        baslangicRotasyonu = transform.rotation;
    }

    void Update()
    {
        float aci = Mathf.Sin(Time.time * ruzgarHizi) * sallanmaMiktari;

        transform.rotation = baslangicRotasyonu * Quaternion.Euler(0, 0, aci);
    }
}