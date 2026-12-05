
using UnityEngine;
using TMPro;

public class DinoUIManager : MonoBehaviour
{
    [Header("UI Text")]
    public TMP_Text dinoNameText;
    public TMP_Text dinoDescriptionText;

    private GameObject namePanel;
    private GameObject descriptionPanel;

    private void Awake()
    {
        if (dinoNameText != null && dinoNameText.transform.parent != null)
            namePanel = dinoNameText.transform.parent.gameObject;

        if (dinoDescriptionText != null && dinoDescriptionText.transform.parent != null)
            descriptionPanel = dinoDescriptionText.transform.parent.gameObject;

        HideDinoInfo();
    }

    public void ShowDinoInfo(string markerName)
    {
        if (namePanel != null)
            namePanel.SetActive(true);

        if (descriptionPanel != null)
            descriptionPanel.SetActive(true);

        switch (markerName)
        {
            case "Marker_Velociraptor":

                dinoNameText.text = "VELOCIRAPTOR";

                dinoDescriptionText.text =
                    "Velociraptor merupakan dinosaurus karnivora yang hidup di Asia pada periode Kapur Akhir, sekitar 75–71 juta tahun lalu. Dinosaurus ini berjalan dengan dua kaki, memiliki tubuh berbulu, ekor panjang, serta cakar besar berbentuk sabit pada setiap kaki belakang yang diperkirakan digunakan untuk menangkap dan menahan mangsa.";

                break;

            case "Marker_Stegosaurus":

                dinoNameText.text = "STEGOSAURUS";

                dinoDescriptionText.text =
                    "Stegosaurus merupakan dinosaurus herbivora berkaki empat yang hidup pada periode Jura Akhir. Ciri khasnya adalah dua baris lempengan tulang tegak di sepanjang punggung dan duri pada ekornya. Duri ekor tersebut diperkirakan berfungsi sebagai alat pertahanan dari predator.";

                break;

            case "Marker_Pachycephalasaurus":

                dinoNameText.text = "PACHYCEPHALOSAURUS";

                dinoDescriptionText.text =
                    "Pachycephalosaurus merupakan dinosaurus herbivora yang hidup pada periode Kapur Akhir di Amerika Utara. Dinosaurus ini berjalan dengan dua kaki dan memiliki tengkorak berkubah yang sangat tebal. Bentuk tengkoraknya diduga berkaitan dengan perilaku pertahanan atau persaingan antarindividu.";

                break;

            default:
                HideDinoInfo();
                break;
        }
    }

    public void HideDinoInfo()
    {
        if (namePanel != null)
            namePanel.SetActive(false);

        if (descriptionPanel != null)
            descriptionPanel.SetActive(false);
    }
}
