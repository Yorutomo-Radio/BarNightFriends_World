using BNF.Scripts.Interfaces;
using UdonSharp;
using UnityEngine;

namespace BNF.Scripts.Bottle
{
    [RequireComponent(typeof(CheckBottleSlope))]
    public class BottleMain : UdonSharpBehaviour
    {
        public int bottleId;
        public uint cocktailRgba;
        public string bottleName;

        private ParticleSystem _particleSystem;

        private void Start()
        {
            _particleSystem = GameObject.Find("WaterFallParticle").GetComponent<ParticleSystem>();
        }

        private void LateUpdate()
        {
            SelectedLiquid();
        }

        private void SelectedLiquid()
        {
            switch (bottleId)
            {
                case 0:
                    // Cola
                    cocktailRgba = 0x651C007C;
                    bottleName = "Cola";
                    break;
                case 1:
                    // Cider
                    cocktailRgba = 0x7F7F7F7C;
                    bottleName = "Cider";
                    break;
                default:
                    cocktailRgba = 0x000000FF;
                    bottleName = "Unknown";
                    break;
            }
            
            // ビット演算 (AND / ORでAlpha値のみ96に)
            cocktailRgba = (cocktailRgba & 0xFFFFFF00) | 0xC7;
            var main = _particleSystem.main;
            main.startColor = new ParticleSystem.MinMaxGradient(ColorTypeConversion.Conversion(cocktailRgba));
        }
    }
}