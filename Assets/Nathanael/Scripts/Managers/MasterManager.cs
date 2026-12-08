using UnityEngine;

public class MasterManager : MonoBehaviour
{
    [Header("Databases")]
    [SerializeField] internal ItemDatabaseSO itemDatabaseSO;
    [SerializeField] internal RecipeDatabaseSO recipeDatabaseSO;
    [SerializeField] internal OrderDatabaseSO orderDatabaseSO;
    [SerializeField] internal AudioDatabaseSO audioDatabaseSO;

    [Header("Managers")]
    [SerializeField] internal OrderManager orderManager;
    // [SerializeField] internal PauseManager pauseManager;
    [SerializeField] internal SuspicionManager suspicionManager;
    [SerializeField] internal EconomyManager economyManager;
    [SerializeField] internal GameStateManager gameStateManager;

    [Header("Other")]
    [SerializeField] internal TableValidityChecker tableValidityChecker;
    [SerializeField] internal RecipeChecker recipeChecker;
    
}
