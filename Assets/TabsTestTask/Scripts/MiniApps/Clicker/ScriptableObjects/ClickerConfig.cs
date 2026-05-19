using UnityEngine;

[CreateAssetMenu(fileName = "ClickerConfig", menuName = "Configs/ClickerConfig")]
public class ClickerConfig : ScriptableObject
{
    [Header("Clicker Balance")]
    [SerializeField] private int maxEnergy = 1000;
    [SerializeField] private int costPerAction = 1; // Цена и тапа, и автоклика
    [SerializeField] private int rewardPerAction = 1;

    [Header("Timers")]
    [SerializeField] private float autoClickInterval = 3f;
    [SerializeField] private float energyRecoveryInterval = 10f;
    [SerializeField] private int energyRecoveryAmount = 10;
    [SerializeField] private bool passiveIncomeOnlyIfTabActive = false;
    [Header("VFX Prefabs")]
    [SerializeField] private FloatingText floatingTextPrefab; // Префаб текста "+1"
    [SerializeField] private ParticleSystem clickParticles;
    [SerializeField] private AudioClip clickSound;
    public int MaxEnergy => maxEnergy;
    public int CostPerAction => costPerAction;
    public int RewardPerAction => rewardPerAction;
    public float AutoClickInterval => autoClickInterval;
    public float EnergyRecoveryInterval => energyRecoveryInterval;
    public int EnergyRecoveryAmount => energyRecoveryAmount;
    public FloatingText FloatingTextPrefab => floatingTextPrefab;
    public bool PassiveIncomeOnlyIfTabActive => passiveIncomeOnlyIfTabActive;
    public ParticleSystem ClickParticles=>clickParticles;
    public AudioClip ClickSound => clickSound;

}