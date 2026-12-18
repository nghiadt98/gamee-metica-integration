#if UNITY_EDITOR
using UnityEditor;
#endif
using Unity.Attributes;
using UnityEngine;

namespace SOA
{
    public abstract class SOArchitectureObject : SOArchitectureObjectBase, IEntity
    {
        [Header("Base")]
        [SerializeField, ReadOnly] protected string id;
        [SerializeField] protected bool tick, lateTick, fixedTick;

        public string Id => id;

        private void OnEnable()
        {
            SubTick();
            BindVariable();
            ListenEvents();
            DoEnable();
        }

        private void OnDisable()
        {
            DoDisable();
            StopListenEvents();
            UnbindVariable();
            UnsubTick();
        }

        protected void SubTick()
        {
            if (tick) App.SubTick(Tick);
            if (lateTick) App.SubLateTick(LateTick);
            if (fixedTick) App.SubFixedTick(FixedTick);
        }

        protected void UnsubTick()
        {
            if (tick) App.UnsubTick(Tick);
            if (lateTick) App.UnsubLateTick(LateTick);
            if (fixedTick) App.UnsubFixedTick(FixedTick);
        }

        public virtual void BindVariable() { }
        public virtual void ListenEvents() { }
        public virtual void Initialize() { }
        public virtual void Tick() { }
        public virtual void LateTick() { }
        public virtual void FixedTick() { }
        public virtual void DoEnable() { }
        public virtual void DoDisable() { }
        public virtual void StopListenEvents() { }
        public virtual void UnbindVariable() { }
        public virtual void CleanUp() { }

#if UNITY_EDITOR
        [ContextMenu("ResetId")]
        public void ResetId()
        {
            id = StringUtility.ToSnakeCase(name);
            EditorUtility.SetDirty(this);
        }
        protected virtual void Reset()
        {
            ResetId();
        }
#endif
    }
}