using Unity.VisualScripting;
using UnityEngine;

namespace bullet.fx.pack {
    public class Demo : MonoBehaviour
    {
        public Gun gun;
        public float bulletDelay = .15f;
        private float nextShootTime;
        [SerializeField] float range = 2f;
        [SerializeField] ParticleSystem wfx_mf;
        public EnemyAI nearest;
        void Start()
        {
            GameObject lightObj = new GameObject("Red Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color32(164, 164, 164, 255);
            light.range = 10;
            light.intensity = 3;
            lightObj.transform.position = new Vector3(0, 6, 0);
            //Debug.Log(gun.gameObject.name);
            //if (gun.gameObject.name == "assault")
            //{
            //    bulletDelay = .15f;
            //    range = 6f;
            //}
            //if (gun.gameObject.name == "smg")
            //{
            //    bulletDelay = .07f;
            //    range = 4.5f;
            //}
        }

        private void Update() {
            //if (Input.GetMouseButtonDown(0)) {
            //    var forw = new Vector3(transform.forward.x , transform.forward.y, transform.forward.z + 2f);
            //    gun.Shoot(forw);
            //}

            nearest = null;
            float minSqrDist = float.MaxValue;
            Vector3 gunPos = gun.transform.position;

            foreach (EnemyAI enemy in GameManager.Instance.enemies)
            {
                if (enemy == null) continue;

                float sqrDist = (enemy.transform.position - gunPos).sqrMagnitude;
                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    nearest = enemy;
                }
            }
            if (nearest == null) return;
            if (Vector3.Distance(transform.position, nearest.transform.position) > range) {
                //wfx_mf.Stop();
                return;
            }
            //wfx_mf.Play();
            if (Time.time >= nextShootTime)
            {
                nextShootTime = Time.time + bulletDelay;
                gun.Shoot(nearest.transform.position);
            }
        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }

}