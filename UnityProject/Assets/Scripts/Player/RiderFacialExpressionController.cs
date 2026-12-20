using UnityEngine;

[DisallowMultipleComponent]
public sealed class RiderFacialExpressionController : MonoBehaviour
{
    [SerializeField] private SkinnedMeshRenderer faceRenderer;
    [SerializeField] private int smileBlendShape = -1;
    [SerializeField] private int blinkLeftBlendShape = -1;
    [SerializeField] private int blinkRightBlendShape = -1;
    [SerializeField] private int browRaiseBlendShape = -1;
    [SerializeField] private int jawOpenBlendShape = -1;

    public SkinnedMeshRenderer FaceRenderer => faceRenderer;

    private void Awake()
    {
        if (faceRenderer == null)
            faceRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        ResetExpression();
    }

    public void SetSmile(float weight) => SetWeight(smileBlendShape, weight);
    public void SetBlinkLeft(float weight) => SetWeight(blinkLeftBlendShape, weight);
    public void SetBlinkRight(float weight) => SetWeight(blinkRightBlendShape, weight);
    public void SetBrowRaise(float weight) => SetWeight(browRaiseBlendShape, weight);
    public void SetJawOpen(float weight) => SetWeight(jawOpenBlendShape, weight);

    public void SetBlink(float weight)
    {
        SetBlinkLeft(weight);
        SetBlinkRight(weight);
    }

    public void ResetExpression()
    {
        SetSmile(0f);
        SetBlink(0f);
        SetBrowRaise(0f);
        SetJawOpen(0f);
    }

    private void SetWeight(int index, float weight)
    {
        if (faceRenderer == null || faceRenderer.sharedMesh == null) return;
        if (index < 0 || index >= faceRenderer.sharedMesh.blendShapeCount) return;
        faceRenderer.SetBlendShapeWeight(index, Mathf.Clamp(weight, 0f, 100f));
    }

#if UNITY_EDITOR
    public void EditorConfigure(SkinnedMeshRenderer renderer, int smile, int leftBlink,
        int rightBlink, int brow, int jaw)
    {
        faceRenderer = renderer;
        smileBlendShape = smile;
        blinkLeftBlendShape = leftBlink;
        blinkRightBlendShape = rightBlink;
        browRaiseBlendShape = brow;
        jawOpenBlendShape = jaw;
    }
#endif
}
