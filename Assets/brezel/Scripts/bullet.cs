using UnityEngine;

namespace brezel
{
    public class bullet : MonoBehaviour
    {
        private Vector3 destination;
        public float speed = 1.0f;
        public Vector3 dir;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            this.transform.position += dir.normalized * Time.deltaTime * speed;
        }

        public void SetBullect(Vector3 _destination)
        {
            destination = _destination;
            dir = destination - this.transform.position;
        }
    }
}
