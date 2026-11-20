// A stand-in for Unity's serialization callbacks (B173): a type told before it is written and after it is read, as SaveJson does.
namespace UnityEngine
{
    public interface ISerializationCallbackReceiver
    {
        void OnBeforeSerialize();
        void OnAfterDeserialize();
    }
}
