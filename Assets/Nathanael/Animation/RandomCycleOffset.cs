using System.Collections;
using UnityEngine;

public class RandomCycleOffset : MonoBehaviour
{
    [SerializeField] private float randomizeDelay = 30f;

    private bool randomize = true;

    void Update()
    {
        if (!randomize) return;
        randomize = false;
        Animator anim = GetComponent<Animator>();
        anim.SetFloat("CycleOffset", Random.Range(0f, 1f));
        StartCoroutine(RandomizeOffset());
    }

    IEnumerator RandomizeOffset()
    {
        yield return new WaitForSeconds(randomizeDelay);
        randomize = true;
    }
}