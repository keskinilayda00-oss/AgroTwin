using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject loginPanel;
    public GameObject statusPanel;
    public GameObject aiPanel;

    public GameObject yeniEkimMerkezi;
    public TextMeshProUGUI aiText;

    // 🔒 spam engel sistemi
    bool isBusy = false;

    public void OyunuBaslat()
    {
        loginPanel.SetActive(false);
        statusPanel.SetActive(true);
        aiPanel.SetActive(true);
    }

    // 🌱 GÜBRE
    public void GubreUygula()
    {
        if (isBusy) return;
        isBusy = true;

        Debug.Log("Gübre uygulandı");

        ApplyColor(Color.green);

        if (aiText != null)
            aiText.text = "💡 Toprak verimi artırıldı. Gübreleme başarılı.";

        Invoke("ResetBusy", 1f);
    }

    // ❄ DON
    public void DonUygula()
    {
        if (isBusy) return;
        isBusy = true;

        Debug.Log("Don riski aktif");

        ApplyColor(new Color(0.8f, 0.8f, 1f));

        if (aiText != null)
            aiText.text = "⚠ Zirai don riski tespit edildi!";

        Invoke("ResetBusy", 1f);
    }

    // ☀ KURAKLIK
    public void KuraklikUygula()
    {
        if (isBusy) return;
        isBusy = true;

        Debug.Log("Kuraklık aktif");

        ApplyColor(new Color(0.6f, 0.4f, 0.2f));

        if (aiText != null)
            aiText.text = "⚠ Su stresi yüksek! Kuraklık riski kritik.";

        Invoke("ResetBusy", 1f);
    }

    // 🎯 ORTAK RENK DEĞİŞİMİ
    void ApplyColor(Color color)
    {
        if (yeniEkimMerkezi == null) return;

        Renderer[] renderers = yeniEkimMerkezi.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            if (r != null)
                r.material.color = color;
        }
    }

    // 🔒 spam kilidi açma
    void ResetBusy()
    {
        isBusy = false;
    }
}