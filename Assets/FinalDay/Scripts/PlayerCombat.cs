using System.Collections;
using UnityEngine;

namespace FinalDay
{
    public sealed class PlayerCombat : MonoBehaviour
    {
        public SurvivalSession session;
        public GameObject pistolModel, meleeModel;
        public Light muzzleFlash;
        public int Magazine { get; private set; } = 12;
        public int Reserve { get; private set; } = 36;
        public int ReserveSpace => 120 - Reserve;
        public bool Melee { get; private set; }
        public bool Reloading => Time.time < reloadUntil;
        public float HitMarkerUntil { get; private set; }
        public string TargetLabel { get; private set; }
        public float TargetHealth { get; private set; }
        public bool TargetMutant { get; private set; }
        float nextAttack, reloadUntil, flashUntil, recoil;

        void Update()
        {
            if (session == null) return;
            var input = session.player.Input;
            TargetLabel = string.Empty;
            if (muzzleFlash != null) muzzleFlash.enabled = Time.time < flashUntil;
            var firstPerson = session.view.Mode == ViewMode.FirstPerson;
            if (pistolModel != null) pistolModel.SetActive(firstPerson && !Melee && session.Started);
            if (meleeModel != null) meleeModel.SetActive(firstPerson && Melee && session.Started);
            recoil = Mathf.MoveTowards(recoil, 0, Time.deltaTime * 5);
            if (pistolModel != null) pistolModel.transform.localRotation = Quaternion.Euler(-recoil * 25, 0, 0);
            if (meleeModel != null) meleeModel.transform.localRotation = Quaternion.Euler(-10, 0, -recoil * 70);
            if (!session.IsRunning) return;
            if (reloadUntil > 0 && Time.time >= reloadUntil)
            {
                var load = Mathf.Min(12 - Magazine, Reserve);
                Magazine += load;
                Reserve -= load;
                reloadUntil = 0;
            }
            if (input.SwitchWeapon && !Reloading) Melee = !Melee;
            if (input.Reload && !Melee && !Reloading && Magazine < 12 && Reserve > 0)
            {
                reloadUntil = Time.time + 1.35f;
                DemoAudio.Play("reload", transform.position, .2f);
            }
            var ray = AimRay();
            if (Physics.Raycast(ray, out var target, 45, Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore))
            {
                var zombie = target.collider.GetComponentInParent<ZombieBrain>();
                if (zombie != null && zombie.Health != null && !zombie.Health.IsDead)
                {
                    TargetLabel = zombie.displayName;
                    TargetHealth = zombie.Health.Current / zombie.Health.Maximum;
                    TargetMutant = zombie.mutant;
                }
            }
            if (input.Fire && Time.frameCount > session.LastMenuFrame + 1 && Time.time >= nextAttack && !Reloading) Attack(ray);
        }

        public void AddAmmo(int amount) { Reserve += Mathf.Min(ReserveSpace, Mathf.Max(0, amount)); }

        public Ray AimRay()
        {
            var view = session.view;
            if (view.Mode != ViewMode.Tactical) return view.ViewCamera.ViewportPointToRay(new Vector3(.5f, .5f));
            var pointer = UnityEngine.InputSystem.Mouse.current;
            var ray = pointer != null ? view.ViewCamera.ScreenPointToRay(pointer.position.ReadValue())
                : view.ViewCamera.ViewportPointToRay(new Vector3(.5f, .5f));
            var point = Physics.Raycast(ray, out var hit, 80, Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore)
                ? hit.point : ray.GetPoint(15);
            var origin = session.player.EyePosition;
            // Aim at a zombie's torso when its body is under the tactical pointer.
            var zombie = hit.collider != null ? hit.collider.GetComponentInParent<ZombieBrain>() : null;
            if (zombie != null) point = zombie.transform.position + Vector3.up * 1.1f;
            return new Ray(origin, (point - origin).normalized);
        }

        void Attack(Ray aim)
        {
            if (!Melee && Magazine <= 0) { session.Say("Sin munición en el cargador. R para recargar o Q para usar el machete."); return; }
            nextAttack = Time.time + (Melee ? .55f : .23f);
            recoil = 1;
            var origin = session.player.EyePosition;
            var aimPoint = Physics.Raycast(aim, out var cameraHit, 50, Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore)
                ? cameraHit.point : aim.GetPoint(40);
            var direction = (aimPoint - origin).normalized;
            if (session.view.Mode == ViewMode.Tactical)
                session.player.transform.rotation = Quaternion.Euler(0, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg, 0);
            if (!Melee) { Magazine--; flashUntil = Time.time + .045f; }
            session.EmitNoise(origin, Melee ? 6 : 22);
            DemoAudio.Play(Melee ? "swing" : "shot", origin, Melee ? .25f : .5f);
            var reach = Melee ? 2.5f : 45;
            var end = origin + direction * reach;
            if (Physics.SphereCast(origin, Melee ? .2f : .025f, direction, out var hit, reach,
                Physics.DefaultRaycastLayers & ~(1 << 9), QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                var zombie = hit.collider.GetComponentInParent<ZombieBrain>();
                var window = hit.collider.GetComponentInParent<BreakableWindow>();
                if (zombie != null)
                {
                    zombie.Hit(Melee ? 35 : hit.point.y > zombie.transform.position.y + 1.5f ? 52 : 34);
                    HitMarkerUntil = Time.time + .16f;
                    DemoAudio.Play("impact", hit.point, .2f);
                }
                else if (window != null) window.Break();
            }
            if (!Melee) StartCoroutine(Tracer(origin + direction * .25f, end));
        }

        IEnumerator Tracer(Vector3 start, Vector3 end)
        {
            var go = new GameObject("Trazo del disparo");
            var line = go.AddComponent<LineRenderer>();
            line.sharedMaterial = LowPolyFactory.Material("tracer");
            line.startWidth = .025f;
            line.endWidth = .008f;
            line.positionCount = 2;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            yield return new WaitForSeconds(.045f);
            Destroy(go);
        }
    }
}
