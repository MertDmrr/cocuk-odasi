using System.Collections;
using UnityEngine;

// Masadaki her hayvan parçasına eklenir (Parca_Ahtapot, Parca_Balik ...)
public class Parca : MonoBehaviour
{
    [Header("Hedef")]
    public Transform hedef; // Kutudaki deliğin noktası (Hedef_Ahtapot ...)
    public float yerlesmeMesafesi = 0.06f; // Deliğe bu kadar yakın bırakılırsa yerleşir (metre)

    [HideInInspector] public bool yerlesti = false;
    [HideInInspector] public bool hareketli = false; // Animasyon sırasında tutulamasın

    private Vector3 baslangicPozisyonu; // Parçanın masadaki ilk yeri
    private Quaternion baslangicRotasyonu;

    // İlk yerini ve duruşunu saklar
    void Awake()
    {
        baslangicPozisyonu = transform.position;
        baslangicRotasyonu = transform.rotation;
    }

    // Parça doğru deliğin üstünde mi? (sadece yataydaki mesafeye bakar)
    public bool HedefeYakinMi()
    {
        return NoktaHedefeYakinMi(transform.position);
    }

    // Verilen nokta (ör. farenin bırakıldığı yer) doğru deliğin üstünde mi?
    public bool NoktaHedefeYakinMi(Vector3 nokta)
    {
        Vector3 b = hedef.position;
        nokta.y = 0f;
        b.y = 0f;
        return Vector3.Distance(nokta, b) <= yerlesmeMesafesi;
    }

    // Parça masadaki yerinden hiç kıpırdamadı mı? (sadece tıklanıp bırakıldıysa)
    public bool BaslangicaYakinMi()
    {
        Vector3 a = transform.position;
        Vector3 b = baslangicPozisyonu;
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b) < 0.03f;
    }

    // DOĞRU: deliğin üstüne kay, düzgün dön, kutunun içine in
    public void Yerles()
    {
        yerlesti = true;
        StopAllCoroutines();
        StartCoroutine(YerlesmeAnimasyonu());
    }

    // YANLIŞ: hafif titre ve masadaki yerine geri dön
    public void GeriDon()
    {
        StopAllCoroutines();
        StartCoroutine(GeriDonusAnimasyonu());
    }

    // HAREKETLER
    // Bu kısımdaki kodlar parçanın yerine oturması ve geri dönmesi için
    // Deliğin üstüne gider, sonra kutunun içine iner
    IEnumerator YerlesmeAnimasyonu()
    {
        hareketli = true;
        Vector3 ustu = hedef.position + Vector3.up * 0.02f;
        yield return StartCoroutine(Git(ustu, hedef.rotation, 0.15f));
        Vector3 ici = hedef.position + Vector3.down * 0.045f; // kutunun tabanına
        yield return StartCoroutine(Git(ici, hedef.rotation, 0.25f));
        hareketli = false;
    }

    // Sağa sola titrer, sonra masadaki yerine döner
    IEnumerator GeriDonusAnimasyonu()
    {
        hareketli = true;
        Vector3 hataNoktasi = transform.position;
        for (int i = 0; i < 3; i++)
        {
            transform.position = hataNoktasi + transform.right * 0.012f;
            yield return new WaitForSeconds(0.04f);
            transform.position = hataNoktasi - transform.right * 0.012f;
            yield return new WaitForSeconds(0.04f);
        }
        yield return StartCoroutine(Git(baslangicPozisyonu, baslangicRotasyonu, 0.3f));
        hareketli = false;
    }

    // Parçayı verilen yere ve duruşa yumuşakça taşır
    IEnumerator Git(Vector3 pozisyon, Quaternion rotasyon, float sure)
    {
        Vector3 p0 = transform.position;
        Quaternion r0 = transform.rotation;
        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / sure);
            transform.position = Vector3.Lerp(p0, pozisyon, k);
            transform.rotation = Quaternion.Slerp(r0, rotasyon, k);
            yield return null;
        }
        transform.position = pozisyon;
        transform.rotation = rotasyon;
    }
}
