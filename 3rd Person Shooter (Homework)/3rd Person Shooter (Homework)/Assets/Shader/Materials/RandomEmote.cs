using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class RandomEmote : MonoBehaviour
{
    public RuntimeAnimatorController[] animator;

    // Start is called before the first frame update
    void Start()
    {
        foreach(Transform child in gameObject.transform)
        {
            child.GetComponent<Animator>().runtimeAnimatorController = animator[Random.Range(0, animator.Length)];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
