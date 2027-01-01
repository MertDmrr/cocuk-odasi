using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Kaç parçanın yerleştiğini sayar, sesleri çalar, bitince "Aferin!" panelini açar.
[RequireComponent(typeof(AudioSource))]
public class OyunYoneticisi : MonoBehaviour
{
    [Header("Oyun Ayarları")]
    public int toplamParcaSayisi = 5; // Yerleştirilecek parça sayısı
    public float aferinBeklemeSuresi = 1.0f; // Son parçadan sonra beklenecek süre

    [Header("Bağlantılar")]
    public ElKontrol elKontrol;
    public GameObject aferinPaneli;
    public ParticleSystem dogruEfekti; // her doğru yerleşmede deliğin üstünde
    public ParticleSystem kutlamaEfekti; // hepsi bitince

    [Header("Ses Efektleri")]
    public AudioClip tutmaSesi; // Kısa 'pop' sesi
    public AudioClip dogruSesi; // 'Ding' veya alkış sesi
    public AudioClip yanlisSesi; // Yumuşak 'boing' sesi

    private int yerlesenSayisi = 0; // Yerleşen parça sayısı
    private AudioSource sesKaynagi;

    void Start()
    {
        sesKaynagi = GetComponent<AudioSource>();
        // Ana menüde ses kapatıldıysa oyunda da kapalı kalsın
        AudioListener.volume = PlayerPrefs.GetInt("SesDurumu", 1) == 1 ? 1f : 0f;
        if (aferinPaneli != null)
            aferinPaneli.SetActive(false);
    }

    // SESLER VE SAYMA
    // Bu kısımdaki kodlar el parça tutunca ya da bırakınca çalışır
    // Parça tutulunca
    public void TutmaSesi()
    {
        Cal(tutmaSesi);
    }

    // Parça yanlış yere bırakılınca
    public void YanlisSesi()
    {
        Cal(yanlisSesi);
    }

    // Her parça doğru yere oturduğunda ElKontrol bu fonksiyonu çağırır
    public void ParcaYerlesti(Vector3 nokta)
    {
        Cal(dogruSesi);
        if (dogruEfekti != null)
        {
            dogruEfekti.transform.position = nokta;
            dogruEfekti.Play();
        }

        yerlesenSayisi++;
        if (yerlesenSayisi >= toplamParcaSayisi)
        {
            StartCoroutine(OyunBitti());
        }
    }

    // Kutlamayı başlatır ve "Aferin!" panelini açar
    IEnumerator OyunBitti()
    {
        // Çocuğun son parçanın yerleşmesini görmesi için kısa bir bekleme
        yield return new WaitForSeconds(aferinBeklemeSuresi);
        if (elKontrol != null)
            elKontrol.kontrolAcik = false;
        if (kutlamaEfekti != null)
            kutlamaEfekti.Play();
        Cal(dogruSesi);
        if (aferinPaneli != null)
            aferinPaneli.SetActive(true);
    }

    // DÜĞMELER
    // Bu kısımdaki kodlar tekrar ve ev düğmeleri için
    // "Tekrar Oyna" düğmesi
    public void BolumuTekrarla()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // "Ev" butonu için
    public void AnaMenuyeDon()
    {
        SceneManager.LoadScene(0);
    }

    // Sesi bir kez çalar
    void Cal(AudioClip ses)
    {
        if (ses != null && sesKaynagi != null)
            sesKaynagi.PlayOneShot(ses);
    }
}
