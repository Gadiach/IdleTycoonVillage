using UnityEngine;

public class RewardCollect : MonoBehaviour
{
    [SerializeField] private BuildingProductionController productionController;
    [SerializeField] private AudioSource audioSource;

    public void OnClick()
    {
        audioSource.Play();

        productionController.CollectReward();
    }
}