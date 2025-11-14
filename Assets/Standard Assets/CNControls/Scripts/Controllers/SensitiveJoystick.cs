using UnityEngine.EventSystems;
using UnityEngine;

namespace CnControls
{
    public class SensitiveJoystick : SimpleJoystick
    {
        public AnimationCurve SensitivityCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 1f, 1f),
            new Keyframe(1f, 1f, 1f, 1f));

        public override void OnDrag(PointerEventData eventData)
        {
            base.OnDrag(eventData);

            var linearrectangleBannerViewValue = HorizintalAxis.Value;
            var linearVecticalValue = VerticalAxis.Value;

            var rectangleBannerViewSign = Mathf.Sign(linearrectangleBannerViewValue);
            var verticalSign = Mathf.Sign(linearVecticalValue);

            HorizintalAxis.Value = rectangleBannerViewSign * SensitivityCurve.Evaluate(rectangleBannerViewSign * linearrectangleBannerViewValue);
            VerticalAxis.Value = verticalSign * SensitivityCurve.Evaluate(verticalSign * linearVecticalValue);
        }
    }
}