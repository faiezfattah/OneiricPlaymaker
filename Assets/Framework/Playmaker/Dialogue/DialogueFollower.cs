using UnityEngine;

namespace Oneiric.Playmaker.Utils {
    public class DialogueFollower : MonoBehaviour {
        [SerializeField] Transform target;
        [SerializeField] LineRenderer dialoguePointer;
        [SerializeField] Vector3 offset;
        [SerializeField] Vector3 pointerOffset;
        [SerializeField] float smoothTime = 0.1f;
        
        private Vector3 _currentVelocity;

        [ContextMenu("Apply Offset")]
        private void ApplyOffset() {
            transform.position = new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                target.position.z + offset.z

            );

            // update end
            var offsetWorldPos = new Vector3 (
                target.position.x + pointerOffset.x,
                target.position.y + pointerOffset.y,
                target.position.z + pointerOffset.z
            );
            dialoguePointer.SetPosition(1, 
                dialoguePointer.transform.InverseTransformPoint(offsetWorldPos) // turn to local pos
            );
        }
        
        private void LateUpdate() {
            if (target == null) return;
            
            // update transform center
            Vector3 targetPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, 
                targetPosition, 
                ref _currentVelocity, 
                smoothTime
            );

            // update end
            var offsetWorldPos = new Vector3 (
                target.position.x + pointerOffset.x,
                target.position.y + pointerOffset.y,
                target.position.z + pointerOffset.z
            );
            dialoguePointer.SetPosition(1, 
                dialoguePointer.transform.InverseTransformPoint(offsetWorldPos) // turn to local pos
            );
        }
    }
}