using System;
using UnityEngine;
using Unity.Netcode;

public class InteractionDetector : MonoBehaviour
{
    [SerializeField] private TutorialChain tutorialChain;
    //The rest of this script is used to turn "tutorialChain.interacted" bool from false to true

    enum TutorialDetectionType
    {
        BowlWithFlourAndWater = 1,
        StartMixer = 2,
        MixerComplete = 3,
        KneadDough = 4,
        CookBread = 5,
        GiveBreadToCustomer = 6,
        GatherContraband = 7,
        MakeContraband = 8,
        PutContrabandInKneadedDough = 9,
        CookContrabandBread = 10,
        GiveContrabandBreadToCustomer = 11,
    }

    [Header("Detection")]
    [SerializeField] private TutorialDetectionType detectionType;

    private MainTableScript mainTableScript;

    void OnEnable()
    {
        mainTableScript = GetComponent<MainTableScript>();
    }

    void Update()
    {
        if (!tutorialChain.gameObject.activeInHierarchy) return;

        switch (detectionType)
        {
            case TutorialDetectionType.BowlWithFlourAndWater:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript.containerID != ContainerID.MixerBowl)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList.Count != 2)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList[0] is not IngridientID.Water and not IngridientID.Flour)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList[1] is not IngridientID.Water and not IngridientID.Flour)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.StartMixer:
                if (!mainTableScript.workbenchScript.toggleActivationTableScript.tableIsActive)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.MixerComplete:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript.containerID != ContainerID.MixerBowl)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList.Count != 1)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList[0] != IngridientID.UnbeatDough)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.KneadDough:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript.ingridientID != IngridientID.Dough)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.CookBread:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript.ingridientID != IngridientID.Bread)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.GiveBreadToCustomer:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript.containerID != ContainerID.DeliveryPlate)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList.Count != 1)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList[0] != IngridientID.Bread)
                    return;
                mainTableScript.tableItemScript.containerScript.ClearItems();
                mainTableScript.tableItemGameobject.GetComponent<NetworkObject>().Despawn();
                mainTableScript.ClearTableClientRpc();
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.GatherContraband:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript.ingridientID != IngridientID.ContrabandPart1n2)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.MakeContraband:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript.ingridientID != IngridientID.Contraband)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.PutContrabandInKneadedDough:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript.ingridientID != IngridientID.C_Dough)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.CookContrabandBread:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript == null)
                    return;
                if (mainTableScript.tableItemScript.ingridientScript.ingridientID != IngridientID.C_Bread)
                    return;
                tutorialChain.interacted = true;
            break;
            case TutorialDetectionType.GiveContrabandBreadToCustomer:
                if (mainTableScript.tableItemScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript == null)
                    return;
                if (mainTableScript.tableItemScript.containerScript.containerID != ContainerID.DeliveryPlate)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList.Count != 1)
                    return;
                if (mainTableScript.tableItemScript.containerScript.ingridientIDList[0] != IngridientID.C_Bread)
                    return;
                mainTableScript.tableItemScript.containerScript.ClearItems();
                mainTableScript.tableItemGameobject.GetComponent<NetworkObject>().Despawn();
                mainTableScript.ClearTableClientRpc();
                tutorialChain.interacted = true;
            break;
        }
    }
}
