using System;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;

namespace BNF.Scripts.Glass
{
    [RequireComponent(typeof(VRCPickup))]
    [RequireComponent(typeof(CupReceiver))]
    public class LiquidController : UdonSharpBehaviour
    {
        public int liquidId;
        public int fillAmount;

        private Renderer _renderer;
        private MaterialPropertyBlock _material;
        private Mesh _mesh;
        private Texture2D _texture;
        [SerializeField] private float adjustFillAmount = 200f;

        private void Start()
        {
            _material = new MaterialPropertyBlock();
            _renderer = GetComponent<Renderer>();
            _mesh = GetComponent<MeshFilter>().mesh;
            liquidId = Int32.MinValue; // ゴリ押しリセット
            _texture = new Texture2D(1, 256);
        }

        /// <summary>
        /// 液体が当たっている場合の液体テクスチャ変更
        /// </summary>
        /// <param name="id">ボトル(液体) ID</param>
        /// <param name="color">色</param>
        public void IsLiquidCollision(int id, Color32 color)
        {
            if (liquidId != id) GenerateTexture(color); // 異なる飲み物の場合一度テクスチャを上書き
            liquidId = id;

            _material.SetFloat("_FillAmount", fillAmount / adjustFillAmount);
            _renderer.SetPropertyBlock(_material); // blockを渡す
            fillAmount++;
        }

        /// <summary>
        /// テクスチャ生成
        /// </summary>
        /// <param name="color">色</param>
        private void GenerateTexture(Color32 color)
        {
            for (int i = 0; i < 256; i++)
            {
                _texture.SetPixel(0, i, color); // テクスチャのピクセルに色を塗る
            }
            
            Debug.Log(color);
            _renderer.GetPropertyBlock(_material); // 既存の値を取得してから
            _material.SetTexture("_GradientTex", _texture); // 液体の色
            _material.SetFloat("_MeshMinY", _mesh.bounds.min.y); // Min Y
            _material.SetFloat("_MeshMaxY", _mesh.bounds.max.y); // Max Y
            _material.SetFloat("_FillAmount", -0.01f); // 一度なくす
            
            _texture.Apply(); // 適応
            fillAmount = 0;
        }
    }
}