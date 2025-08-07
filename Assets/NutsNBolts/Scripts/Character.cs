using System;
using UnityEngine;

namespace NutsNBolts.Scripts
{
    public abstract class Character : MonoBehaviour
    {
        public string name = "Mac";

        private void Start()
        {
            Move();
        }

        protected abstract void Move();

    }
}