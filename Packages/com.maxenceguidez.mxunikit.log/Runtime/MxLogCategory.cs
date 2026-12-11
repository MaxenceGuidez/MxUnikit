using System;
using Unity.Scripting.LifecycleManagement;

namespace MxUnikit.Log
{
    public sealed class MxLogCategory : IEquatable<MxLogCategory>
    {
        public string Id { get; }

        private MxLogCategory(string id)
        {
            Id = id;
        }

        [NoAutoStaticsCleanup] public static readonly MxLogCategory API = new MxLogCategory("API");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Audio = new MxLogCategory("Audio");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Debug = new MxLogCategory("Debug");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Event = new MxLogCategory("Event");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Firebase = new MxLogCategory("Firebase");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Game = new MxLogCategory("Game");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Inputs = new MxLogCategory("Inputs");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Inventory = new MxLogCategory("Inventory");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Network = new MxLogCategory("Network");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Player = new MxLogCategory("Player");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory Session = new MxLogCategory("Session");
        [NoAutoStaticsCleanup] public static readonly MxLogCategory UI = new MxLogCategory("UI");

        public static MxLogCategory Create(string id)
        {
            return new MxLogCategory(id);
        }

        public bool Equals(MxLogCategory other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as MxLogCategory);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(MxLogCategory left, MxLogCategory right)
        {
            if (left is null) return right is null;
            return left.Equals(right);
        }

        public static bool operator !=(MxLogCategory left, MxLogCategory right)
        {
            return !(left == right);
        }
    }
}
