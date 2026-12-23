using UnityEngine;
using UnityEngine.EventSystems;

// A control circle below the puppet that moves one joint through a rod.
// The circle follows its joint one-to-one sideways. Vertically the joint moves
// verticalGain times as far as the circle, so the circles stay below the puppet.
public class PuppetRodControl : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler,
    IInitializePotentialDragHandler
{
    [SerializeField] private PuppetHandle joint;
    [SerializeField] private RectTransform rod;
    [Tooltip("Small marker where the rod is attached to the joint.")]
    [SerializeField] private RectTransform pin;
    [SerializeField, Min(1f)] private float verticalGain = 2f;

    private RectTransform area;
    private Vector2 restCirclePosition;
    private Vector2 restJointPosition;
    private Vector2 lastPointerPosition;

    // Start, not Awake: every PuppetHandle has settled into its pose by then.
    private void Start()
    {
        area = (RectTransform)transform.parent;
        restCirclePosition = transform.localPosition;
        restJointPosition = JointPosition();
    }

    private void LateUpdate()
    {
        Vector2 offset = JointPosition() - restJointPosition;
        offset.y /= verticalGain;
        transform.localPosition = restCirclePosition + offset;
        UpdateRod();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left &&
            TryGetPointerPosition(eventData, out Vector2 position) &&
            joint.TryHold(eventData.pointerId))
            lastPointerPosition = position;
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        eventData.useDragThreshold = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!joint.IsHeldBy(eventData.pointerId) ||
            !TryGetPointerPosition(eventData, out Vector2 position))
            return;

        Vector2 displacement = position - lastPointerPosition;
        lastPointerPosition = position;
        displacement.y *= verticalGain;
        joint.Move(eventData.pointerId, displacement);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            joint.Release(eventData.pointerId);
    }

    // Stretches the rod from the joint to this circle.
    public void UpdateRod()
    {
        area = (RectTransform)transform.parent;
        Vector2 start = JointPosition();
        Vector2 direction = (Vector2)transform.localPosition - start;

        rod.localPosition = start;
        rod.localRotation = Quaternion.Euler(
            0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        rod.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, direction.magnitude);
        pin.localPosition = start;
    }

    private Vector2 JointPosition()
    {
        return area.InverseTransformPoint(joint.transform.position);
    }

    private bool TryGetPointerPosition(PointerEventData eventData, out Vector2 position)
    {
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, eventData.position, eventData.pressEventCamera, out position);
    }
}
