using System;

namespace RYU.Script.Service.StorageService
{
    public interface IStorageService
    {
        int CurrentStorage { get; }
        int MaxStorage { get; }
        //지금까지 확보된 공간. 소환은 이 안에서만 할 수 있다
        int ReadyStorage { get; }
        event Action OnChanged;
        bool AddStorage(int kb);
        void MinusStorage(int kb);
        void SetMaxStorage(int kb);
    }
}