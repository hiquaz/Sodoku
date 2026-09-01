using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
    public class BackgroundScroller : MonoBehaviour
    {
        [SerializeField]
        private RawImage _image;

        [SerializeField]
        private float _x = .01f, _y = .01f;

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            _image.uvRect = new Rect(_image.uvRect.position + new Vector2(_x, _y) * Time.deltaTime, _image.uvRect.size);
        }

        private void Reset()
        {
            _image = GetComponent<RawImage>();
        }
    }