using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;

public class UISkillPanel : MonoBehaviour
{
    [SerializeField]
    private Text level;
    [SerializeField]
    private Button levelUp;
    [SerializeField]
    private PlayerTree.Choice type;
    [SerializeField]
    private Text statsText;
    [SerializeField]
    private LocalizedString statsString;

    private PlayerStats stats;

    private void Awake()
    {
        levelUp.onClick.AddListener(LevelUp);
    }

    private void OnEnable()
    {
        stats = FindObjectOfType<PlayerStats>();
        level.text = FindObjectOfType<PlayerTree>().Levels[type].ToString();
    }

    private void LevelUp()
    {
        PlayerTree tree = FindObjectOfType<PlayerTree>();
        tree.TryToLevelUp(type);
        level.text = tree.Levels[type].ToString();
        UIExperience.Instance.UpdatePoints();

        statsText.text = string.Format(statsString.GetLocalizedString(),
            stats.SprintSpeed,
            stats.MaxStamina,
            stats.StaminaRegen,
            stats.JumpCost,
            stats.AdditionalVegetableChance,
            stats.MinigameBonus,
            stats.SenseRange);
    }
}
