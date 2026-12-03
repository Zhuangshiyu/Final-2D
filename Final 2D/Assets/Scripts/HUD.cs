using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _timerText;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;

    private List<ChecklistItemUI> _checklistItems = new();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        for (int i = 0; i < items.Count; i++)
        {
            GameObject item = items[i];
            ChecklistItemUI row = Instantiate(_checklistItemPrefab, _checklistParent);
            row.SetItem(item);
            _checklistItems.Add(row);
        }
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        for (int i = 0; i < _checklistItems.Count; i++)
        {
            ChecklistItemUI row = _checklistItems[i];

            if (row._requiredItem == item)
            {
                row.FoundItem();
                return;
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.、
        _commonPointsText.text = $"common: {commonPoints}";
        _uncommonPointsText.text = $"uncommon: {uncommonPoints}";
        _rarePointsText.text = $"rare: {rarePoints}";
        
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        float seconds = Mathf.Max(0f, timeLeft);
        _timerText.text = seconds.ToString("00.00", System.Globalization.CultureInfo.InvariantCulture);
    }
}