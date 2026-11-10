using UnityEngine;

namespace FinalDay
{
    public sealed class ActorMotion : MonoBehaviour
    {
        public Transform leftLeg, rightLeg, leftArm, rightArm, head;
        public bool zombie;
        Vector3 lastPosition;
        float phase;
        Quaternion leftLegRest,rightLegRest,leftArmRest,rightArmRest;
        public float SwingUntil { get; set; }

        void Start()
        {
            lastPosition=transform.position;
            leftLegRest=leftLeg!=null?leftLeg.localRotation:Quaternion.identity;
            rightLegRest=rightLeg!=null?rightLeg.localRotation:Quaternion.identity;
            leftArmRest=leftArm!=null?leftArm.localRotation:Quaternion.identity;
            rightArmRest=rightArm!=null?rightArm.localRotation:Quaternion.identity;
        }
        void LateUpdate()
        {
            var distance = (transform.position - lastPosition).magnitude;
            lastPosition = transform.position;
            phase += distance * 5;
            var stride = Mathf.Sin(phase) * Mathf.Clamp01(distance / Mathf.Max(.001f, Time.deltaTime) / 2) * 28;
            Pose(leftLeg,leftLegRest,new Vector3(stride,0,0));
            Pose(rightLeg,rightLegRest,new Vector3(-stride,0,0));
            Pose(leftArm,leftArmRest,new Vector3(zombie ? -58 + stride * .2f : -stride,0,zombie ? -12 : 0));
            Pose(rightArm,rightArmRest,new Vector3(Time.time < SwingUntil ? -85 : zombie ? -62 - stride * .2f : stride,0,zombie ? 10 : 0));
        }

        void Pose(Transform bone,Quaternion rest,Vector3 angles)
        {
            if(bone==null) return;
            // Animate in the gameplay actor's axes; FBX pivots can retain a different local frame.
            var reference=transform.parent!=null?transform.parent.rotation:transform.rotation;
            var frame=Quaternion.Inverse(bone.parent.rotation)*reference;
            bone.localRotation=frame*Quaternion.Euler(angles)*Quaternion.Inverse(frame)*rest;
        }
    }
}
