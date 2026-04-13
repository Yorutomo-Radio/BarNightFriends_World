using BNF.Scripts.Bottle;
using BNF.Scripts.Interfaces;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;

namespace BNF.Scripts.Glass
{
    [RequireComponent(typeof(VRCPickup))]
    [RequireComponent(typeof(LiquidController))]
    public class CupReceiver : UdonSharpBehaviour
    {
        public bool isReceived;

        private float _lastParticleCollisionTime = 0f;
        private float _particleCollisionTimeout = 0.1f;
        private GameObject _bottleGameObject;
        private LiquidController _liquidController;

        private void Start()
        {
            _liquidController = GetComponent<LiquidController>();
        }

        private void OnParticleCollision(GameObject other)
        {
            _bottleGameObject = other;
            _lastParticleCollisionTime = Time.time;
        }

        private void Update()
        {
            isReceived = (Time.time - _lastParticleCollisionTime) < _particleCollisionTimeout;
            
            if (isReceived) {
                BottleMain bottleMain = _bottleGameObject.GetComponentInParent<BottleMain>();
                if (bottleMain == null) return;
                
                Color32 color = ColorTypeConversion.Conversion(bottleMain.cocktailRgba);
                
                _liquidController.IsLiquidCollision(bottleMain.bottleId, color);
            }
        }
    }
}