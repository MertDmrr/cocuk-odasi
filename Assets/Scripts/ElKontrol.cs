using UnityEngine;
using UnityEngine.InputSystem;

// Çocuğun kollarını fareyle yönetir.
// Fare ekranın sağındaysa sağ el, solundaysa sol el uzanır.
// Parçanın üstüne basılı tut -> el parçayı tutar, sürükle, deliğin üstünde bırak.
public class ElKontrol : MonoBehaviour
{
    [Header("Kollar (Kol_Sag / Kol_Sol ve içlerindeki El_Sag / El_Sol)")]
    public Transform sagKol;
    public Transform solKol;
    public Renderer sagEl;
    public Renderer solEl;

    [Header("Masa")]
    public float masaYuksekligi = 0.42f; // masanın üst yüzeyi (metre)
    public float bosElYuksekligi = 0.06f; // boş el masanın bu kadar üstünde gezer
    public float tasimaYuksekligi = 0.13f; // parça taşırken el biraz yükselir
    public Vector2 xSiniri = new Vector2(-0.42f, 0.42f); // Elin masada gidebileceği yerin sınırları
    public Vector2 zSiniri = new Vector2(-0.80f, -0.32f);
    public float hiz = 12f; // Elin fareye yetişme hızı

    [Header("Kollar ekranın alt köşelerinden gelir")]
    public float kolYanMesafesi = 0.30f; // kameranın sağına/soluna
    public float kolAltMesafesi = 0.50f; // kameranın altına
    public float kolArkaMesafesi = 0.15f; // kameranın arkasına

    [Header("Bağlantı")]
    public OyunYoneticisi oyunYoneticisi;

    [HideInInspector] public bool kontrolAcik = true;

    // Tek bir kolun bilgileri
    class Kol
    {
        public Transform t;
        public Quaternion rot0; // kolun başlangıç dönüşü
        public Vector3 ofset0; // avuçtan kolun merkezine (başlangıç)
        public Vector3 yon0; // kolun başlangıç yönü
        public Vector3 arka; // kolun döndüğü nokta (kameranın altında-arkasında, görünmez)
        public Vector3 dinlenme; // elin masadaki dinlenme yeri
        public Vector3 hedef; // elin gitmek istediği yer
        public Vector3 uc; // elin şu anki yeri (avuç)
    }

    // OYUN SIRASINDA DEĞİŞENLER
    // Bu kısımdaki değişkenler uzanan kolu ve tutulan parçayı tutar
    private Kol sag, sol, aktif;
    private Parca tutulan;
    private Camera kamera;
    private Ray sonIsin; // farenin son baktığı yer (bırakma kontrolü için)

    // HAZIRLIK
    // Bu kısımdaki kodlar iki kolu başlangıç yerine koyar
    void Start()
    {
        kamera = Camera.main;
        sag = KolHazirla(sagKol, sagEl, 1f);
        sol = KolHazirla(solKol, solEl, -1f);
        aktif = sag;
    }

    Kol KolHazirla(Transform kol, Renderer el, float taraf)
    {
        Kol k = new Kol();
        k.t = kol;
        k.rot0 = kol.rotation;
        Vector3 avuc = el.bounds.center;
        k.ofset0 = kol.position - avuc;
        k.yon0 = (avuc - kol.position).normalized;

        // Boştaki el masanın ön kenarında, kendi tarafında dinlenir
        k.dinlenme = new Vector3(taraf * 0.24f, masaYuksekligi + bosElYuksekligi * 0.6f, zSiniri.x);

        Transform kam = kamera.transform;
        Vector3 ileri = Vector3.ProjectOnPlane(kam.forward, Vector3.up).normalized;
        k.arka = kam.position + kam.right * (taraf * kolYanMesafesi)
            + Vector3.down * kolAltMesafesi - ileri * kolArkaMesafesi;

        k.hedef = k.dinlenme;
        k.uc = k.dinlenme;
        KolGuncelle(k);
        return k;
    }

    // FARE
    // Bu kısımdaki kod fareyi okur, eli uzatır ve parçayı taşır
    void Update()
    {
        Mouse fare = Mouse.current;
        if (fare == null || kamera == null)
            return;

        if (kontrolAcik)
        {
            Ray isin = kamera.ScreenPointToRay(fare.position.ReadValue());
            sonIsin = isin;

            // Fareyi masanın üstündeki düz bir zemine yansıt
            float y = masaYuksekligi + (tutulan != null ? tasimaYuksekligi : bosElYuksekligi);
            Plane duzlem = new Plane(Vector3.up, new Vector3(0f, y, 0f));
            float mesafe;
            if (duzlem.Raycast(isin, out mesafe))
            {
                Vector3 nokta = isin.GetPoint(mesafe);
                nokta.x = Mathf.Clamp(nokta.x, xSiniri.x, xSiniri.y);
                nokta.z = Mathf.Clamp(nokta.z, zSiniri.x, zSiniri.y);

                // Hangi el uzansın? (parça tutarken el değişmez)
                if (tutulan == null)
                {
                    if (nokta.x > 0.03f)
                        aktif = sag;
                    else if (nokta.x < -0.03f)
                        aktif = sol;
                }
                aktif.hedef = nokta;
            }
            Kol diger = (aktif == sag) ? sol : sag;
            diger.hedef = diger.dinlenme;

            // Tıkla: parçayı tut
            if (fare.leftButton.wasPressedThisFrame && tutulan == null)
            {
                RaycastHit vurus;
                if (Physics.Raycast(isin, out vurus, 10f))
                {
                    Parca parca = vurus.collider.GetComponent<Parca>();
                    if (parca != null && !parca.yerlesti && !parca.hareketli)
                    {
                        tutulan = parca;
                        oyunYoneticisi.TutmaSesi();
                    }
                }
            }

            // Bırak
            if (tutulan != null && fare.leftButton.wasReleasedThisFrame)
            {
                Birak();
            }
        }
        else
        {
            sag.hedef = sag.dinlenme;
            sol.hedef = sol.dinlenme;
        }

        KolGuncelle(sag);
        KolGuncelle(sol);

        // Tutulan parça parmak uçlarının önünde elle birlikte gelir ve deliğe göre düzelir
        if (tutulan != null)
        {
            float k = 1f - Mathf.Exp(-20f * Time.deltaTime);
            Vector3 ileri = Vector3.ProjectOnPlane(aktif.uc - aktif.arka, Vector3.up).normalized;
            Vector3 hedefPoz = aktif.uc + ileri * 0.05f + Vector3.down * 0.04f;
            tutulan.transform.position = Vector3.Lerp(tutulan.transform.position, hedefPoz, k);
            tutulan.transform.rotation = Quaternion.Slerp(tutulan.transform.rotation, tutulan.hedef.rotation, k * 0.5f);
        }
    }

    // KOLUN HAREKETİ VE BIRAKMA
    // Bu kısımdaki kodlar kolu döndürür ve parçayı bırakır
    // Kolu, avuç hedefe gelecek şekilde döndürüp kaydırır
    void KolGuncelle(Kol k)
    {
        float a = 1f - Mathf.Exp(-hiz * Time.deltaTime);
        k.uc = Vector3.Lerp(k.uc, k.hedef, a);
        Vector3 yon = (k.uc - k.arka).normalized;
        Quaternion donus = Quaternion.FromToRotation(k.yon0, yon);
        k.t.rotation = donus * k.rot0;
        k.t.position = k.uc + donus * k.ofset0;
    }

    // Parça doğru deliğin üstündeyse yerleşir, değilse masaya döner
    void Birak()
    {
        Parca parca = tutulan;
        tutulan = null;

        // Parça ya da fare doğru deliğin üstündeyse yerleşir
        // (hızlı sürüklemede parça elin biraz gerisinde kalabilir)
        bool dogru = parca.HedefeYakinMi();
        if (!dogru)
        {
            Plane kutuUstu = new Plane(Vector3.up, parca.hedef.position);
            float mesafe;
            if (kutuUstu.Raycast(sonIsin, out mesafe))
                dogru = parca.NoktaHedefeYakinMi(sonIsin.GetPoint(mesafe));
        }

        if (dogru)
        {
            parca.Yerles(); // DOĞRU EŞLEŞME
            oyunYoneticisi.ParcaYerlesti(parca.hedef.position);
        }
        else
        {
            bool sadeceTiklandi = parca.BaslangicaYakinMi();
            parca.GeriDon(); // YANLIŞ EŞLEŞME
            if (!sadeceTiklandi)
                oyunYoneticisi.YanlisSesi();
        }
    }
}
