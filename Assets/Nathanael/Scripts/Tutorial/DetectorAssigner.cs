using UnityEngine;

[System.Serializable]
public class ScriptAssignment
{
    public string Name;
    public GameObject[] targets;
    public MonoBehaviour copyScript;
}

public class DetectorAssigner : MonoBehaviour
{
    [SerializeField] private ScriptAssignment[] scriptAssignments; 

    void Awake()
    {
        foreach(ScriptAssignment scriptAssignment in scriptAssignments)
        {
            if (scriptAssignment.copyScript == null || scriptAssignment.targets == null)
            {
                Debug.LogWarning("Missing References");
                return;
            }
            scriptAssignment.copyScript.enabled = false;

            foreach(GameObject targetObject in scriptAssignment.targets)
            {
                Component newCopy = targetObject.AddComponent(scriptAssignment.copyScript.GetType());
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(scriptAssignment.copyScript), newCopy);

                ((MonoBehaviour)newCopy).enabled = true;
            }
        }
    }
}
