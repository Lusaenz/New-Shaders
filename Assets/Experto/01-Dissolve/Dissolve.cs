using UnityEngine;
using System.Collections;

public class Dissolve : MonoBehaviour
{
    [Header("Dissolve")]
    [SerializeField] private float dissolveSeed = 1; 
    [SerializeField] private float dissolveWait = 1;
    [Space]
    [SerializeField] private bool useIndex;
    [SerializeField] private MeshRenderer dissolveMesh;
    [SerializeField] private int dissolveMeshIndex;

    [Header("References")]
    [SerializeField] private Material dissolveMaterial;
    private bool isDissolving;
    private float dissolveValue;
    private float valueStart = 1;
    private float valueEnd = 0;
    private int has_Dissolve = Shader.PropertyToID("_DISSOLVE");
    private void Start()
    {
        if (useIndex) dissolveMaterial = dissolveMesh.materials[dissolveMeshIndex];
        dissolveMaterial.SetFloat(has_Dissolve, valueStart);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isDissolving)
        {
            StartCoroutine(MakeDissolve());
        }

    }
    private IEnumerator MakeDissolve()
    {
        isDissolving = true;
        dissolveValue = valueStart;
        while (dissolveValue > valueEnd)
        {
            dissolveValue -= Time.deltaTime * dissolveSeed;
            dissolveMaterial.SetFloat(has_Dissolve, dissolveValue);
            yield return null;

        }
        dissolveValue = valueEnd;

        Debug.Log($"<color=green><b> CHANGE!");
        yield return new WaitForSeconds(dissolveWait);
        while (dissolveValue < valueStart)
        {
            dissolveValue += Time.deltaTime * dissolveSeed;
            dissolveMaterial.SetFloat(has_Dissolve, dissolveValue);
            yield return null;

        }

        isDissolving = false;

    }
}
