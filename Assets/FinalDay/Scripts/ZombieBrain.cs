using UnityEngine;
using UnityEngine.AI;

namespace FinalDay
{
    [RequireComponent(typeof(NavMeshAgent), typeof(Vitality))]
    public sealed class ZombieBrain : MonoBehaviour
    {
        public SurvivalSession session;
        public bool mutant;
        public string displayName = "INFECTADO";
        public Vitality Health { get; private set; }
        public bool Aggressive { get; private set; }
        NavMeshAgent agent;
        ActorMotion motion;
        Vector3 home, investigate;
        float nextThink, nextAttack, alertedUntil, nextGrowl;
        bool dead;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            Health = GetComponent<Vitality>();
            motion = GetComponentInChildren<ActorMotion>();
            home = transform.position;
            investigate = home;
            Health.Died += Die;
            nextThink = Random.value;
        }

        public void Hear(Vector3 position, float range)
        {
            if (dead || Vector3.Distance(transform.position, position) > range) return;
            investigate = position;
            alertedUntil = Time.time + 10;
        }

        void Update()
        {
            if (dead || agent == null || !agent.isOnNavMesh || session == null) return;
            agent.isStopped = !session.IsRunning;
            if (!session.IsRunning) return;
            var delta = session.player.transform.position - transform.position;
            var distance = delta.magnitude;
            var sight = distance < (mutant ? 13 : 10) && CanSeePlayer();
            if (sight) { investigate = session.player.transform.position; alertedUntil = Time.time + 7; }
            Aggressive = Time.time < alertedUntil;
            if (Time.time >= nextThink)
            {
                nextThink = Time.time + .3f;
                if (Aggressive) agent.SetDestination(investigate);
                else if (!agent.hasPath || agent.remainingDistance < .5f)
                {
                    var wander = home + new Vector3(Random.Range(-3f, 3f), 0, Random.Range(-3f, 3f));
                    if (NavMesh.SamplePosition(wander, out var hit, 3, NavMesh.AllAreas)) agent.SetDestination(hit.position);
                }
            }
            if (Aggressive && Time.time > nextGrowl)
            {
                nextGrowl = Time.time + Random.Range(5, 10);
                DemoAudio.Play("growl", transform.position, .18f);
            }
            if (distance < (mutant ? 1.65f : 1.35f) && sight && Time.time >= nextAttack)
            {
                nextAttack = Time.time + (mutant ? 1.5f : 1.25f);
                if (motion != null) motion.SwingUntil = Time.time + .35f;
                session.health.Damage(mutant ? 23 : 12);
                DemoAudio.Play("hurt", session.player.transform.position, .35f);
            }
        }

        bool CanSeePlayer()
        {
            return !Physics.Linecast(transform.position + Vector3.up * 1.35f, session.player.EyePosition,
                Physics.DefaultRaycastLayers & ~(1 << 10), QueryTriggerInteraction.Ignore);
        }

        public void Hit(float amount)
        {
            if (dead) return;
            if (Health == null) Health = GetComponent<Vitality>();
            Health.Damage(amount);
            Hear(session.player.transform.position, 100);
        }

        void Die()
        {
            if (dead) return;
            dead = true;
            if (agent.isOnNavMesh) agent.isStopped = true;
            agent.enabled = false;
            foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
            if (motion != null) motion.enabled = false;
            var visual = transform.Find("Modelo");
            if (visual != null) visual.localRotation = Quaternion.Euler(-83, 0, 0)*visual.localRotation;
            session.RegisterKill();
            DemoAudio.Play("fall", transform.position, .3f);
            Destroy(gameObject, 12);
        }

        void OnDestroy() { if (Health != null) Health.Died -= Die; }
    }
}
