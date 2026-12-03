using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _finalScoreText;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private const string FinalScorePrefix = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        _commonPointsText.text = $"common: {commonPoints}";
        _uncommonPointsText.text = $"uncommon: {uncommonPoints}";
        _rarePointsText.text = $"rare: {rarePoints}";
        _finalScoreText.text = FinalScorePrefix + finalPoints;
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
