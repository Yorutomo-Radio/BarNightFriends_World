using BNF.Scripts.Glass;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;

namespace BNF.Scripts.Bottle
{
    [RequireComponent(typeof(VRCPickup))]
    [RequireComponent(typeof(BottleMain))]
    public class CheckBottleSlope : UdonSharpBehaviour
    {
        public bool isOpened;
        public bool isSloped;
        private GameObject _waterFallParticle;
        private ParticleSystem _particleSystem;

        private void Start()
        {
            _particleSystem = GameObject.Find("WaterFallParticle").GetComponent<ParticleSystem>();
            isOpened = false;
        }

        private void LateUpdate()
        {
            IsSloping();
            CheckOpened();
        }

        private void IsSloping()
        {
            // 角度計算
            float angleX = NormalizeAngle(transform.eulerAngles.x);
            float angleY = NormalizeAngle(transform.eulerAngles.y);
            float angleZ = NormalizeAngle(transform.eulerAngles.z);

            // -90 <= ROTATE <= 90でなければ注いでいると判定
            if (angleX >= 90 || angleX <= -90)
            {
                isSloped = true;
            }
            else if (angleY >= 90 || angleY <= -90)
            {
                isSloped = true;
            }
            else if (angleZ >= 90 || angleZ <= -90)
            {
                isSloped = true;
            }
            else
            {
                isSloped = false;
            }
        }

        private float NormalizeAngle(float angle)
        {
            // 180°を超えたら負の値に変換
            if (angle > 180f) angle -= 360f;
            return angle;
        }

        private void CheckOpened()
        {
            if (isOpened && isSloped)
            {
                if (!_particleSystem.isEmitting)
                {
                    _particleSystem.Play();
                }
            }
            else
            {
                if (_particleSystem.isEmitting)
                {
                    _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }
            }
        }

        public override void OnPickup()
        {
            isOpened = true;
            Debug.Log("OnPickup");
        }

        public override void OnDrop()
        {
            isOpened = false;
        }
    }
}